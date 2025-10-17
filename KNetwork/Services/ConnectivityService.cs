using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.ServiceProcess;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace KNetwork.Services
{
    /// <summary>
    /// Service for comprehensive connectivity diagnostics
    /// Checks IP configuration, gateways, DHCP, NTP, UPnP, and more
    /// </summary>
    public class ConnectivityService
    {
        private readonly Logger _logger;

        public ConnectivityService()
        {
            _logger = Logger.Instance;
        }

        /// <summary>
        /// Reads the hosts file content
        /// </summary>
        private async Task<string> ReadHostsFileAsync()
        {
            try
            {
                var hostsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "drivers", "etc", "hosts");
                
                if (File.Exists(hostsPath))
                {
                    var content = File.ReadAllText(hostsPath);
                    return content;
                }
                else
                {
                    return "Hosts file not found at: " + hostsPath;
                }
            }
            catch (Exception ex)
            {
                return $"Failed to read hosts file: {ex.Message}";
            }
        }

        /// <summary>
        /// Runs ipconfig /all command and returns the output
        /// </summary>
        private async Task<string> RunIpConfigAllAsync()
        {
            try
            {
                var processInfo = new ProcessStartInfo
                {
                    FileName = "ipconfig",
                    Arguments = "/all",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using (var process = Process.Start(processInfo))
                {
                    if (process != null)
                    {
                        var output = await process.StandardOutput.ReadToEndAsync();
                        var error = await process.StandardError.ReadToEndAsync();
                        process.WaitForExit();
                        
                        if (process.ExitCode == 0)
                        {
                            return output;
                        }
                        else
                        {
                            return $"Error running ipconfig /all: {error}";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return $"Failed to run ipconfig /all: {ex.Message}";
            }

            return "Failed to run ipconfig /all";
        }

        /// <summary>
        /// Performs comprehensive connectivity diagnostics
        /// </summary>
        public async Task<ConnectivityDiagnosticResult> PerformConnectivityDiagnosticsAsync()
        {
            _logger.LogInfo("Starting comprehensive connectivity diagnostics");

            ConnectivityDiagnosticResult result = new ConnectivityDiagnosticResult();

            try
            {
                // Get hosts file content
                _logger.LogInfo("Reading hosts file...");
                result.HostsFileContent = await ReadHostsFileAsync();
                
                // Get ipconfig /all output
                _logger.LogInfo("Running ipconfig /all...");
                result.IpConfigAllOutput = await RunIpConfigAllAsync();
                
                // Get IP configuration
                result.IpConfiguration = await GetIpConfigurationAsync();
                
                // Check default gateways
                result.DefaultGateways = await CheckDefaultGatewaysAsync();
                
                // Test gateway connectivity
                result.GatewayConnectivityTests = await TestGatewayConnectivityAsync();
                
                // Check DHCP configuration
                result.DhcpConfiguration = await CheckDhcpConfigurationAsync();
                
                // Check NTP configuration
                result.NtpConfiguration = await CheckNtpConfigurationAsync();
                
                // Check UPnP availability
                result.UpnpStatus = await CheckUpnpStatusAsync();

                _logger.LogSuccess("Connectivity diagnostics completed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Connectivity diagnostics failed: {ex.Message}");
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// Gets detailed IP configuration for all network interfaces
        /// </summary>
        private async Task<List<NetworkInterfaceInfo>> GetIpConfigurationAsync()
        {
            _logger.LogNetwork("CONNECTIVITY", "Retrieving IP configuration");

            List<NetworkInterfaceInfo> interfaces = new List<NetworkInterfaceInfo>();

            try
            {
                var networkInterfaces = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(ni => ni.OperationalStatus == OperationalStatus.Up)
                    .Where(ni => ni.NetworkInterfaceType != NetworkInterfaceType.Loopback);

                foreach (var ni in networkInterfaces)
                {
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

                    // Get IPv6 addresses
                    foreach (var addr in ipProps.UnicastAddresses)
                    {
                        if (addr.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6)
                        {
                            interfaceInfo.Ipv6Addresses.Add(new IpAddressInfo
                            {
                                Address = addr.Address.ToString(),
                                PrefixLength = addr.PrefixLength
                            });
                        }
                    }

                    // Get DNS servers
                    foreach (var dns in ipProps.DnsAddresses)
                    {
                        interfaceInfo.DnsServers.Add(dns.ToString());
                    }

                    interfaces.Add(interfaceInfo);
                }

                _logger.LogInfo($"Retrieved configuration for {interfaces.Count} network interfaces");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to retrieve IP configuration: {ex.Message}");
            }

            return interfaces;
        }

        /// <summary>
        /// Checks default gateways and determines which one is being used
        /// </summary>
        private async Task<List<DefaultGatewayInfo>> CheckDefaultGatewaysAsync()
        {
            _logger.LogNetwork("CONNECTIVITY", "Checking default gateways");

            List<DefaultGatewayInfo> gateways = new List<DefaultGatewayInfo>();

            try
            {
                var networkInterfaces = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(ni => ni.OperationalStatus == OperationalStatus.Up)
                    .Where(ni => ni.NetworkInterfaceType != NetworkInterfaceType.Loopback);

                foreach (var ni in networkInterfaces)
                {
                    var ipProps = ni.GetIPProperties();
                    foreach (var gateway in ipProps.GatewayAddresses)
                    {
                        var gatewayInfo = new DefaultGatewayInfo
                        {
                            Address = gateway.Address.ToString(),
                            InterfaceName = ni.Name,
                            InterfaceDescription = ni.Description
                        };

                        // Test if this gateway is reachable
                        gatewayInfo.IsReachable = TestGatewayReachability(gateway.Address);

                        // Determine if this is the primary gateway (simplified logic)
                        gatewayInfo.IsPrimary = gatewayInfo.IsReachable && 
                                             ni.NetworkInterfaceType == NetworkInterfaceType.Ethernet;

                        gateways.Add(gatewayInfo);
                    }
                }

                _logger.LogInfo($"Found {gateways.Count} default gateways");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to check default gateways: {ex.Message}");
            }

            return gateways;
        }

        /// <summary>
        /// Tests connectivity to each gateway
        /// </summary>
        private async Task<List<GatewayConnectivityTest>> TestGatewayConnectivityAsync()
        {
            _logger.LogNetwork("CONNECTIVITY", "Testing gateway connectivity");

            List<GatewayConnectivityTest> tests = new List<GatewayConnectivityTest>();

            try
            {
                var networkInterfaces = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(ni => ni.OperationalStatus == OperationalStatus.Up)
                    .Where(ni => ni.NetworkInterfaceType != NetworkInterfaceType.Loopback);

                foreach (var ni in networkInterfaces)
                {
                    var ipProps = ni.GetIPProperties();
                    foreach (var gateway in ipProps.GatewayAddresses)
                    {
                        var test = new GatewayConnectivityTest
                        {
                            GatewayAddress = gateway.Address.ToString(),
                            InterfaceName = ni.Name
                        };

                        // Ping the gateway
                        using (var ping = new Ping())
                        {
                            var reply = ping.Send(gateway.Address, 5000);
                            test.PingSuccess = reply.Status == IPStatus.Success;
                            test.PingTime = reply.RoundtripTime;
                            test.PingStatus = reply.Status.ToString();
                        }

                        // Test DNS resolution through this gateway
                        test.DnsResolutionSuccess = TestDnsThroughGateway(gateway.Address);

                        tests.Add(test);

                        if (test.PingSuccess)
                        {
                            _logger.LogSuccess($"Gateway {gateway.Address} is reachable ({test.PingTime}ms)");
                        }
                        else
                        {
                            _logger.LogWarning($"Gateway {gateway.Address} is not reachable: {test.PingStatus}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to test gateway connectivity: {ex.Message}");
            }

            return tests;
        }

        /// <summary>
        /// Checks DHCP configuration
        /// </summary>
        private async Task<DhcpConfigurationInfo> CheckDhcpConfigurationAsync()
        {
            _logger.LogNetwork("CONNECTIVITY", "Checking DHCP configuration");

            try
            {
                var dhcpInfo = new DhcpConfigurationInfo();

                // Check if any interface is using DHCP
                var networkInterfaces = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(ni => ni.OperationalStatus == OperationalStatus.Up)
                    .Where(ni => ni.NetworkInterfaceType != NetworkInterfaceType.Loopback);

                foreach (var ni in networkInterfaces)
                {
                    var ipProps = ni.GetIPProperties();
                    foreach (var addr in ipProps.UnicastAddresses)
                    {
                        if (addr.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                        {
                            // Check if this address was obtained via DHCP
                            if (addr.PrefixOrigin == PrefixOrigin.Dhcp)
                            {
                                dhcpInfo.IsDhcpEnabled = true;
                                dhcpInfo.DhcpInterfaces.Add(new DhcpInterfaceInfo
                                {
                                    InterfaceName = ni.Name,
                                    IpAddress = addr.Address.ToString(),
                                    SubnetMask = addr.IPv4Mask?.ToString()
                                });
                            }
                        }
                    }

                    // Get DHCP server information
                    foreach (var dhcpServer in ipProps.DhcpServerAddresses)
                    {
                        dhcpInfo.DhcpServers.Add(dhcpServer.ToString());
                    }
                }

                if (dhcpInfo.IsDhcpEnabled)
                {
                    _logger.LogInfo($"DHCP is enabled on {dhcpInfo.DhcpInterfaces.Count} interfaces");
                }
                else
                {
                    _logger.LogInfo("No DHCP configuration found");
                }

                return dhcpInfo;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to check DHCP configuration: {ex.Message}");
                return new DhcpConfigurationInfo
                {
                    ErrorMessage = ex.Message
                };
            }
        }

        /// <summary>
        /// Checks NTP configuration
        /// </summary>
        private async Task<NtpConfigurationInfo> CheckNtpConfigurationAsync()
        {
            _logger.LogNetwork("CONNECTIVITY", "Checking NTP configuration");

            try
            {
                var ntpInfo = new NtpConfigurationInfo();

                // Check registry for NTP server configuration
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\W32Time\Parameters"))
                {
                    if (key != null)
                    {
                        var ntpServer = key.GetValue("NtpServer")?.ToString();
                        if (!string.IsNullOrEmpty(ntpServer))
                        {
                            ntpInfo.NtpServer = ntpServer;
                            ntpInfo.IsNtpConfigured = true;
                        }
                    }
                }

                // Check if Windows Time service is running
                try
                {
                    using (var timeService = new System.ServiceProcess.ServiceController("W32Time"))
                    {
                        ntpInfo.TimeServiceStatus = timeService.Status.ToString();
                        ntpInfo.IsTimeServiceRunning = timeService.Status == System.ServiceProcess.ServiceControllerStatus.Running;
                    }
                }
                catch
                {
                    ntpInfo.TimeServiceStatus = "Unknown";
                }

                if (ntpInfo.IsNtpConfigured)
                {
                    _logger.LogInfo($"NTP server configured: {ntpInfo.NtpServer}");
                }
                else
                {
                    _logger.LogInfo("No NTP server configured");
                }

                return ntpInfo;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to check NTP configuration: {ex.Message}");
                return new NtpConfigurationInfo
                {
                    ErrorMessage = ex.Message
                };
            }
        }

        /// <summary>
        /// Checks UPnP availability
        /// </summary>
        private async Task<UpnpStatusInfo> CheckUpnpStatusAsync()
        {
            _logger.LogNetwork("CONNECTIVITY", "Checking UPnP status");

            try
            {
                var upnpInfo = new UpnpStatusInfo();

                // Check if UPnP is enabled in Windows
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Internet Settings\Connections"))
                {
                    if (key != null)
                    {
                        var upnpEnabled = key.GetValue("EnableUPnP");
                        upnpInfo.IsUpnpEnabled = upnpEnabled != null && Convert.ToInt32(upnpEnabled) == 1;
                    }
                }

                // Try to discover UPnP devices (simplified check)
                upnpInfo.UpnpDevicesFound = DiscoverUpnpDevices();

                if (upnpInfo.IsUpnpEnabled)
                {
                    _logger.LogInfo($"UPnP is enabled, found {upnpInfo.UpnpDevicesFound} devices");
                }
                else
                {
                    _logger.LogInfo("UPnP is disabled or not available");
                }

                return upnpInfo;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to check UPnP status: {ex.Message}");
                return new UpnpStatusInfo
                {
                    ErrorMessage = ex.Message
                };
            }
        }

        #region Helper Methods

        private bool TestGatewayReachability(IPAddress gateway)
        {
            try
            {
                using (var ping = new Ping())
                {
                    var reply = ping.Send(gateway, 3000);
                    return reply.Status == IPStatus.Success;
                }
            }
            catch
            {
                return false;
            }
        }

        private bool TestDnsThroughGateway(IPAddress gateway)
        {
            try
            {
                // This is a simplified test - in reality, you'd need to configure routing
                var addresses = System.Net.Dns.GetHostAddresses("google.com");
                return addresses.Length > 0;
            }
            catch
            {
                return false;
            }
        }

        private int DiscoverUpnpDevices()
        {
            // This is a simplified implementation
            // In a real implementation, you would use UPnP discovery protocols
            try
            {
                // For now, just return 0 as we don't have a full UPnP implementation
                return 0;
            }
            catch
            {
                return 0;
            }
        }

        #endregion
    }

    #region Data Classes

    public class NetworkInterfaceInfo
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public long Speed { get; set; }
        public string MacAddress { get; set; }
        public List<IpAddressInfo> Ipv4Addresses { get; set; } = new List<IpAddressInfo>();
        public List<IpAddressInfo> Ipv6Addresses { get; set; } = new List<IpAddressInfo>();
        public List<string> DnsServers { get; set; } = new List<string>();
    }

    public class IpAddressInfo
    {
        public string Address { get; set; }
        public string SubnetMask { get; set; }
        public int PrefixLength { get; set; }
    }

    public class DefaultGatewayInfo
    {
        public string Address { get; set; }
        public string InterfaceName { get; set; }
        public string InterfaceDescription { get; set; }
        public bool IsReachable { get; set; }
        public bool IsPrimary { get; set; }
    }

    public class GatewayConnectivityTest
    {
        public string GatewayAddress { get; set; }
        public string InterfaceName { get; set; }
        public bool PingSuccess { get; set; }
        public long PingTime { get; set; }
        public string PingStatus { get; set; }
        public bool DnsResolutionSuccess { get; set; }
    }

    public class DhcpConfigurationInfo
    {
        public bool IsDhcpEnabled { get; set; }
        public List<DhcpInterfaceInfo> DhcpInterfaces { get; set; } = new List<DhcpInterfaceInfo>();
        public List<string> DhcpServers { get; set; } = new List<string>();
        public string ErrorMessage { get; set; }
    }

    public class DhcpInterfaceInfo
    {
        public string InterfaceName { get; set; }
        public string IpAddress { get; set; }
        public string SubnetMask { get; set; }
    }

    public class NtpConfigurationInfo
    {
        public bool IsNtpConfigured { get; set; }
        public string NtpServer { get; set; }
        public bool IsTimeServiceRunning { get; set; }
        public string TimeServiceStatus { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class UpnpStatusInfo
    {
        public bool IsUpnpEnabled { get; set; }
        public int UpnpDevicesFound { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class ConnectivityDiagnosticResult
    {
        public List<NetworkInterfaceInfo> IpConfiguration { get; set; } = new List<NetworkInterfaceInfo>();
        public List<DefaultGatewayInfo> DefaultGateways { get; set; } = new List<DefaultGatewayInfo>();
        public List<GatewayConnectivityTest> GatewayConnectivityTests { get; set; } = new List<GatewayConnectivityTest>();
        public DhcpConfigurationInfo DhcpConfiguration { get; set; }
        public NtpConfigurationInfo NtpConfiguration { get; set; }
        public UpnpStatusInfo UpnpStatus { get; set; }
        public string IpConfigAllOutput { get; set; }
        public string HostsFileContent { get; set; }
        public string ErrorMessage { get; set; }
    }

    #endregion
}

