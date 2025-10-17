using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using KNetwork.Configuration;

namespace KNetwork.Services
{
    /// <summary>
    /// Service for performing traceroute operations
    /// Traces the network path to specified hosts
    /// </summary>
    public class TraceRouteService
    {
        private readonly AppConfig _config;
        private readonly Logger _logger;

        public TraceRouteService(AppConfig config)
        {
            _config = config;
            _logger = Logger.Instance;
        }

        /// <summary>
        /// Performs traceroute to a single host
        /// </summary>
        public async Task<TraceRouteResult> TraceRouteAsync(string hostname, System.Threading.CancellationToken cancellationToken = default)
        {
            _logger.LogNetwork("TRACEROUTE", $"Starting traceroute to {hostname}");

            List<TraceRouteHop> hops = new List<TraceRouteHop>();
            bool destinationReached = false;

            try
            {
                for (int ttl = 1; ttl <= _config.TraceRouteMaxHops && !destinationReached; ttl++)
                {
                    // Check for cancellation
                    cancellationToken.ThrowIfCancellationRequested();
                    TraceRouteHop hop = await TraceHopAsync(hostname, ttl);
                    hops.Add(hop);

                    _logger.LogDebug($"Hop {ttl}: {hop}");

                    if (hop.Success && hop.Address != null)
                    {
                        // Check if we've reached the destination
                        if (hop.Address.Equals(hostname, StringComparison.OrdinalIgnoreCase) ||
                            hop.Address.Equals(await ResolveHostnameAsync(hostname)))
                        {
                            destinationReached = true;
                            _logger.LogSuccess($"Traceroute to {hostname} completed at hop {ttl}");
                        }
                    }

                    // Add small delay between hops
                    await Task.Delay(100);
                }

                TraceRouteResult result = new TraceRouteResult
                {
                    Hostname = hostname,
                    Hops = hops,
                    Success = destinationReached,
                    TotalHops = hops.Count
                };

                if (destinationReached)
                {
                    _logger.LogSuccess($"Traceroute to {hostname} successful - {hops.Count} hops");
                }
                else
                {
                    _logger.LogWarning($"Traceroute to {hostname} incomplete - {hops.Count} hops (max reached)");
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Traceroute to {hostname} failed with exception: {ex.Message}");
                return new TraceRouteResult
                {
                    Hostname = hostname,
                    Hops = hops,
                    Success = false,
                    TotalHops = hops.Count,
                    ErrorMessage = ex.Message
                };
            }
        }

        /// <summary>
        /// Traces a single hop
        /// </summary>
        private async Task<TraceRouteHop> TraceHopAsync(string hostname, int ttl)
        {
            try
            {
                using (Ping ping = new Ping())
                {
                    PingOptions options = new PingOptions(ttl, true);
                    PingReply reply = await Task.Run(() => 
                        ping.Send(hostname, _config.PingTimeout, new byte[32], options));

                    return new TraceRouteHop
                    {
                        HopNumber = ttl,
                        Success = reply.Status == IPStatus.Success || reply.Status == IPStatus.TtlExpired,
                        Address = reply.Address?.ToString() ?? "*",
                        RoundTripTime = reply.RoundtripTime,
                        Status = reply.Status.ToString()
                    };
                }
            }
            catch (Exception ex)
            {
                return new TraceRouteHop
                {
                    HopNumber = ttl,
                    Success = false,
                    Address = "*",
                    RoundTripTime = 0,
                    Status = "Exception",
                    ErrorMessage = ex.Message
                };
            }
        }

        /// <summary>
        /// Resolves hostname to IP address
        /// </summary>
        private async Task<string> ResolveHostnameAsync(string hostname)
        {
            try
            {
                var addresses = await System.Net.Dns.GetHostAddressesAsync(hostname);
                return addresses.Length > 0 ? addresses[0].ToString() : hostname;
            }
            catch
            {
                return hostname;
            }
        }

        /// <summary>
        /// Performs traceroute to all configured hosts
        /// </summary>
        public async Task<TraceRouteResult[]> TraceRouteAllConfiguredHostsAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            _logger.LogInfo($"Starting traceroute tests to {_config.TraceRouteHosts.Length} configured hosts");

            TraceRouteResult[] results = new TraceRouteResult[_config.TraceRouteHosts.Length];

            for (int i = 0; i < _config.TraceRouteHosts.Length; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                results[i] = await TraceRouteAsync(_config.TraceRouteHosts[i], cancellationToken);
            }

            int successCount = 0;
            foreach (var result in results)
            {
                if (result.Success) successCount++;
            }

            _logger.LogInfo($"Traceroute tests completed: {successCount}/{results.Length} successful");

            return results;
        }
    }

    /// <summary>
    /// Represents a single hop in a traceroute
    /// </summary>
    public class TraceRouteHop
    {
        public int HopNumber { get; set; }
        public bool Success { get; set; }
        public string Address { get; set; }
        public long RoundTripTime { get; set; }
        public string Status { get; set; }
        public string ErrorMessage { get; set; }

        public override string ToString()
        {
            if (Success)
            {
                return $"{HopNumber,2}  {Address,-15}  {RoundTripTime,4}ms";
            }
            else
            {
                return $"{HopNumber,2}  {Address,-15}  *";
            }
        }
    }

    /// <summary>
    /// Represents the complete result of a traceroute operation
    /// </summary>
    public class TraceRouteResult
    {
        public string Hostname { get; set; }
        public List<TraceRouteHop> Hops { get; set; }
        public bool Success { get; set; }
        public int TotalHops { get; set; }
        public string ErrorMessage { get; set; }

        public override string ToString()
        {
            if (Success)
            {
                return $"Traceroute to {Hostname} completed successfully ({TotalHops} hops)";
            }
            else
            {
                return $"Traceroute to {Hostname} failed ({TotalHops} hops)";
            }
        }
    }
}


