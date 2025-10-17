using System;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using KNetwork.Configuration;

namespace KNetwork.Services
{
    /// <summary>
    /// Service for performing ping operations
    /// Tests network connectivity to specified hosts
    /// </summary>
    public class PingService
    {
        private readonly AppConfig _config;
        private readonly Logger _logger;

        public PingService(AppConfig config)
        {
            _config = config;
            _logger = Logger.Instance;
        }

        /// <summary>
        /// Pings a single host
        /// </summary>
        public async Task<PingResult> PingHostAsync(string hostname)
        {
            _logger.LogNetwork("PING", $"Starting ping to {hostname}");

            try
            {
                using (Ping ping = new Ping())
                {
                    PingReply reply = await Task.Run(() => 
                        ping.Send(hostname, _config.PingTimeout));

                    PingResult result = new PingResult
                    {
                        Hostname = hostname,
                        Success = reply.Status == IPStatus.Success,
                        RoundTripTime = reply.RoundtripTime,
                        Status = reply.Status.ToString(),
                        Address = reply.Address?.ToString() ?? "Unknown"
                    };

                    if (result.Success)
                    {
                        _logger.LogSuccess($"Ping to {hostname} successful - {result.RoundTripTime}ms");
                    }
                    else
                    {
                        _logger.LogError($"Ping to {hostname} failed - {result.Status}");
                    }

                    return result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ping to {hostname} failed with exception: {ex.Message}");
                return new PingResult
                {
                    Hostname = hostname,
                    Success = false,
                    RoundTripTime = 0,
                    Status = "Exception",
                    Address = "Unknown",
                    ErrorMessage = ex.Message
                };
            }
        }

        /// <summary>
        /// Pings multiple hosts from configuration
        /// </summary>
        public async Task<PingResult[]> PingAllConfiguredHostsAsync()
        {
            _logger.LogInfo($"Starting ping tests to {_config.PingHosts.Length} configured hosts");

            PingResult[] results = new PingResult[_config.PingHosts.Length];

            for (int i = 0; i < _config.PingHosts.Length; i++)
            {
                results[i] = await PingHostAsync(_config.PingHosts[i]);
            }

            int successCount = 0;
            foreach (var result in results)
            {
                if (result.Success) successCount++;
            }

            _logger.LogInfo($"Ping tests completed: {successCount}/{results.Length} successful");

            return results;
        }

        /// <summary>
        /// Performs continuous ping to a host
        /// </summary>
        public async Task StartContinuousPingAsync(string hostname, int count, Action<PingResult> onResult)
        {
            _logger.LogInfo($"Starting continuous ping to {hostname} ({count} packets)");

            for (int i = 0; i < count; i++)
            {
                PingResult result = await PingHostAsync(hostname);
                onResult?.Invoke(result);

                if (i < count - 1) // Don't wait after the last ping
                {
                    await Task.Delay(1000); // Wait 1 second between pings
                }
            }

            _logger.LogInfo($"Continuous ping to {hostname} completed");
        }
    }

    /// <summary>
    /// Represents the result of a ping operation
    /// </summary>
    public class PingResult
    {
        public string Hostname { get; set; }
        public bool Success { get; set; }
        public long RoundTripTime { get; set; }
        public string Status { get; set; }
        public string Address { get; set; }
        public string ErrorMessage { get; set; }

        public override string ToString()
        {
            if (Success)
            {
                return $"Reply from {Address}: time={RoundTripTime}ms";
            }
            else
            {
                return $"Ping failed to {Hostname}: {Status}";
            }
        }
    }
}


