using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading.Tasks;
using KNetwork.Configuration;

namespace KNetwork.Services
{
    /// <summary>
    /// Service for performing TCP ping operations
    /// Tests TCP connectivity to specified hosts and ports
    /// </summary>
    public class TcpPingService
    {
        private readonly AppConfig _config;
        private readonly Logger _logger;

        public TcpPingService(AppConfig config)
        {
            _config = config;
            _logger = Logger.Instance;
        }

        /// <summary>
        /// Performs TCP ping to a single host and port
        /// </summary>
        public async Task<TcpPingResult> TcpPingAsync(string hostname, int port, int timeoutMs = 5000)
        {
            _logger.LogNetwork("TCP PING", $"Starting TCP ping to {hostname}:{port}");

            var stopwatch = Stopwatch.StartNew();
            var result = new TcpPingResult
            {
                Hostname = hostname,
                Port = port,
                StartTime = DateTime.Now
            };

            try
            {
                using (var client = new TcpClient())
                {
                    var connectTask = client.ConnectAsync(hostname, port);
                    var timeoutTask = Task.Delay(timeoutMs);

                    var completedTask = await Task.WhenAny(connectTask, timeoutTask);

                    stopwatch.Stop();
                    result.ResponseTime = stopwatch.ElapsedMilliseconds;

                    if (completedTask == connectTask && !connectTask.IsFaulted)
                    {
                        result.Success = true;
                        result.Status = "Connected";
                        result.ErrorMessage = null;

                        // Get local endpoint information
                        if (client.Connected)
                        {
                            var localEndPoint = client.Client.LocalEndPoint as IPEndPoint;
                            if (localEndPoint != null)
                            {
                                result.LocalAddress = localEndPoint.Address.ToString();
                                result.LocalPort = localEndPoint.Port;
                            }

                            var remoteEndPoint = client.Client.RemoteEndPoint as IPEndPoint;
                            if (remoteEndPoint != null)
                            {
                                result.RemoteAddress = remoteEndPoint.Address.ToString();
                            }
                        }

                        _logger.LogSuccess($"TCP ping to {hostname}:{port} successful - {result.ResponseTime}ms");
                    }
                    else
                    {
                        result.Success = false;
                        result.Status = "Timeout";
                        result.ErrorMessage = "Connection timeout";

                        if (connectTask.IsFaulted)
                        {
                            result.ErrorMessage = connectTask.Exception?.GetBaseException().Message ?? "Connection failed";
                            result.Status = "Failed";
                        }

                        _logger.LogError($"TCP ping to {hostname}:{port} failed - {result.Status}: {result.ErrorMessage}");
                    }
                }
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                result.ResponseTime = stopwatch.ElapsedMilliseconds;
                result.Success = false;
                result.Status = "Exception";
                result.ErrorMessage = ex.Message;

                _logger.LogError($"TCP ping to {hostname}:{port} failed with exception: {ex.Message}");
            }

            result.EndTime = DateTime.Now;
            return result;
        }

        /// <summary>
        /// Performs TCP ping to configured host:port targets
        /// </summary>
        public async Task<TcpPingResult[]> TcpPingConfiguredTargetsAsync()
        {
            if (_config.TcpPingTargets == null || _config.TcpPingTargets.Length == 0)
            {
                _logger.LogWarning("No TCP ping targets configured");
                return new TcpPingResult[0];
            }

            _logger.LogInfo($"Starting TCP ping to {_config.TcpPingTargets.Length} configured targets");

            var results = new List<TcpPingResult>();
            foreach (var target in _config.TcpPingTargets)
            {
                try
                {
                    var parts = target.Split(':');
                    var host = parts[0];
                    var port = parts.Length > 1 ? int.Parse(parts[1]) : 80;
                    var result = await TcpPingAsync(host, port, 5000);
                    results.Add(result);
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Invalid TCP target '{target}': {ex.Message}");
                    results.Add(new TcpPingResult
                    {
                        Hostname = target,
                        Port = 0,
                        Success = false,
                        Status = "Invalid Target",
                        ErrorMessage = ex.Message
                    });
                }
            }

            int successCount = 0;
            foreach (var result in results)
            {
                if (result.Success) successCount++;
            }

            _logger.LogInfo($"TCP ping completed: {successCount}/{results.Count} successful");
            return results.ToArray();
        }

        /// <summary>
        // Removed in favor of TcpPingConfiguredTargetsAsync

        /// <summary>
        /// Performs continuous TCP ping monitoring
        /// </summary>
        public async Task StartContinuousTcpPingAsync(string hostname, int port, int count, Action<TcpPingResult> onResult)
        {
            _logger.LogInfo($"Starting continuous TCP ping to {hostname}:{port} ({count} attempts)");

            for (int i = 0; i < count; i++)
            {
                var result = await TcpPingAsync(hostname, port);
                onResult?.Invoke(result);

                if (i < count - 1) // Don't wait after the last ping
                {
                    await Task.Delay(1000); // Wait 1 second between pings
                }
            }

            _logger.LogInfo($"Continuous TCP ping to {hostname}:{port} completed");
        }

        /// <summary>
        /// Tests specific service ports
        /// </summary>
        public async Task<TcpPingResult[]> TestServicePortsAsync(string hostname, int[] ports)
        {
            _logger.LogInfo($"Testing specific service ports on {hostname}");

            var results = new List<TcpPingResult>();

            foreach (var port in ports)
            {
                var result = await TcpPingAsync(hostname, port);
                results.Add(result);
            }

            return results.ToArray();
        }
    }

    /// <summary>
    /// Represents the result of a TCP ping operation
    /// </summary>
    public class TcpPingResult
    {
        public string Hostname { get; set; }
        public int Port { get; set; }
        public bool Success { get; set; }
        public long ResponseTime { get; set; }
        public string Status { get; set; }
        public string ErrorMessage { get; set; }
        public string LocalAddress { get; set; }
        public int LocalPort { get; set; }
        public string RemoteAddress { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public override string ToString()
        {
            if (Success)
            {
                return $"TCP {Hostname}:{Port} - Connected ({ResponseTime}ms) - Local: {LocalAddress}:{LocalPort}";
            }
            else
            {
                return $"TCP {Hostname}:{Port} - {Status} - {ErrorMessage}";
            }
        }
    }
}
