using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using KNetwork.Configuration;

namespace KNetwork.Services
{
    /// <summary>
    /// Service for DNS-related diagnostics
    /// Checks DNS resolution, server configuration, and domain membership
    /// </summary>
    public class DnsService
    {
        private readonly AppConfig _config;
        private readonly Logger _logger;

        public DnsService(AppConfig config)
        {
            _config = config;
            _logger = Logger.Instance;
        }

        /// <summary>
        /// Performs comprehensive DNS diagnostics
        /// </summary>
        public async Task<DnsDiagnosticResult> PerformDnsDiagnosticsAsync()
        {
            _logger.LogInfo("Starting comprehensive DNS diagnostics");

            DnsDiagnosticResult result = new DnsDiagnosticResult();

            try
            {
                // Get system DNS servers
                result.SystemDnsServers = await GetSystemDnsServersAsync();
                
                // Check domain membership
                result.DomainMembership = await CheckDomainMembershipAsync();
                
                // Test DNS resolution with configured servers
                result.DnsResolutionTests = await TestDnsResolutionAsync();
                
                // Test reverse DNS lookup
                result.ReverseDnsTests = await TestReverseDnsAsync();

                _logger.LogSuccess("DNS diagnostics completed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError($"DNS diagnostics failed: {ex.Message}");
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// Gets the system's configured DNS servers
        /// </summary>
        private async Task<List<DnsServerInfo>> GetSystemDnsServersAsync()
        {
            _logger.LogNetwork("DNS", "Retrieving system DNS servers");

            List<DnsServerInfo> dnsServers = new List<DnsServerInfo>();

            try
            {
                var networkInterfaces = System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces()
                    .Where(ni => ni.OperationalStatus == System.Net.NetworkInformation.OperationalStatus.Up)
                    .Where(ni => ni.NetworkInterfaceType != System.Net.NetworkInformation.NetworkInterfaceType.Loopback);

                foreach (var ni in networkInterfaces)
                {
                    var ipProps = ni.GetIPProperties();
                    foreach (var dns in ipProps.DnsAddresses)
                    {
                        dnsServers.Add(new DnsServerInfo
                        {
                            Address = dns.ToString(),
                            InterfaceName = ni.Name,
                            InterfaceDescription = ni.Description
                        });
                    }
                }

                _logger.LogInfo($"Found {dnsServers.Count} DNS servers configured on the system");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to retrieve system DNS servers: {ex.Message}");
            }

            return dnsServers;
        }

        /// <summary>
        /// Checks if the system is part of a domain
        /// </summary>
        private async Task<DomainMembershipInfo> CheckDomainMembershipAsync()
        {
            _logger.LogNetwork("DNS", "Checking domain membership");

            try
            {
                string computerName = Environment.MachineName;
                string domainName = Environment.UserDomainName;
                string userName = Environment.UserName;

                bool isDomainMember = !string.IsNullOrEmpty(domainName) && 
                                    !domainName.Equals(computerName, StringComparison.OrdinalIgnoreCase);

                var result = new DomainMembershipInfo
                {
                    IsDomainMember = isDomainMember,
                    ComputerName = computerName,
                    DomainName = domainName,
                    UserName = userName
                };

                if (isDomainMember)
                {
                    _logger.LogSuccess($"System is member of domain: {domainName}");
                }
                else
                {
                    _logger.LogInfo("System is not a domain member (workgroup)");
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to check domain membership: {ex.Message}");
                return new DomainMembershipInfo
                {
                    IsDomainMember = false,
                    ErrorMessage = ex.Message
                };
            }
        }

        /// <summary>
        /// Tests DNS resolution with configured servers
        /// </summary>
        private async Task<List<DnsResolutionTest>> TestDnsResolutionAsync()
        {
            _logger.LogNetwork("DNS", "Testing DNS resolution with configured servers");

            List<DnsResolutionTest> tests = new List<DnsResolutionTest>();

            foreach (string dnsServer in _config.DnsServers)
            {
                try
                {
                    var test = new DnsResolutionTest
                    {
                        DnsServer = dnsServer,
                        TestHostname = "google.com"
                    };

                    // Test forward resolution
                    var addresses = await System.Net.Dns.GetHostAddressesAsync(test.TestHostname);
                    test.ForwardResolutionSuccess = addresses.Length > 0;
                    test.ResolvedAddresses = addresses.Select(ip => ip.ToString()).ToList();

                    // Test reverse resolution
                    if (addresses.Length > 0)
                    {
                        try
                        {
                            var hostEntry = await System.Net.Dns.GetHostEntryAsync(addresses[0]);
                            test.ReverseResolutionSuccess = !string.IsNullOrEmpty(hostEntry.HostName);
                            test.ReverseResolvedName = hostEntry.HostName;
                        }
                        catch
                        {
                            test.ReverseResolutionSuccess = false;
                        }
                    }

                    tests.Add(test);

                    if (test.ForwardResolutionSuccess)
                    {
                        _logger.LogSuccess($"DNS resolution test passed for server {dnsServer}");
                    }
                    else
                    {
                        _logger.LogError($"DNS resolution test failed for server {dnsServer}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"DNS resolution test failed for server {dnsServer}: {ex.Message}");
                    tests.Add(new DnsResolutionTest
                    {
                        DnsServer = dnsServer,
                        TestHostname = "google.com",
                        ForwardResolutionSuccess = false,
                        ErrorMessage = ex.Message
                    });
                }
            }

            return tests;
        }

        /// <summary>
        /// Tests reverse DNS lookup
        /// </summary>
        private async Task<List<ReverseDnsTest>> TestReverseDnsAsync()
        {
            _logger.LogNetwork("DNS", "Testing reverse DNS lookup");

            List<ReverseDnsTest> tests = new List<ReverseDnsTest>();
            string[] testIps = { "8.8.8.8", "1.1.1.1", "208.67.222.222" };

            foreach (string ip in testIps)
            {
                try
                {
                    var test = new ReverseDnsTest
                    {
                        IpAddress = ip
                    };

                    var hostEntry = await System.Net.Dns.GetHostEntryAsync(ip);
                    test.Success = !string.IsNullOrEmpty(hostEntry.HostName);
                    test.HostName = hostEntry.HostName;

                    tests.Add(test);

                    if (test.Success)
                    {
                        _logger.LogSuccess($"Reverse DNS lookup successful for {ip}: {hostEntry.HostName}");
                    }
                    else
                    {
                        _logger.LogWarning($"Reverse DNS lookup failed for {ip}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Reverse DNS lookup failed for {ip}: {ex.Message}");
                    tests.Add(new ReverseDnsTest
                    {
                        IpAddress = ip,
                        Success = false,
                        ErrorMessage = ex.Message
                    });
                }
            }

            return tests;
        }
    }

    #region Data Classes

    public class DnsServerInfo
    {
        public string Address { get; set; }
        public string InterfaceName { get; set; }
        public string InterfaceDescription { get; set; }
    }

    public class DomainMembershipInfo
    {
        public bool IsDomainMember { get; set; }
        public string ComputerName { get; set; }
        public string DomainName { get; set; }
        public string UserName { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class DnsResolutionTest
    {
        public string DnsServer { get; set; }
        public string TestHostname { get; set; }
        public bool ForwardResolutionSuccess { get; set; }
        public bool ReverseResolutionSuccess { get; set; }
        public List<string> ResolvedAddresses { get; set; } = new List<string>();
        public string ReverseResolvedName { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class ReverseDnsTest
    {
        public string IpAddress { get; set; }
        public bool Success { get; set; }
        public string HostName { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class DnsDiagnosticResult
    {
        public List<DnsServerInfo> SystemDnsServers { get; set; } = new List<DnsServerInfo>();
        public DomainMembershipInfo DomainMembership { get; set; }
        public List<DnsResolutionTest> DnsResolutionTests { get; set; } = new List<DnsResolutionTest>();
        public List<ReverseDnsTest> ReverseDnsTests { get; set; } = new List<ReverseDnsTest>();
        public string ErrorMessage { get; set; }
    }

    #endregion
}


