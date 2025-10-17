using System;
using System.Configuration;
using System.IO;
using System.Windows.Forms;
using System.Xml;

namespace KNetwork.Configuration
{
    /// <summary>
    /// Manages application configuration settings
    /// Handles loading, saving, and validation of configuration files
    /// </summary>
    public class AppConfig
    {
        private string _configFilePath;
        private XmlDocument _configDoc;

        public AppConfig()
        {
            _configFilePath = Path.Combine(Application.StartupPath, "config.xml");
            LoadConfiguration();
        }

        public AppConfig(string configFilePath)
        {
            _configFilePath = configFilePath;
            LoadConfiguration();
        }

        // Configuration properties
        public string[] PingHosts { get; set; } = { "8.8.8.8", "1.1.1.1", "google.com" };
        public string[] TraceRouteHosts { get; set; } = { "google.com", "microsoft.com" };
        public string[] DnsServers { get; set; } = { "8.8.8.8", "1.1.1.1", "208.67.222.222" };
        public int PingTimeout { get; set; } = 5000;
        public int TraceRouteMaxHops { get; set; } = 30;
        public int DnsTimeout { get; set; } = 5000;
        public string LogDirectory { get; set; } = "logs";
        public string LogFileName { get; set; } = "knetwork.log";
        public bool EnableDetailedLogging { get; set; } = true;
        // TCP ping targets in form host:port
        public string[] TcpPingTargets { get; set; } = { "naderb.org:80", "naderb.org:443" };

        /// <summary>
        /// Loads configuration from XML file
        /// </summary>
        private void LoadConfiguration()
        {
            try
            {
                if (File.Exists(_configFilePath))
                {
                    _configDoc = new XmlDocument();
                    _configDoc.Load(_configFilePath);
                    ParseConfiguration();
                }
                else
                {
                    CreateDefaultConfiguration();
                }
            }
            catch (Exception ex)
            {
                // If loading fails, create default configuration
                CreateDefaultConfiguration();
                System.Diagnostics.Debug.WriteLine($"Failed to load configuration: {ex.Message}");
            }
        }

        /// <summary>
        /// Creates default configuration file
        /// </summary>
        private void CreateDefaultConfiguration()
        {
            _configDoc = new XmlDocument();
            XmlDeclaration xmlDeclaration = _configDoc.CreateXmlDeclaration("1.0", "UTF-8", null);
            _configDoc.AppendChild(xmlDeclaration);

            XmlElement root = _configDoc.CreateElement("KNetworkConfig");
            _configDoc.AppendChild(root);

            // Add configuration sections
            AddConfigSection("PingHosts", PingHosts);
            AddConfigSection("TraceRouteHosts", TraceRouteHosts);
            AddConfigSection("DnsServers", DnsServers);
            AddConfigValue("PingTimeout", PingTimeout.ToString());
            AddConfigValue("TraceRouteMaxHops", TraceRouteMaxHops.ToString());
            AddConfigValue("DnsTimeout", DnsTimeout.ToString());
            AddConfigValue("LogDirectory", LogDirectory);
            AddConfigValue("LogFileName", LogFileName);
            AddConfigValue("EnableDetailedLogging", EnableDetailedLogging.ToString());
            AddConfigSection("TcpPingTargets", TcpPingTargets);

            SaveConfiguration();
        }

        /// <summary>
        /// Parses configuration from loaded XML document
        /// </summary>
        private void ParseConfiguration()
        {
            if (_configDoc == null) return;

            try
            {
                PingHosts = GetStringArray("PingHosts", new[] { "8.8.8.8", "1.1.1.1", "google.com" });
                TraceRouteHosts = GetStringArray("TraceRouteHosts", new[] { "google.com", "microsoft.com" });
                DnsServers = GetStringArray("DnsServers", new[] { "8.8.8.8", "1.1.1.1", "208.67.222.222" });
                PingTimeout = GetIntValue("PingTimeout", 5000);
                TraceRouteMaxHops = GetIntValue("TraceRouteMaxHops", 30);
                DnsTimeout = GetIntValue("DnsTimeout", 5000);
                LogDirectory = GetStringValue("LogDirectory", "logs");
                LogFileName = GetStringValue("LogFileName", "knetwork.log");
                EnableDetailedLogging = GetBoolValue("EnableDetailedLogging", true);
                TcpPingTargets = GetStringArray("TcpPingTargets", new[] { "naderb.org:80", "naderb.org:443" });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to parse configuration: {ex.Message}");
            }
        }

        /// <summary>
        /// Saves current configuration to file
        /// </summary>
        public void SaveConfiguration()
        {
            try
            {
                if (_configDoc == null)
                {
                    CreateDefaultConfiguration();
                    return;
                }

                // Update XML with current values
                UpdateConfigSection("PingHosts", PingHosts);
                UpdateConfigSection("TraceRouteHosts", TraceRouteHosts);
                UpdateConfigSection("DnsServers", DnsServers);
                UpdateConfigValue("PingTimeout", PingTimeout.ToString());
                UpdateConfigValue("TraceRouteMaxHops", TraceRouteMaxHops.ToString());
                UpdateConfigValue("DnsTimeout", DnsTimeout.ToString());
                UpdateConfigValue("LogDirectory", LogDirectory);
                UpdateConfigValue("LogFileName", LogFileName);
                UpdateConfigValue("EnableDetailedLogging", EnableDetailedLogging.ToString());
                UpdateConfigSection("TcpPingTargets", TcpPingTargets);

                // Ensure directory exists
                string directory = Path.GetDirectoryName(_configFilePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                _configDoc.Save(_configFilePath);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to save configuration: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Reloads configuration from file
        /// </summary>
        public void ReloadConfiguration()
        {
            LoadConfiguration();
        }

        #region Helper Methods

        private void AddConfigSection(string name, string[] values)
        {
            XmlElement root = _configDoc.DocumentElement;
            XmlElement section = _configDoc.CreateElement(name);
            
            foreach (string value in values)
            {
                XmlElement item = _configDoc.CreateElement("Item");
                item.InnerText = value;
                section.AppendChild(item);
            }
            
            root.AppendChild(section);
        }

        private void AddConfigValue(string name, string value)
        {
            XmlElement root = _configDoc.DocumentElement;
            XmlElement element = _configDoc.CreateElement(name);
            element.InnerText = value;
            root.AppendChild(element);
        }

        private void UpdateConfigSection(string name, string[] values)
        {
            XmlElement root = _configDoc.DocumentElement;
            XmlElement section = root.SelectSingleNode(name) as XmlElement;
            
            if (section != null)
            {
                root.RemoveChild(section);
            }
            
            AddConfigSection(name, values);
        }

        private void UpdateConfigValue(string name, string value)
        {
            XmlElement root = _configDoc.DocumentElement;
            XmlElement element = root.SelectSingleNode(name) as XmlElement;
            
            if (element != null)
            {
                element.InnerText = value;
            }
            else
            {
                AddConfigValue(name, value);
            }
        }

        private string[] GetStringArray(string name, string[] defaultValue)
        {
            try
            {
                XmlNodeList nodes = _configDoc.SelectNodes($"//{name}/Item");
                if (nodes != null && nodes.Count > 0)
                {
                    string[] result = new string[nodes.Count];
                    for (int i = 0; i < nodes.Count; i++)
                    {
                        result[i] = nodes[i].InnerText;
                    }
                    return result;
                }
            }
            catch { }
            
            return defaultValue;
        }

        private string GetStringValue(string name, string defaultValue)
        {
            try
            {
                XmlNode node = _configDoc.SelectSingleNode($"//{name}");
                return node?.InnerText ?? defaultValue;
            }
            catch
            {
                return defaultValue;
            }
        }

        private int GetIntValue(string name, int defaultValue)
        {
            try
            {
                string value = GetStringValue(name, defaultValue.ToString());
                return int.Parse(value);
            }
            catch
            {
                return defaultValue;
            }
        }

        private bool GetBoolValue(string name, bool defaultValue)
        {
            try
            {
                string value = GetStringValue(name, defaultValue.ToString());
                return bool.Parse(value);
            }
            catch
            {
                return defaultValue;
            }
        }

        #endregion
    }
}
