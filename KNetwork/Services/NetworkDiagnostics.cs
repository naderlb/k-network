using System;
using System.Threading.Tasks;
using KNetwork.Configuration;

namespace KNetwork.Services
{
    /// <summary>
    /// Central coordinator for all network diagnostic services
    /// Orchestrates the execution of various network tests
    /// </summary>
    public class NetworkDiagnostics
    {
        private readonly AppConfig _config;
        private readonly Logger _logger;
        private readonly PingService _pingService;
        private readonly TraceRouteService _traceRouteService;
        private readonly DnsService _dnsService;
        private readonly ProxyService _proxyService;
        private readonly ConnectivityService _connectivityService;
        private readonly TcpPingService _tcpPingService;
        private readonly StunService _stunService;
        private readonly MtuService _mtuService;

        public NetworkDiagnostics(AppConfig config)
        {
            _config = config;
            _logger = Logger.Instance;
            _pingService = new PingService(config);
            _traceRouteService = new TraceRouteService(config);
            _dnsService = new DnsService(config);
            _proxyService = new ProxyService();
            _connectivityService = new ConnectivityService();
            _tcpPingService = new TcpPingService(config);
            _stunService = new StunService();
            _mtuService = new MtuService(config);
        }

        /// <summary>
        /// Runs all network diagnostics
        /// </summary>
        public async Task<NetworkDiagnosticResult> RunAllDiagnosticsAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            _logger.LogInfo("Starting comprehensive network diagnostics");

            var result = new NetworkDiagnosticResult
            {
                StartTime = DateTime.Now
            };

            try
            {
                // Check for cancellation before starting
                cancellationToken.ThrowIfCancellationRequested();
                
                // Run all diagnostic tests in parallel for better performance
                _logger.LogInfo("Starting 8 diagnostic tests in parallel...");
                var tasks = new Task[]
                {
                    Task.Run(async () => {
                        cancellationToken.ThrowIfCancellationRequested();
                        _logger.LogInfo("===========================================");
                        _logger.LogInfo("           PING SERVICE STARTING");
                        _logger.LogInfo("===========================================");
                        result.PingResults = await _pingService.PingAllConfiguredHostsAsync();
                        _logger.LogInfo("===========================================");
                        _logger.LogInfo("           PING SERVICE COMPLETED");
                        _logger.LogInfo("===========================================");
                    }, cancellationToken),
                    Task.Run(async () => {
                        cancellationToken.ThrowIfCancellationRequested();
                        _logger.LogInfo("===========================================");
                        _logger.LogInfo("        TRACE ROUTE SERVICE STARTING");
                        _logger.LogInfo("===========================================");
                        result.TraceRouteResults = await _traceRouteService.TraceRouteAllConfiguredHostsAsync(cancellationToken);
                        _logger.LogInfo("===========================================");
                        _logger.LogInfo("        TRACE ROUTE SERVICE COMPLETED");
                        _logger.LogInfo("===========================================");
                    }, cancellationToken),
                    Task.Run(async () => {
                        cancellationToken.ThrowIfCancellationRequested();
                        _logger.LogInfo("===========================================");
                        _logger.LogInfo("           DNS SERVICE STARTING");
                        _logger.LogInfo("===========================================");
                        result.DnsResults = await _dnsService.PerformDnsDiagnosticsAsync();
                        _logger.LogInfo("===========================================");
                        _logger.LogInfo("           DNS SERVICE COMPLETED");
                        _logger.LogInfo("===========================================");
                    }, cancellationToken),
                    Task.Run(async () => {
                        cancellationToken.ThrowIfCancellationRequested();
                        _logger.LogInfo("===========================================");
                        _logger.LogInfo("          PROXY SERVICE STARTING");
                        _logger.LogInfo("===========================================");
                        result.ProxyResults = await _proxyService.PerformProxyDiagnosticsAsync();
                        _logger.LogInfo("===========================================");
                        _logger.LogInfo("          PROXY SERVICE COMPLETED");
                        _logger.LogInfo("===========================================");
                    }, cancellationToken),
                    Task.Run(async () => {
                        cancellationToken.ThrowIfCancellationRequested();
                        _logger.LogInfo("===========================================");
                        _logger.LogInfo("       CONNECTIVITY SERVICE STARTING");
                        _logger.LogInfo("===========================================");
                        result.ConnectivityResults = await _connectivityService.PerformConnectivityDiagnosticsAsync();
                        
                        // Display detailed connectivity results
                        if (result.ConnectivityResults != null)
                        {
                            _logger.LogInfo("=== CONNECTIVITY DIAGNOSTIC RESULTS ===");
                            _logger.LogInfo($"Network Interfaces: {result.ConnectivityResults.IpConfiguration.Count}");
                            foreach (var iface in result.ConnectivityResults.IpConfiguration)
                            {
                                _logger.LogInfo($"  {iface.Name}: {iface.Type}");
                                foreach (var ip in iface.Ipv4Addresses)
                                {
                                    _logger.LogInfo($"    IPv4: {ip.Address}/{ip.PrefixLength}");
                                }
                            }
                            
                            _logger.LogInfo($"Default Gateways: {result.ConnectivityResults.DefaultGateways.Count}");
                            foreach (var gateway in result.ConnectivityResults.DefaultGateways)
                            {
                                _logger.LogInfo($"  {gateway.Address} ({(gateway.IsReachable ? "Reachable" : "Unreachable")})");
                            }
                            
                            _logger.LogInfo($"DHCP: {(result.ConnectivityResults.DhcpConfiguration.IsDhcpEnabled ? "Enabled" : "Disabled")}");
                            if (result.ConnectivityResults.DhcpConfiguration.IsDhcpEnabled)
                            {
                                _logger.LogInfo($"  Servers: {string.Join(", ", result.ConnectivityResults.DhcpConfiguration.DhcpServers)}");
                            }
                            
                            // Display hosts file content
                            _logger.LogInfo("=== HOSTS FILE CONTENT ===");
                            _logger.LogInfo(result.ConnectivityResults.HostsFileContent);
                            
                            // Display ipconfig /all output
                            _logger.LogInfo("=== IPCONFIG /ALL OUTPUT ===");
                            _logger.LogInfo(result.ConnectivityResults.IpConfigAllOutput);
                        }
                        
                        _logger.LogInfo("===========================================");
                        _logger.LogInfo("       CONNECTIVITY SERVICE COMPLETED");
                        _logger.LogInfo("===========================================");
                    }, cancellationToken),
                    Task.Run(async () => {
                        cancellationToken.ThrowIfCancellationRequested();
                        _logger.LogInfo("===========================================");
                        _logger.LogInfo("         TCP PING SERVICE STARTING");
                        _logger.LogInfo("===========================================");
                        result.TcpPingResults = await _tcpPingService.TcpPingConfiguredTargetsAsync();
                        _logger.LogInfo("===========================================");
                        _logger.LogInfo("         TCP PING SERVICE COMPLETED");
                        _logger.LogInfo("===========================================");
                    }, cancellationToken),
                    Task.Run(async () => {
                        cancellationToken.ThrowIfCancellationRequested();
                        _logger.LogInfo("===========================================");
                        _logger.LogInfo("           STUN SERVICE STARTING");
                        _logger.LogInfo("===========================================");
                        result.StunResults = await _stunService.PerformStunAnalysisAsync();
                        _logger.LogInfo("===========================================");
                        _logger.LogInfo("           STUN SERVICE COMPLETED");
                        _logger.LogInfo("===========================================");
                    }, cancellationToken),
                    Task.Run(async () => {
                        cancellationToken.ThrowIfCancellationRequested();
                        _logger.LogInfo("===========================================");
                        _logger.LogInfo("            MTU SERVICE STARTING");
                        _logger.LogInfo("===========================================");
                        result.MtuResults = await _mtuService.PerformMtuAnalysisAsync();
                        _logger.LogInfo("===========================================");
                        _logger.LogInfo("            MTU SERVICE COMPLETED");
                        _logger.LogInfo("===========================================");
                    }, cancellationToken)
                };

                await Task.WhenAll(tasks);

                result.EndTime = DateTime.Now;
                result.Duration = result.EndTime - result.StartTime;
                result.Success = true;

                _logger.LogSuccess($"Network diagnostics completed successfully in {result.Duration.TotalSeconds:F2} seconds");
            }
            catch (OperationCanceledException)
            {
                result.EndTime = DateTime.Now;
                result.Duration = result.EndTime - result.StartTime;
                result.Success = false;
                result.ErrorMessage = "Operation was cancelled by user";

                _logger.LogWarning("Network diagnostics cancelled by user");
            }
            catch (Exception ex)
            {
                result.EndTime = DateTime.Now;
                result.Duration = result.EndTime - result.StartTime;
                result.Success = false;
                result.ErrorMessage = ex.Message;

                _logger.LogError($"Network diagnostics failed: {ex.Message}");
            }

            return result;
        }

        /// <summary>
        /// Runs only ping diagnostics
        /// </summary>
        public async Task<PingResult[]> RunPingDiagnosticsAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            _logger.LogInfo("Running ping diagnostics");
            return await _pingService.PingAllConfiguredHostsAsync();
        }

        /// <summary>
        /// Runs only traceroute diagnostics
        /// </summary>
        public async Task<TraceRouteResult[]> RunTraceRouteDiagnosticsAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            _logger.LogInfo("Running traceroute diagnostics");
            return await _traceRouteService.TraceRouteAllConfiguredHostsAsync();
        }

        /// <summary>
        /// Runs only DNS diagnostics
        /// </summary>
        public async Task<DnsDiagnosticResult> RunDnsDiagnosticsAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            _logger.LogInfo("Running DNS diagnostics");
            return await _dnsService.PerformDnsDiagnosticsAsync();
        }

        /// <summary>
        /// Runs only proxy diagnostics
        /// </summary>
        public async Task<ProxyDiagnosticResult> RunProxyDiagnosticsAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            _logger.LogInfo("Running proxy diagnostics");
            return await _proxyService.PerformProxyDiagnosticsAsync();
        }

        /// <summary>
        /// Runs only connectivity diagnostics
        /// </summary>
        public async Task<ConnectivityDiagnosticResult> RunConnectivityDiagnosticsAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            _logger.LogInfo("Running connectivity diagnostics");
            return await _connectivityService.PerformConnectivityDiagnosticsAsync();
        }

        /// <summary>
        /// Runs a custom ping test to a specific host
        /// </summary>
        public async Task<PingResult> RunCustomPingAsync(string hostname)
        {
            _logger.LogInfo($"Running custom ping test to {hostname}");
            return await _pingService.PingHostAsync(hostname);
        }

        /// <summary>
        /// Runs a custom traceroute test to a specific host
        /// </summary>
        public async Task<TraceRouteResult> RunCustomTraceRouteAsync(string hostname)
        {
            _logger.LogInfo($"Running custom traceroute test to {hostname}");
            return await _traceRouteService.TraceRouteAsync(hostname);
        }

        /// <summary>
        /// Starts continuous ping monitoring
        /// </summary>
        public async Task StartContinuousPingAsync(string hostname, int count, Action<PingResult> onResult)
        {
            _logger.LogInfo($"Starting continuous ping monitoring to {hostname}");
            await _pingService.StartContinuousPingAsync(hostname, count, onResult);
        }
    }

    /// <summary>
    /// Comprehensive result of all network diagnostics
    /// </summary>
    public class NetworkDiagnosticResult
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public TimeSpan Duration { get; set; }
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }

        // Individual diagnostic results
        public PingResult[] PingResults { get; set; } = new PingResult[0];
        public TraceRouteResult[] TraceRouteResults { get; set; } = new TraceRouteResult[0];
        public DnsDiagnosticResult DnsResults { get; set; }
        public ProxyDiagnosticResult ProxyResults { get; set; }
        public ConnectivityDiagnosticResult ConnectivityResults { get; set; }
        public TcpPingResult[] TcpPingResults { get; set; } = new TcpPingResult[0];
        public StunResult StunResults { get; set; }
        public MtuResult MtuResults { get; set; }

        /// <summary>
        /// Gets a summary of the diagnostic results
        /// </summary>
        public string GetSummary()
        {
            var summary = $"Network Diagnostics Summary ({Duration.TotalSeconds:F2}s)\n";
            summary += $"Status: {(Success ? "Completed Successfully" : "Failed")}\n\n";

            if (PingResults.Length > 0)
            {
                int pingSuccess = 0;
                foreach (var ping in PingResults)
                {
                    if (ping.Success) pingSuccess++;
                }
                summary += $"Ping Tests: {pingSuccess}/{PingResults.Length} successful\n";
            }

            if (TraceRouteResults.Length > 0)
            {
                int traceSuccess = 0;
                foreach (var trace in TraceRouteResults)
                {
                    if (trace.Success) traceSuccess++;
                }
                summary += $"Traceroute Tests: {traceSuccess}/{TraceRouteResults.Length} successful\n";
            }

            if (DnsResults != null)
            {
                summary += $"DNS Tests: {(DnsResults.ErrorMessage == null ? "Completed" : "Failed")}\n";
            }

            if (ProxyResults != null)
            {
                summary += $"Proxy Tests: {(ProxyResults.ErrorMessage == null ? "Completed" : "Failed")}\n";
            }

            if (ConnectivityResults != null)
            {
                summary += $"Connectivity Tests: {(ConnectivityResults.ErrorMessage == null ? "Completed" : "Failed")}\n";
            }

            if (TcpPingResults.Length > 0)
            {
                int tcpPingSuccess = 0;
                foreach (var tcpPing in TcpPingResults)
                {
                    if (tcpPing.Success) tcpPingSuccess++;
                }
                summary += $"TCP Ping Tests: {tcpPingSuccess}/{TcpPingResults.Length} successful\n";
            }

            if (StunResults != null)
            {
                summary += $"STUN Tests: {(StunResults.ErrorMessage == null ? "Completed" : "Failed")}\n";
            }

            if (MtuResults != null)
            {
                summary += $"MTU Tests: {(MtuResults.ErrorMessage == null ? "Completed" : "Failed")}\n";
            }

            return summary;
        }
    }
}

