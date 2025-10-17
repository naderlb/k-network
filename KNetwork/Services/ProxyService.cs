using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace KNetwork.Services
{
    /// <summary>
    /// Service for checking proxy configuration
    /// Detects system proxy settings and internet options proxy configuration
    /// </summary>
    public class ProxyService
    {
        private readonly Logger _logger;

        public ProxyService()
        {
            _logger = Logger.Instance;
        }

        /// <summary>
        /// Performs comprehensive proxy diagnostics
        /// </summary>
        public async Task<ProxyDiagnosticResult> PerformProxyDiagnosticsAsync()
        {
            _logger.LogInfo("Starting proxy diagnostics");

            ProxyDiagnosticResult result = new ProxyDiagnosticResult();

            try
            {
                // Check system proxy settings
                result.SystemProxySettings = await CheckSystemProxySettingsAsync();
                
                // Check Internet Options proxy settings
                result.InternetOptionsProxy = await CheckInternetOptionsProxyAsync();
                
                // Check registry proxy settings
                result.RegistryProxySettings = await CheckRegistryProxySettingsAsync();
                
                // Test proxy connectivity
                result.ProxyConnectivityTests = await TestProxyConnectivityAsync();

                _logger.LogSuccess("Proxy diagnostics completed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Proxy diagnostics failed: {ex.Message}");
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// Checks system proxy settings using WebRequest.DefaultWebProxy
        /// </summary>
        private async Task<SystemProxySettings> CheckSystemProxySettingsAsync()
        {
            _logger.LogNetwork("PROXY", "Checking system proxy settings");

            try
            {
                var proxy = WebRequest.DefaultWebProxy;
                var settings = new SystemProxySettings
                {
                    IsProxyEnabled = proxy != null && !proxy.IsBypassed(new Uri("http://www.google.com")),
                    ProxyAddress = proxy?.GetProxy(new Uri("http://www.google.com"))?.ToString(),
                    BypassList = proxy?.GetProxy(new Uri("http://localhost"))?.ToString() == "http://localhost" ? "Local addresses bypassed" : "No bypass list"
                };

                if (settings.IsProxyEnabled)
                {
                    _logger.LogInfo($"System proxy enabled: {settings.ProxyAddress}");
                }
                else
                {
                    _logger.LogInfo("No system proxy configured");
                }

                return settings;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to check system proxy settings: {ex.Message}");
                return new SystemProxySettings
                {
                    IsProxyEnabled = false,
                    ErrorMessage = ex.Message
                };
            }
        }

        /// <summary>
        /// Checks Internet Options proxy settings from registry
        /// </summary>
        private async Task<InternetOptionsProxySettings> CheckInternetOptionsProxyAsync()
        {
            _logger.LogNetwork("PROXY", "Checking Internet Options proxy settings");

            try
            {
                var settings = new InternetOptionsProxySettings();

                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Internet Settings"))
                {
                    if (key != null)
                    {
                        var proxyEnable = key.GetValue("ProxyEnable");
                        settings.IsEnabled = proxyEnable != null && Convert.ToInt32(proxyEnable) == 1;

                        if (settings.IsEnabled)
                        {
                            var proxyServer = key.GetValue("ProxyServer")?.ToString();
                            settings.ProxyServer = proxyServer;

                            var proxyOverride = key.GetValue("ProxyOverride")?.ToString();
                            settings.ProxyOverride = proxyOverride;

                            var proxyHttp = key.GetValue("ProxyHttp1.1")?.ToString();
                            settings.UseHttp1_1 = proxyHttp != null && Convert.ToInt32(proxyHttp) == 1;

                            _logger.LogInfo($"Internet Options proxy enabled: {proxyServer}");
                        }
                        else
                        {
                            _logger.LogInfo("Internet Options proxy disabled");
                        }
                    }
                }

                return settings;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to check Internet Options proxy settings: {ex.Message}");
                return new InternetOptionsProxySettings
                {
                    IsEnabled = false,
                    ErrorMessage = ex.Message
                };
            }
        }

        /// <summary>
        /// Checks additional registry proxy settings
        /// </summary>
        private async Task<RegistryProxySettings> CheckRegistryProxySettingsAsync()
        {
            _logger.LogNetwork("PROXY", "Checking registry proxy settings");

            try
            {
                var settings = new RegistryProxySettings();

                // Check for WinHTTP proxy settings
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Internet Settings\Connections"))
                {
                    if (key != null)
                    {
                        var defaultConnectionSettings = key.GetValue("DefaultConnectionSettings") as byte[];
                        if (defaultConnectionSettings != null && defaultConnectionSettings.Length > 0)
                        {
                            // Parse the binary data to extract proxy information
                            settings.WinHttpProxyConfigured = true;
                            settings.DefaultConnectionSettings = Convert.ToBase64String(defaultConnectionSettings);
                        }
                    }
                }

                // Check for PAC (Proxy Auto-Configuration) file
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Internet Settings"))
                {
                    if (key != null)
                    {
                        var autoConfigUrl = key.GetValue("AutoConfigURL")?.ToString();
                        settings.PacFileUrl = autoConfigUrl;
                        settings.IsPacEnabled = !string.IsNullOrEmpty(autoConfigUrl);
                    }
                }

                if (settings.IsPacEnabled)
                {
                    _logger.LogInfo($"PAC file configured: {settings.PacFileUrl}");
                }

                return settings;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to check registry proxy settings: {ex.Message}");
                return new RegistryProxySettings
                {
                    ErrorMessage = ex.Message
                };
            }
        }

        /// <summary>
        /// Tests proxy connectivity
        /// </summary>
        private async Task<List<ProxyConnectivityTest>> TestProxyConnectivityAsync()
        {
            _logger.LogNetwork("PROXY", "Testing proxy connectivity");

            List<ProxyConnectivityTest> tests = new List<ProxyConnectivityTest>();

            // Test direct connection
            tests.Add(await TestDirectConnectionAsync());

            // Test through system proxy
            tests.Add(await TestSystemProxyConnectionAsync());

            return tests;
        }

        /// <summary>
        /// Tests direct connection without proxy
        /// </summary>
        private async Task<ProxyConnectivityTest> TestDirectConnectionAsync()
        {
            var test = new ProxyConnectivityTest
            {
                TestName = "Direct Connection",
                ProxyUsed = "None"
            };

            try
            {
                using (var client = new WebClient())
                {
                    client.Proxy = null; // Disable proxy
                    var result = await client.DownloadStringTaskAsync("http://www.google.com");
                    test.Success = !string.IsNullOrEmpty(result);
                    test.ResponseTime = DateTime.Now; // Simplified timing
                }

                if (test.Success)
                {
                    _logger.LogSuccess("Direct connection test successful");
                }
                else
                {
                    _logger.LogWarning("Direct connection test failed");
                }
            }
            catch (Exception ex)
            {
                test.Success = false;
                test.ErrorMessage = ex.Message;
                _logger.LogError($"Direct connection test failed: {ex.Message}");
            }

            return test;
        }

        /// <summary>
        /// Tests connection through system proxy
        /// </summary>
        private async Task<ProxyConnectivityTest> TestSystemProxyConnectionAsync()
        {
            var test = new ProxyConnectivityTest
            {
                TestName = "System Proxy Connection",
                ProxyUsed = "Default"
            };

            try
            {
                using (var client = new WebClient())
                {
                    // Use default proxy settings
                    var result = await client.DownloadStringTaskAsync("http://www.google.com");
                    test.Success = !string.IsNullOrEmpty(result);
                    test.ResponseTime = DateTime.Now; // Simplified timing
                }

                if (test.Success)
                {
                    _logger.LogSuccess("System proxy connection test successful");
                }
                else
                {
                    _logger.LogWarning("System proxy connection test failed");
                }
            }
            catch (Exception ex)
            {
                test.Success = false;
                test.ErrorMessage = ex.Message;
                _logger.LogError($"System proxy connection test failed: {ex.Message}");
            }

            return test;
        }
    }

    #region Data Classes

    public class SystemProxySettings
    {
        public bool IsProxyEnabled { get; set; }
        public string ProxyAddress { get; set; }
        public string BypassList { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class InternetOptionsProxySettings
    {
        public bool IsEnabled { get; set; }
        public string ProxyServer { get; set; }
        public string ProxyOverride { get; set; }
        public bool UseHttp1_1 { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class RegistryProxySettings
    {
        public bool WinHttpProxyConfigured { get; set; }
        public string DefaultConnectionSettings { get; set; }
        public bool IsPacEnabled { get; set; }
        public string PacFileUrl { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class ProxyConnectivityTest
    {
        public string TestName { get; set; }
        public string ProxyUsed { get; set; }
        public bool Success { get; set; }
        public DateTime ResponseTime { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class ProxyDiagnosticResult
    {
        public SystemProxySettings SystemProxySettings { get; set; }
        public InternetOptionsProxySettings InternetOptionsProxy { get; set; }
        public RegistryProxySettings RegistryProxySettings { get; set; }
        public List<ProxyConnectivityTest> ProxyConnectivityTests { get; set; } = new List<ProxyConnectivityTest>();
        public string ErrorMessage { get; set; }
    }

    #endregion
}


