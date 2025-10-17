using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace KNetwork.Services
{
    /// <summary>
    /// Service for STUN (Session Traversal Utilities for NAT) operations
    /// Detects public IP address and NAT type
    /// </summary>
    public class StunService
    {
        private readonly Logger _logger;

        // Common STUN servers
        private readonly string[] _stunServers = new[]
        {
            "stun.l.google.com:19302",
            "stun1.l.google.com:19302",
            "stun2.l.google.com:19302",
            "stun3.l.google.com:19302",
            "stun4.l.google.com:19302",
            "stun.ekiga.net:3478",
            "stun.ideasip.com:3478",
            "stun.schlund.de:3478",
            "stun.stunprotocol.org:3478",
            "stun.voiparound.com:3478",
            "stun.voipbuster.com:3478",
            "stun.voipstunt.com:3478",
            "stun.counterpath.com:3478",
            "stun.1und1.de:3478",
            "stun.gmx.net:3478",
            "stun.voiparound.com:3478",
            "stun.voipbuster.com:3478",
            "stun.voipstunt.com:3478",
            "stun.counterpath.com:3478",
            "stun.1und1.de:3478",
            "stun.gmx.net:3478"
        };

        public StunService()
        {
            _logger = Logger.Instance;
        }

        /// <summary>
        /// Performs comprehensive STUN analysis
        /// </summary>
        public async Task<StunResult> PerformStunAnalysisAsync()
        {
            _logger.LogInfo("Starting STUN analysis for public IP and NAT detection");

            var result = new StunResult
            {
                StartTime = DateTime.Now
            };

            try
            {
                // Get local IP addresses
                result.LocalAddresses = GetLocalAddresses();

                // Test STUN servers
                result.StunTests = await TestStunServersAsync();

                // Analyze NAT type
                result.NatType = AnalyzeNatType(result.StunTests);

                // Get public IP from STUN
                result.PublicIpAddress = GetPublicIpFromStunResults(result.StunTests);

                // Get public IP from web service as backup
                result.PublicIpWebService = await GetPublicIpFromWebServiceAsync();

                result.Success = true;
                result.EndTime = DateTime.Now;

                _logger.LogSuccess($"STUN analysis completed - Public IP: {result.PublicIpAddress}, NAT Type: {result.NatType}");
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ErrorMessage = ex.Message;
                result.EndTime = DateTime.Now;

                _logger.LogError($"STUN analysis failed: {ex.Message}");
            }

            return result;
        }

        /// <summary>
        /// Tests multiple STUN servers
        /// </summary>
        private async Task<List<StunTestResult>> TestStunServersAsync()
        {
            var results = new List<StunTestResult>();

            foreach (var server in _stunServers)
            {
                try
                {
                    var result = await TestStunServerAsync(server);
                    results.Add(result);

                    if (result.Success)
                    {
                        _logger.LogSuccess($"STUN server {server} responded successfully");
                    }
                    else
                    {
                        _logger.LogWarning($"STUN server {server} failed: {result.ErrorMessage}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"STUN server {server} error: {ex.Message}");
                    results.Add(new StunTestResult
                    {
                        Server = server,
                        Success = false,
                        ErrorMessage = ex.Message
                    });
                }
            }

            return results;
        }

        /// <summary>
        /// Tests a single STUN server
        /// </summary>
        private async Task<StunTestResult> TestStunServerAsync(string server)
        {
            var result = new StunTestResult
            {
                Server = server,
                StartTime = DateTime.Now
            };

            try
            {
                var parts = server.Split(':');
                var hostname = parts[0];
                var port = int.Parse(parts[1]);

                using (var client = new UdpClient())
                {
                    client.Client.ReceiveTimeout = 5000;
                    client.Client.SendTimeout = 5000;

                    // Create STUN binding request
                    var stunRequest = CreateStunBindingRequest();
                    var serverEndPoint = new IPEndPoint(Dns.GetHostAddresses(hostname)[0], port);

                    // Send STUN request
                    await client.SendAsync(stunRequest, stunRequest.Length, serverEndPoint);

                    // Receive response
                    var response = await client.ReceiveAsync();
                    result.ResponseTime = (DateTime.Now - result.StartTime).TotalMilliseconds;

                    // Parse STUN response
                    var stunResponse = ParseStunResponse(response.Buffer);
                    if (stunResponse != null)
                    {
                        result.Success = true;
                        result.MappedAddress = stunResponse.MappedAddress;
                        result.SourceAddress = stunResponse.SourceAddress;
                        result.ChangedAddress = stunResponse.ChangedAddress;
                        result.ChangedPort = stunResponse.ChangedPort;
                        result.NatType = stunResponse.NatType;
                    }
                    else
                    {
                        result.Success = false;
                        result.ErrorMessage = "Invalid STUN response";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ErrorMessage = ex.Message;
                result.ResponseTime = (DateTime.Now - result.StartTime).TotalMilliseconds;
            }

            result.EndTime = DateTime.Now;
            return result;
        }

        /// <summary>
        /// Creates a STUN binding request packet
        /// </summary>
        private byte[] CreateStunBindingRequest()
        {
            var request = new byte[20];
            
            // STUN header
            request[0] = 0x00; // Message type (Binding Request)
            request[1] = 0x01;
            request[2] = 0x00; // Message length
            request[3] = 0x00;
            
            // Magic cookie
            request[4] = 0x21;
            request[5] = 0x12;
            request[6] = 0xA4;
            request[7] = 0x42;
            
            // Transaction ID (random)
            var random = new Random();
            for (int i = 8; i < 20; i++)
            {
                request[i] = (byte)random.Next(256);
            }

            return request;
        }

        /// <summary>
        /// Parses STUN response
        /// </summary>
        private StunResponse ParseStunResponse(byte[] response)
        {
            try
            {
                if (response.Length < 20) return null;

                // Check STUN header
                if (response[0] != 0x01 || response[1] != 0x01) return null; // Binding Response
                if (response[4] != 0x21 || response[5] != 0x12 || response[6] != 0xA4 || response[7] != 0x42) return null;

                var stunResponse = new StunResponse();

                // Parse attributes
                int offset = 20;
                while (offset < response.Length - 4)
                {
                    var attributeType = (response[offset] << 8) | response[offset + 1];
                    var attributeLength = (response[offset + 2] << 8) | response[offset + 3];
                    
                    if (offset + 4 + attributeLength > response.Length) break;

                    switch (attributeType)
                    {
                        case 0x0001: // MAPPED-ADDRESS
                            if (attributeLength >= 8)
                            {
                                var family = response[offset + 5];
                                if (family == 0x01) // IPv4
                                {
                                    var port = (response[offset + 6] << 8) | response[offset + 7];
                                    var ip = new IPAddress(new byte[] { response[offset + 8], response[offset + 9], response[offset + 10], response[offset + 11] });
                                    stunResponse.MappedAddress = new IPEndPoint(ip, port);
                                }
                            }
                            break;
                        case 0x0004: // SOURCE-ADDRESS
                            if (attributeLength >= 8)
                            {
                                var family = response[offset + 5];
                                if (family == 0x01) // IPv4
                                {
                                    var port = (response[offset + 6] << 8) | response[offset + 7];
                                    var ip = new IPAddress(new byte[] { response[offset + 8], response[offset + 9], response[offset + 10], response[offset + 11] });
                                    stunResponse.SourceAddress = new IPEndPoint(ip, port);
                                }
                            }
                            break;
                        case 0x0005: // CHANGED-ADDRESS
                            if (attributeLength >= 8)
                            {
                                var family = response[offset + 5];
                                if (family == 0x01) // IPv4
                                {
                                    var port = (response[offset + 6] << 8) | response[offset + 7];
                                    var ip = new IPAddress(new byte[] { response[offset + 8], response[offset + 9], response[offset + 10], response[offset + 11] });
                                    stunResponse.ChangedAddress = new IPEndPoint(ip, port);
                                }
                            }
                            break;
                    }

                    offset += 4 + attributeLength;
                    if (attributeLength % 4 != 0)
                    {
                        offset += 4 - (attributeLength % 4); // Padding
                    }
                }

                return stunResponse;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Gets local IP addresses
        /// </summary>
        private List<IPAddress> GetLocalAddresses()
        {
            var addresses = new List<IPAddress>();

            try
            {
                var interfaces = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(ni => ni.OperationalStatus == OperationalStatus.Up)
                    .Where(ni => ni.NetworkInterfaceType != NetworkInterfaceType.Loopback);

                foreach (var ni in interfaces)
                {
                    var ipProps = ni.GetIPProperties();
                    foreach (var addr in ipProps.UnicastAddresses)
                    {
                        if (addr.Address.AddressFamily == AddressFamily.InterNetwork)
                        {
                            addresses.Add(addr.Address);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to get local addresses: {ex.Message}");
            }

            return addresses;
        }

        /// <summary>
        /// Analyzes NAT type based on STUN test results
        /// </summary>
        private string AnalyzeNatType(List<StunTestResult> stunTests)
        {
            var successfulTests = stunTests.Where(t => t.Success).ToList();
            if (successfulTests.Count == 0) return "Unknown - No STUN responses";

            var firstTest = successfulTests.First();
            
            // Check if mapped address equals local address (no NAT)
            var localAddresses = GetLocalAddresses();
            if (localAddresses.Any(addr => addr.Equals(firstTest.MappedAddress?.Address)))
            {
                return "No NAT - Direct Internet Connection";
            }

            // Check if all STUN servers return the same mapped address
            var mappedAddresses = successfulTests
                .Where(t => t.MappedAddress != null)
                .Select(t => t.MappedAddress.Address.ToString())
                .Distinct()
                .ToList();

            if (mappedAddresses.Count == 1)
            {
                return "Full Cone NAT - Same public IP for all requests";
            }
            else if (mappedAddresses.Count > 1)
            {
                return "Symmetric NAT - Different public IPs for different servers";
            }

            return "Restricted NAT - Limited connectivity";
        }

        /// <summary>
        /// Gets public IP from STUN results
        /// </summary>
        private string GetPublicIpFromStunResults(List<StunTestResult> stunTests)
        {
            var successfulTest = stunTests.FirstOrDefault(t => t.Success && t.MappedAddress != null);
            return successfulTest?.MappedAddress?.Address?.ToString() ?? "Unknown";
        }

        /// <summary>
        /// Gets public IP from web service as backup
        /// </summary>
        private async Task<string> GetPublicIpFromWebServiceAsync()
        {
            try
            {
                using (var client = new System.Net.Http.HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(10);
                    var response = await client.GetStringAsync("https://api.ipify.org");
                    return response.Trim();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to get public IP from web service: {ex.Message}");
                return "Unknown";
            }
        }
    }

    #region Data Classes

    public class StunResult
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
        public List<IPAddress> LocalAddresses { get; set; } = new List<IPAddress>();
        public List<StunTestResult> StunTests { get; set; } = new List<StunTestResult>();
        public string NatType { get; set; }
        public string PublicIpAddress { get; set; }
        public string PublicIpWebService { get; set; }
    }

    public class StunTestResult
    {
        public string Server { get; set; }
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
        public double ResponseTime { get; set; }
        public IPEndPoint MappedAddress { get; set; }
        public IPEndPoint SourceAddress { get; set; }
        public IPEndPoint ChangedAddress { get; set; }
        public int ChangedPort { get; set; }
        public string NatType { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }

    public class StunResponse
    {
        public IPEndPoint MappedAddress { get; set; }
        public IPEndPoint SourceAddress { get; set; }
        public IPEndPoint ChangedAddress { get; set; }
        public int ChangedPort { get; set; }
        public string NatType { get; set; }
    }

    #endregion
}
