using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using KNetwork.Configuration;

namespace KNetwork.Configuration
{
    /// <summary>
    /// Configuration editor window for the K-Network application
    /// Provides a user-friendly interface for editing configuration settings
    /// </summary>
    public partial class ConfigEditor : Form
    {
        private AppConfig _config;
        private bool _hasChanges = false;

        public ConfigEditor(AppConfig config)
        {
            _config = config;
            InitializeComponent();
            LoadConfiguration();
        }

        /// <summary>
        /// Loads configuration values into the form controls
        /// </summary>
        private void LoadConfiguration()
        {
            try
            {
                // Load ping hosts
                txtPingHosts.Text = string.Join(Environment.NewLine, _config.PingHosts);
                
                // Load traceroute hosts
                txtTraceRouteHosts.Text = string.Join(Environment.NewLine, _config.TraceRouteHosts);
                
                // Load DNS servers
                txtDnsServers.Text = string.Join(Environment.NewLine, _config.DnsServers);
                
                // Load numeric values
                numPingTimeout.Value = _config.PingTimeout;
                numTraceRouteMaxHops.Value = _config.TraceRouteMaxHops;
                numDnsTimeout.Value = _config.DnsTimeout;
                
                // Load logging settings
                txtLogDirectory.Text = _config.LogDirectory;
                txtLogFileName.Text = _config.LogFileName;
                chkEnableDetailedLogging.Checked = _config.EnableDetailedLogging;

                _hasChanges = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load configuration: {ex.Message}", "Configuration Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Saves configuration values from the form controls
        /// </summary>
        private void SaveConfiguration()
        {
            try
            {
                // Save ping hosts
                _config.PingHosts = txtPingHosts.Text.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
                
                // Save traceroute hosts
                _config.TraceRouteHosts = txtTraceRouteHosts.Text.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
                
                // Save DNS servers
                _config.DnsServers = txtDnsServers.Text.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
                
                // Save numeric values
                _config.PingTimeout = (int)numPingTimeout.Value;
                _config.TraceRouteMaxHops = (int)numTraceRouteMaxHops.Value;
                _config.DnsTimeout = (int)numDnsTimeout.Value;
                
                // Save logging settings
                _config.LogDirectory = txtLogDirectory.Text;
                _config.LogFileName = txtLogFileName.Text;
                _config.EnableDetailedLogging = chkEnableDetailedLogging.Checked;

                _hasChanges = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save configuration: {ex.Message}", "Configuration Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        /// <summary>
        /// Validates the configuration values
        /// </summary>
        private bool ValidateConfiguration()
        {
            try
            {
                // Validate ping hosts
                var pingHosts = txtPingHosts.Text.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
                if (pingHosts.Length == 0)
                {
                    MessageBox.Show("At least one ping host must be specified.", "Validation Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Validate traceroute hosts
                var traceHosts = txtTraceRouteHosts.Text.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
                if (traceHosts.Length == 0)
                {
                    MessageBox.Show("At least one traceroute host must be specified.", "Validation Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Validate DNS servers
                var dnsServers = txtDnsServers.Text.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
                if (dnsServers.Length == 0)
                {
                    MessageBox.Show("At least one DNS server must be specified.", "Validation Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Validate numeric values
                if (numPingTimeout.Value < 1000 || numPingTimeout.Value > 30000)
                {
                    MessageBox.Show("Ping timeout must be between 1000 and 30000 milliseconds.", "Validation Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (numTraceRouteMaxHops.Value < 1 || numTraceRouteMaxHops.Value > 50)
                {
                    MessageBox.Show("Trace route max hops must be between 1 and 50.", "Validation Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (numDnsTimeout.Value < 1000 || numDnsTimeout.Value > 30000)
                {
                    MessageBox.Show("DNS timeout must be between 1000 and 30000 milliseconds.", "Validation Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Validate log directory
                if (string.IsNullOrWhiteSpace(txtLogDirectory.Text))
                {
                    MessageBox.Show("Log directory cannot be empty.", "Validation Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Validate log file name
                if (string.IsNullOrWhiteSpace(txtLogFileName.Text))
                {
                    MessageBox.Show("Log file name cannot be empty.", "Validation Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Validation failed: {ex.Message}", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        #region Event Handlers

        /// <summary>
        /// Handles the OK button click
        /// </summary>
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (ValidateConfiguration())
            {
                try
                {
                    SaveConfiguration();
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch
                {
                    // Error already shown in SaveConfiguration
                }
            }
        }

        /// <summary>
        /// Handles the Cancel button click
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (_hasChanges)
            {
                var result = MessageBox.Show("You have unsaved changes. Are you sure you want to cancel?", 
                    "Unsaved Changes", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
                if (result == DialogResult.No)
                    return;
            }

            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        /// <summary>
        /// Handles the Apply button click
        /// </summary>
        private void btnApply_Click(object sender, EventArgs e)
        {
            if (ValidateConfiguration())
            {
                try
                {
                    SaveConfiguration();
                    _config.SaveConfiguration();
                    MessageBox.Show("Configuration applied successfully.", "Configuration Applied", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch
                {
                    // Error already shown in SaveConfiguration
                }
            }
        }

        /// <summary>
        /// Handles the Reset button click
        /// </summary>
        private void btnReset_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to reset all settings to their default values?", 
                "Reset Configuration", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                LoadConfiguration();
                _hasChanges = false;
            }
        }

        /// <summary>
        /// Handles the Browse Log Directory button click
        /// </summary>
        private void btnBrowseLogDirectory_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Select Log Directory";
                dialog.SelectedPath = txtLogDirectory.Text;
                
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtLogDirectory.Text = dialog.SelectedPath;
                    _hasChanges = true;
                }
            }
        }

        /// <summary>
        /// Handles text changed events to mark configuration as modified
        /// </summary>
        private void OnTextChanged(object sender, EventArgs e)
        {
            _hasChanges = true;
        }

        /// <summary>
        /// Handles value changed events to mark configuration as modified
        /// </summary>
        private void OnValueChanged(object sender, EventArgs e)
        {
            _hasChanges = true;
        }

        /// <summary>
        /// Handles checked changed events to mark configuration as modified
        /// </summary>
        private void OnCheckedChanged(object sender, EventArgs e)
        {
            _hasChanges = true;
        }

        #endregion
    }
}


