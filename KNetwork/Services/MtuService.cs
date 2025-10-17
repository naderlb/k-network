using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using KNetwork.Configuration;

namespace KNetwork.Services
{
    /// <summary>
    /// Service for MTU (Maximum Transmission Unit) detection
    /// Determines the optimal MTU size for network interfaces
    /// </summary>
    public class MtuService
    {
        private readonly AppConfig _config;
        private readonly Logger _logger;

        public MtuService(AppConfig config)
        {
            _config = config;
            _logger = Logger.Instance;
        }

        /// <summary>
        /// Performs comprehensive MTU analysis
        /// </summary>
        public async Task<MtuResult> PerformMtuAnalysisAsync()
        {
            _logger.LogInfo("Starting MTU analysis");

            var result = new MtuResult
            {
                StartTime = DateTime.Now
            };

            try
            {
                // Get network interfaces
                result.NetworkInterfaces = GetNetworkInterfaces();
                
                // Test MTU for each interface
                result.MtuTests = new List<MtuTestResult>();
                
                foreach (var iface in result.NetworkInterfaces)
                {
                    var mtuTest = await TestMtuForInterfaceAsync(iface);
                    result.MtuTests.Add(mtuTest);
                }

                // Find optimal MTU
                result.OptimalMtu = FindOptimalMtu(result.MtuTests);

                result.Success = true;
                result.EndTime = DateTime.Now;

                _logger.LogSuccess($"MTU analysis completed - Optimal MTU: {result.OptimalMtu}");
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ErrorMessage = ex.Message;
                result.EndTime = DateTime.Now;

                _logger.LogError($"MTU analysis failed: {ex.Message}");
            }

            return result;
        }

        /// <summary>
        /// Tests MTU for a specific network interface using default gateway and internet targets
        /// </summary>
        private async Task<MtuTestResult> TestMtuForInterfaceAsync(NetworkInterfaceInfo iface)
        {
            var result = new MtuTestResult
            {
                InterfaceName = iface.Name,
                InterfaceDescription = iface.Description,
                StartTime = DateTime.Now
            };

            try
            {
                _logger.LogInfo($"Testing MTU for interface: {iface.Name}");

                // Get default gateway for this interface
                var gateway = GetDefaultGatewayForInterface(iface.Name);
                if (gateway == null)
                {
                    result.Success = false;
                    result.ErrorMessage = "No default gateway found for this interface";
                    return result;
                }

                // Test targets: default gateway and internet hosts
                var testTargets = new[]
                {
                    gateway,
                    "8.8.8.8",      // Google DNS
                    "1.1.1.1",      // Cloudflare DNS
                    "naderb.org"    // Your website
                };

                // Test different MTU sizes
                var mtuSizes = new[] { 1500, 1492, 1472, 1454, 1436, 1418, 1400, 1382, 1364, 1346, 1328, 1310, 1292, 1274, 1256, 1238, 1220, 1202, 1184, 1166, 1148, 1130, 1112, 1094, 1076, 1058, 1040, 1022, 1004, 986, 968, 950, 932, 914, 896, 878, 860, 842, 824, 806, 788, 770, 752, 734, 716, 698, 680, 662, 644, 626, 608, 590, 572, 554, 536, 518, 500, 482, 464, 446, 428, 410, 392, 374, 356, 338, 320, 302, 284, 266, 248, 230, 212, 194, 176, 158, 140, 122, 104, 86, 68, 50, 32, 28 };

                var workingMtu = 0;
                var failedMtu = 0;

                foreach (var mtu in mtuSizes)
                {
                    bool mtuWorks = true;
                    
                    // Test this MTU size against all targets
                    foreach (var target in testTargets)
                    {
                        var testResult = await TestMtuSizeAsync(target, mtu);
                        if (!testResult)
                        {
                            mtuWorks = false;
                            _logger.LogDebug($"MTU {mtu} failed for {iface.Name} to {target}");
                            break;
                        }
                    }

                    if (mtuWorks)
                    {
                        workingMtu = mtu;
                        _logger.LogDebug($"MTU {mtu} works for {iface.Name} to all targets");
                    }
                    else
                    {
                        failedMtu = mtu;
                        _logger.LogDebug($"MTU {mtu} failed for {iface.Name}");
                        break; // Stop at first failure
                    }
                }

                result.Success = true;
                result.MaxWorkingMtu = workingMtu;
                result.FirstFailingMtu = failedMtu;
                result.RecommendedMtu = workingMtu > 0 ? workingMtu : 1500;
                result.TestTargets = testTargets;

                _logger.LogSuccess($"MTU test for {iface.Name} completed - Max working: {workingMtu}, First failing: {failedMtu}");
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ErrorMessage = ex.Message;
                _logger.LogError($"MTU test for {iface.Name} failed: {ex.Message}");
            }

            result.EndTime = DateTime.Now;
            return result;
        }

        /// <summary>
        /// Tests a specific MTU size by sending ping with different packet sizes
        /// </summary>
        private async Task<bool> TestMtuSizeAsync(string ipAddress, int mtu)
        {
            try
            {
                using (var ping = new Ping())
                {
                    // Calculate payload size (MTU - IP header - ICMP header)
                    var payloadSize = mtu - 28; // 20 bytes IP header + 8 bytes ICMP header
                    if (payloadSize <= 0) return false;

                    // Create ping data
                    var data = new byte[payloadSize];
                    for (int i = 0; i < data.Length; i++)
                    {
                        data[i] = (byte)(i % 256);
                    }

                    // Send ping with timeout
                    var reply = await Task.Run(() => ping.Send(ipAddress, 3000, data));
                    return reply.Status == IPStatus.Success;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Gets network interfaces information
        /// </summary>
        private List<NetworkInterfaceInfo> GetNetworkInterfaces()
        {
            var interfaces = new List<NetworkInterfaceInfo>();

            try
            {
                // First try to get specific network interface types
                var networkInterfaces = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(ni => ni.OperationalStatus == OperationalStatus.Up || 
                                ni.OperationalStatus == OperationalStatus.Dormant ||
                                ni.OperationalStatus == OperationalStatus.Unknown)
                    .Where(ni => ni.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                    .Where(ni => ni.NetworkInterfaceType == NetworkInterfaceType.Ethernet ||
                                ni.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 ||
                                ni.NetworkInterfaceType == NetworkInterfaceType.GigabitEthernet ||
                                ni.NetworkInterfaceType == NetworkInterfaceType.FastEthernetT ||
                                ni.NetworkInterfaceType == NetworkInterfaceType.FastEthernetFx);

                // If no specific interfaces found, include all active interfaces except loopback
                if (!networkInterfaces.Any())
                {
                    _logger.LogInfo("No specific network interfaces found, including all active interfaces");
                    networkInterfaces = NetworkInterface.GetAllNetworkInterfaces()
                        .Where(ni => ni.OperationalStatus == OperationalStatus.Up || 
                                    ni.OperationalStatus == OperationalStatus.Dormant ||
                                    ni.OperationalStatus == OperationalStatus.Unknown)
                        .Where(ni => ni.NetworkInterfaceType != NetworkInterfaceType.Loopback);
                }

                _logger.LogInfo($"Found {networkInterfaces.Count()} network interfaces to test");
                
                foreach (var ni in networkInterfaces)
                {
                    _logger.LogInfo($"Testing interface: {ni.Name} ({ni.NetworkInterfaceType}) - Status: {ni.OperationalStatus}");
                    
                    var ipProps = ni.GetIPProperties();
                    var interfaceInfo = new NetworkInterfaceInfo
                    {
                        Name = ni.Name,
                        Description = ni.Description,
                        Type = ni.NetworkInterfaceType.ToString(),
                        Status = ni.OperationalStatus.ToString(),
                        Speed = ni.Speed,
                        MacAddress = ni.GetPhysicalAddress().ToString()
                    };

                    // Get IPv4 addresses
                    foreach (var addr in ipProps.UnicastAddresses)
                    {
                        if (addr.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                        {
                            interfaceInfo.Ipv4Addresses.Add(new IpAddressInfo
                            {
                                Address = addr.Address.ToString(),
                                SubnetMask = addr.IPv4Mask?.ToString(),
                                PrefixLength = addr.PrefixLength
                            });
                        }
                    }

                    interfaces.Add(interfaceInfo);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to get network interfaces: {ex.Message}");
            }

            return interfaces;
        }

        /// <summary>
        /// Gets the default gateway for a specific network interface
        /// </summary>
        private string GetDefaultGatewayForInterface(string interfaceName)
        {
            try
            {
                var networkInterfaces = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(ni => ni.OperationalStatus == OperationalStatus.Up)
                    .Where(ni => ni.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                    .Where(ni => ni.Name == interfaceName);

                foreach (var ni in networkInterfaces)
                {
                    var ipProps = ni.GetIPProperties();
                    foreach (var gateway in ipProps.GatewayAddresses)
                    {
                        if (gateway.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                        {
                            return gateway.Address.ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to get default gateway for {interfaceName}: {ex.Message}");
            }

            return null;
        }

        /// <summary>
        /// Finds the optimal MTU based on test results
        /// </summary>
        private int FindOptimalMtu(List<MtuTestResult> mtuTests)
        {
            var successfulTests = mtuTests.Where(t => t.Success && t.MaxWorkingMtu > 0).ToList();
            if (successfulTests.Count == 0) return 1500;

            // Return the minimum working MTU across all interfaces
            return successfulTests.Min(t => t.MaxWorkingMtu);
        }
    }

    #region Data Classes

    public class MtuResult
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
        public List<NetworkInterfaceInfo> NetworkInterfaces { get; set; } = new List<NetworkInterfaceInfo>();
        public List<MtuTestResult> MtuTests { get; set; } = new List<MtuTestResult>();
        public int OptimalMtu { get; set; }
    }

    public class MtuTestResult
    {
        public string InterfaceName { get; set; }
        public string InterfaceDescription { get; set; }
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
        public int MaxWorkingMtu { get; set; }
        public int FirstFailingMtu { get; set; }
        public int RecommendedMtu { get; set; }
        public string[] TestTargets { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }


    #endregion
}
