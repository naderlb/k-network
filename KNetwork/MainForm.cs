using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using KNetwork.Configuration;
using KNetwork.Services;

namespace KNetwork
{
    /// <summary>
    /// Main form for the K-Network application
    /// Provides a modern Microsoft-style interface for network diagnostics
    /// By: Nader Barakat
    /// Website: https://www.naderb.org
    /// </summary>
    public partial class MainForm : Form
    {
        private AppConfig _config;
        private NetworkDiagnostics _networkDiagnostics;
        private Logger _logger;
        private EmailService _emailService;
        private TcpPingService _tcpPingService;
        private StunService _stunService;
        private MtuService _mtuService;
        private bool _isRunningDiagnostics = false;
        private System.Threading.CancellationTokenSource _cancellationTokenSource = null;

        public MainForm()
        {
            InitializeComponent();
            InitializeApplication();
            SetApplicationIcon();
        }

        /// <summary>
        /// Sets the application icon to an RJ45 network icon
        /// </summary>
        private void SetApplicationIcon()
        {
            try
            {
                // Create a simple RJ45 icon programmatically
                var icon = CreateRj45Icon();
                if (icon != null)
                {
                    this.Icon = icon;
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError($"Failed to set application icon: {ex.Message}");
            }
        }

        /// <summary>
        /// Creates a professional network monitoring icon
        /// </summary>
        private System.Drawing.Icon CreateRj45Icon()
        {
            try
            {
                // Create a 32x32 bitmap for the icon
                using (var bitmap = new System.Drawing.Bitmap(32, 32))
                using (var graphics = System.Drawing.Graphics.FromImage(bitmap))
                {
                    // Enable anti-aliasing for smooth graphics
                    graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                    
                    // Set background to transparent
                    graphics.Clear(System.Drawing.Color.Transparent);
                    
                    // Create gradient colors for professional look
                    var primaryColor = System.Drawing.Color.FromArgb(0, 120, 215); // Microsoft blue
                    var secondaryColor = System.Drawing.Color.FromArgb(0, 90, 180);
                    var accentColor = System.Drawing.Color.FromArgb(255, 140, 0); // Orange accent
                    
                    // Create gradient brush for main icon
                    var gradientBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
                        new System.Drawing.Rectangle(0, 0, 32, 32),
                        primaryColor,
                        secondaryColor,
                        System.Drawing.Drawing2D.LinearGradientMode.Vertical);
                    
                    // Draw main network monitoring symbol (shield with network waves)
                    var shieldPath = new System.Drawing.Drawing2D.GraphicsPath();
                    shieldPath.AddEllipse(4, 4, 24, 24);
                    graphics.FillPath(gradientBrush, shieldPath);
                    graphics.DrawPath(new System.Drawing.Pen(primaryColor, 1), shieldPath);
                    
                    // Draw network monitoring waves (concentric circles)
                    var wavePen = new System.Drawing.Pen(System.Drawing.Color.White, 2);
                    graphics.DrawEllipse(wavePen, 8, 8, 16, 16);
                    graphics.DrawEllipse(wavePen, 10, 10, 12, 12);
                    graphics.DrawEllipse(wavePen, 12, 12, 8, 8);
                    
                    // Draw center dot (network node)
                    graphics.FillEllipse(new System.Drawing.SolidBrush(System.Drawing.Color.White), 14, 14, 4, 4);
                    
                    // Draw network connection lines
                    var linePen = new System.Drawing.Pen(System.Drawing.Color.White, 1.5f);
                    graphics.DrawLine(linePen, 16, 4, 16, 8);   // Top connection
                    graphics.DrawLine(linePen, 16, 24, 16, 28); // Bottom connection
                    graphics.DrawLine(linePen, 4, 16, 8, 16);   // Left connection
                    graphics.DrawLine(linePen, 24, 16, 28, 16); // Right connection
                    
                    // Draw small network nodes at connection points
                    graphics.FillEllipse(new System.Drawing.SolidBrush(accentColor), 14, 2, 4, 4);   // Top
                    graphics.FillEllipse(new System.Drawing.SolidBrush(accentColor), 14, 26, 4, 4);  // Bottom
                    graphics.FillEllipse(new System.Drawing.SolidBrush(accentColor), 2, 14, 4, 4);   // Left
                    graphics.FillEllipse(new System.Drawing.SolidBrush(accentColor), 26, 14, 4, 4);  // Right
                    
                    // Draw "K" letter in the center for K-Network
                    var font = new System.Drawing.Font("Arial", 8, System.Drawing.FontStyle.Bold);
                    var textBrush = new System.Drawing.SolidBrush(System.Drawing.Color.White);
                    var textRect = new System.Drawing.RectangleF(12, 12, 8, 8);
                    graphics.DrawString("K", font, textBrush, textRect);
                    
                    // Clean up resources
                    gradientBrush.Dispose();
                    wavePen.Dispose();
                    linePen.Dispose();
                    textBrush.Dispose();
                    font.Dispose();
                    shieldPath.Dispose();
                    
                    // Convert bitmap to icon
                    var hIcon = bitmap.GetHicon();
                    return System.Drawing.Icon.FromHandle(hIcon);
                }
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Initializes the application components and services
        /// </summary>
        private void InitializeApplication()
        {
            try
            {
                // Initialize configuration
                _config = new AppConfig();
                
                // Initialize logger
                _logger = Logger.Instance;
                _logger.SetLogTextBox(txtLogOutput);
                _logger.Configure(_config.LogDirectory, _config.LogFileName, _config.EnableDetailedLogging);
                
                // Initialize network diagnostics
                _networkDiagnostics = new NetworkDiagnostics(_config);
                
                // Initialize additional services
                _emailService = new EmailService();
                _tcpPingService = new TcpPingService(_config);
                _stunService = new StunService();
                _mtuService = new MtuService(_config);
                
                // Set up UI
                SetupUI();
                
                // Log application startup
                _logger.LogInfo("K-Network application started");
                _logger.LogInfo($"Configuration loaded from: {_config.GetType().Name}");
                _logger.LogInfo("Ready to perform network diagnostics");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to initialize application: {ex.Message}", "Initialization Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Sets up the user interface with modern styling
        /// </summary>
        private void SetupUI()
        {
            // Set form properties
            this.Text = "K-Network - Network Monitoring Tool";
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 240);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            // Configure log output text box
            txtLogOutput.BackColor = Color.Black;
            txtLogOutput.ForeColor = Color.LimeGreen;
            txtLogOutput.Font = new Font("Consolas", 9F, FontStyle.Regular);
            txtLogOutput.ReadOnly = true;
            txtLogOutput.ScrollBars = ScrollBars.Vertical;
            txtLogOutput.WordWrap = true;

            // Configure buttons with modern styling
            ConfigureButton(btnStart, "Start All Tests", Color.FromArgb(0, 120, 215));
            ConfigureButton(btnPing, "Ping", Color.FromArgb(107, 107, 107));
            ConfigureButton(btnTraceRoute, "Trace Route", Color.FromArgb(107, 107, 107));
            ConfigureButton(btnDnsCheck, "DNS Check", Color.FromArgb(107, 107, 107));
            ConfigureButton(btnProxyCheck, "Proxy Check", Color.FromArgb(107, 107, 107));
            ConfigureButton(btnConnectivity, "Connectivity", Color.FromArgb(107, 107, 107));
            ConfigureButton(btnTcpPing, "TCP Ping", Color.FromArgb(107, 107, 107));
            ConfigureButton(btnStunTest, "STUN Test", Color.FromArgb(107, 107, 107));
            ConfigureButton(btnMtuTest, "MTU Test", Color.FromArgb(107, 107, 107));
            ConfigureButton(btnSendEmail, "Open Logs", Color.FromArgb(0, 150, 0));
            ConfigureButton(btnStop, "Stop", Color.FromArgb(200, 80, 80));
            ConfigureButton(btnClearLog, "Clear Log", Color.FromArgb(200, 80, 80));

            // Set initial button states
            UpdateButtonStates();
        }

        /// <summary>
        /// Configures a button with modern Microsoft-style appearance
        /// </summary>
        private void ConfigureButton(Button button, string text, Color backColor)
        {
            button.Text = text;
            button.BackColor = backColor;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;

            // Add hover effects
            button.MouseEnter += (s, e) => button.BackColor = Color.FromArgb(
                Math.Min(255, backColor.R + 20),
                Math.Min(255, backColor.G + 20),
                Math.Min(255, backColor.B + 20)
            );
            button.MouseLeave += (s, e) => button.BackColor = backColor;
        }

        /// <summary>
        /// Updates button states based on current operation status
        /// </summary>
        private void UpdateButtonStates()
        {
            bool enabled = !_isRunningDiagnostics;
            
            btnStart.Enabled = enabled;
            btnPing.Enabled = enabled;
            btnTraceRoute.Enabled = enabled;
            btnDnsCheck.Enabled = enabled;
            btnProxyCheck.Enabled = enabled;
            btnConnectivity.Enabled = enabled;
            btnTcpPing.Enabled = enabled;
            btnStunTest.Enabled = enabled;
            btnMtuTest.Enabled = enabled;
            btnSendEmail.Enabled = enabled;
            btnStop.Enabled = _isRunningDiagnostics;
            btnClearLog.Enabled = true; // Always enabled

            btnStart.Text = _isRunningDiagnostics ? "Running..." : "Start All Tests";
        }

        #region Event Handlers

        /// <summary>
        /// Handles the Start All Tests button click
        /// </summary>
        private async void btnStart_Click(object sender, EventArgs e)
        {
            if (_isRunningDiagnostics) return;

            _isRunningDiagnostics = true;
            _cancellationTokenSource = new System.Threading.CancellationTokenSource();
            _logger.LogInfo("Setting _isRunningDiagnostics = true, updating button states...");
            UpdateButtonStates();
            _logger.LogInfo($"Stop button enabled: {btnStop.Enabled}, visible: {btnStop.Visible}");
            
            try
            {
                _logger.LogInfo("Starting comprehensive network diagnostics...");
                var result = await _networkDiagnostics.RunAllDiagnosticsAsync(_cancellationTokenSource.Token);
                
                _logger.LogInfo("=== DIAGNOSTIC SUMMARY ===");
                _logger.LogInfo(result.GetSummary());
                
                if (result.Success)
                {
                    _logger.LogSuccess("All diagnostics completed successfully");
                }
                else
                {
                    _logger.LogError($"Diagnostics completed with errors: {result.ErrorMessage}");
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Diagnostics cancelled by user");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Diagnostics failed: {ex.Message}");
            }
            finally
            {
                _isRunningDiagnostics = false;
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = null;
                UpdateButtonStates();
            }
        }

        /// <summary>
        /// Handles the Ping button click
        /// </summary>
        private async void btnPing_Click(object sender, EventArgs e)
        {
            if (_isRunningDiagnostics) return;

            _isRunningDiagnostics = true;
            _cancellationTokenSource = new System.Threading.CancellationTokenSource();
            UpdateButtonStates();
            
            try
            {
                _logger.LogInfo("===========================================");
                _logger.LogInfo("           PING SERVICE STARTING");
                _logger.LogInfo("===========================================");
                var results = await _networkDiagnostics.RunPingDiagnosticsAsync(_cancellationTokenSource.Token);
                
                foreach (var result in results)
                {
                    if (result.Success)
                    {
                        _logger.LogSuccess($"Ping to {result.Hostname}: {result.RoundTripTime}ms");
                    }
                    else
                    {
                        _logger.LogError($"Ping to {result.Hostname} failed: {result.Status}");
                    }
                }
                _logger.LogInfo("===========================================");
                _logger.LogInfo("           PING SERVICE COMPLETED");
                _logger.LogInfo("===========================================");
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Ping diagnostics cancelled by user");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ping diagnostics failed: {ex.Message}");
            }
            finally
            {
                _isRunningDiagnostics = false;
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = null;
                UpdateButtonStates();
            }
        }

        /// <summary>
        /// Handles the Trace Route button click
        /// </summary>
        private async void btnTraceRoute_Click(object sender, EventArgs e)
        {
            if (_isRunningDiagnostics) return;

            _isRunningDiagnostics = true;
            _cancellationTokenSource = new System.Threading.CancellationTokenSource();
            UpdateButtonStates();
            
            try
            {
                _logger.LogInfo("===========================================");
                _logger.LogInfo("        TRACE ROUTE SERVICE STARTING");
                _logger.LogInfo("===========================================");
                var results = await _networkDiagnostics.RunTraceRouteDiagnosticsAsync(_cancellationTokenSource.Token);
                
                foreach (var result in results)
                {
                    _logger.LogInfo($"Traceroute to {result.Hostname}:");
                    foreach (var hop in result.Hops)
                    {
                        _logger.LogInfo($"  {hop}");
                    }
                    _logger.LogInfo($"Result: {(result.Success ? "Success" : "Failed")}");
                }
                _logger.LogInfo("===========================================");
                _logger.LogInfo("        TRACE ROUTE SERVICE COMPLETED");
                _logger.LogInfo("===========================================");
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Traceroute diagnostics cancelled by user");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Traceroute diagnostics failed: {ex.Message}");
            }
            finally
            {
                _isRunningDiagnostics = false;
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = null;
                UpdateButtonStates();
            }
        }

        /// <summary>
        /// Handles the DNS Check button click
        /// </summary>
        private async void btnDnsCheck_Click(object sender, EventArgs e)
        {
            if (_isRunningDiagnostics) return;

            _isRunningDiagnostics = true;
            _cancellationTokenSource = new System.Threading.CancellationTokenSource();
            UpdateButtonStates();
            
            try
            {
                _logger.LogInfo("Starting DNS diagnostics...");
                var result = await _networkDiagnostics.RunDnsDiagnosticsAsync(_cancellationTokenSource.Token);
                
                _logger.LogInfo("=== DNS DIAGNOSTIC RESULTS ===");
                _logger.LogInfo($"System DNS Servers: {result.SystemDnsServers.Count}");
                foreach (var dns in result.SystemDnsServers)
                {
                    _logger.LogInfo($"  {dns.Address} ({dns.InterfaceName})");
                }
                
                _logger.LogInfo($"Domain Membership: {(result.DomainMembership.IsDomainMember ? "Yes" : "No")}");
                if (result.DomainMembership.IsDomainMember)
                {
                    _logger.LogInfo($"  Domain: {result.DomainMembership.DomainName}");
                }
                
                _logger.LogInfo($"DNS Resolution Tests: {result.DnsResolutionTests.Count}");
                foreach (var test in result.DnsResolutionTests)
                {
                    _logger.LogInfo($"  {test.DnsServer}: {(test.ForwardResolutionSuccess ? "Success" : "Failed")}");
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("DNS diagnostics cancelled by user");
            }
            catch (Exception ex)
            {
                _logger.LogError($"DNS diagnostics failed: {ex.Message}");
            }
            finally
            {
                _isRunningDiagnostics = false;
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = null;
                UpdateButtonStates();
            }
        }

        /// <summary>
        /// Handles the Proxy Check button click
        /// </summary>
        private async void btnProxyCheck_Click(object sender, EventArgs e)
        {
            if (_isRunningDiagnostics) return;

            _isRunningDiagnostics = true;
            _cancellationTokenSource = new System.Threading.CancellationTokenSource();
            UpdateButtonStates();
            
            try
            {
                _logger.LogInfo("Starting proxy diagnostics...");
                var result = await _networkDiagnostics.RunProxyDiagnosticsAsync(_cancellationTokenSource.Token);
                
                _logger.LogInfo("=== PROXY DIAGNOSTIC RESULTS ===");
                _logger.LogInfo($"System Proxy: {(result.SystemProxySettings.IsProxyEnabled ? "Enabled" : "Disabled")}");
                if (result.SystemProxySettings.IsProxyEnabled)
                {
                    _logger.LogInfo($"  Address: {result.SystemProxySettings.ProxyAddress}");
                }
                
                _logger.LogInfo($"Internet Options Proxy: {(result.InternetOptionsProxy.IsEnabled ? "Enabled" : "Disabled")}");
                if (result.InternetOptionsProxy.IsEnabled)
                {
                    _logger.LogInfo($"  Server: {result.InternetOptionsProxy.ProxyServer}");
                }
                
                _logger.LogInfo($"PAC File: {(result.RegistryProxySettings.IsPacEnabled ? "Enabled" : "Disabled")}");
                if (result.RegistryProxySettings.IsPacEnabled)
                {
                    _logger.LogInfo($"  URL: {result.RegistryProxySettings.PacFileUrl}");
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Proxy diagnostics cancelled by user");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Proxy diagnostics failed: {ex.Message}");
            }
            finally
            {
                _isRunningDiagnostics = false;
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = null;
                UpdateButtonStates();
            }
        }

        /// <summary>
        /// Handles the Connectivity button click
        /// </summary>
        private async void btnConnectivity_Click(object sender, EventArgs e)
        {
            if (_isRunningDiagnostics) return;

            _isRunningDiagnostics = true;
            _cancellationTokenSource = new System.Threading.CancellationTokenSource();
            UpdateButtonStates();
            
            try
            {
                _logger.LogInfo("Starting connectivity diagnostics...");
                var result = await _networkDiagnostics.RunConnectivityDiagnosticsAsync(_cancellationTokenSource.Token);
                
                _logger.LogInfo("=== CONNECTIVITY DIAGNOSTIC RESULTS ===");
                _logger.LogInfo($"Network Interfaces: {result.IpConfiguration.Count}");
                foreach (var iface in result.IpConfiguration)
                {
                    _logger.LogInfo($"  {iface.Name}: {iface.Type}");
                    foreach (var ip in iface.Ipv4Addresses)
                    {
                        _logger.LogInfo($"    IPv4: {ip.Address}/{ip.PrefixLength}");
                    }
                }
                
                _logger.LogInfo($"Default Gateways: {result.DefaultGateways.Count}");
                foreach (var gateway in result.DefaultGateways)
                {
                    _logger.LogInfo($"  {gateway.Address} ({(gateway.IsReachable ? "Reachable" : "Unreachable")})");
                }
                
                _logger.LogInfo($"DHCP: {(result.DhcpConfiguration.IsDhcpEnabled ? "Enabled" : "Disabled")}");
                if (result.DhcpConfiguration.IsDhcpEnabled)
                {
                    _logger.LogInfo($"  Servers: {string.Join(", ", result.DhcpConfiguration.DhcpServers)}");
                }
                
                // Display hosts file content
                _logger.LogInfo("=== HOSTS FILE CONTENT ===");
                _logger.LogInfo(result.HostsFileContent);
                
                // Display ipconfig /all output
                _logger.LogInfo("=== IPCONFIG /ALL OUTPUT ===");
                _logger.LogInfo(result.IpConfigAllOutput);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Connectivity diagnostics cancelled by user");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Connectivity diagnostics failed: {ex.Message}");
            }
            finally
            {
                _isRunningDiagnostics = false;
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = null;
                UpdateButtonStates();
            }
        }

        /// <summary>
        /// Handles the TCP Ping button click
        /// </summary>
        private async void btnTcpPing_Click(object sender, EventArgs e)
        {
            if (_isRunningDiagnostics) return;

            _isRunningDiagnostics = true;
            _cancellationTokenSource = new System.Threading.CancellationTokenSource();
            UpdateButtonStates();
            
            try
            {
                _logger.LogInfo("Starting TCP ping diagnostics...");
                var results = await _tcpPingService.TcpPingConfiguredTargetsAsync();
                
                _logger.LogInfo("=== TCP PING RESULTS ===");
                foreach (var result in results)
                {
                    if (result.Success)
                    {
                        _logger.LogSuccess($"TCP {result.Hostname}:{result.Port} - Connected ({result.ResponseTime}ms)");
                    }
                    else
                    {
                        _logger.LogError($"TCP {result.Hostname}:{result.Port} - {result.Status}: {result.ErrorMessage}");
                    }
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("TCP ping diagnostics cancelled by user");
            }
            catch (Exception ex)
            {
                _logger.LogError($"TCP ping diagnostics failed: {ex.Message}");
            }
            finally
            {
                _isRunningDiagnostics = false;
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = null;
                UpdateButtonStates();
            }
        }

        /// <summary>
        /// Handles the STUN Test button click
        /// </summary>
        private async void btnStunTest_Click(object sender, EventArgs e)
        {
            if (_isRunningDiagnostics) return;

            _isRunningDiagnostics = true;
            _cancellationTokenSource = new System.Threading.CancellationTokenSource();
            UpdateButtonStates();
            
            try
            {
                _logger.LogInfo("Starting STUN analysis...");
                var result = await _stunService.PerformStunAnalysisAsync();
                
                _logger.LogInfo("=== STUN ANALYSIS RESULTS ===");
                _logger.LogInfo($"Public IP Address: {result.PublicIpAddress}");
                _logger.LogInfo($"Public IP (Web Service): {result.PublicIpWebService}");
                _logger.LogInfo($"NAT Type: {result.NatType}");
                _logger.LogInfo($"Local Addresses: {string.Join(", ", result.LocalAddresses.Select(ip => ip.ToString()))}");
                
                _logger.LogInfo("STUN Server Tests:");
                foreach (var test in result.StunTests)
                {
                    if (test.Success)
                    {
                        _logger.LogSuccess($"  {test.Server} - {test.ResponseTime:F0}ms - Mapped: {test.MappedAddress}");
                    }
                    else
                    {
                        _logger.LogError($"  {test.Server} - Failed: {test.ErrorMessage}");
                    }
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("STUN analysis cancelled by user");
            }
            catch (Exception ex)
            {
                _logger.LogError($"STUN analysis failed: {ex.Message}");
            }
            finally
            {
                _isRunningDiagnostics = false;
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = null;
                UpdateButtonStates();
            }
        }

        /// <summary>
        /// Handles the MTU Test button click
        /// </summary>
        private async void btnMtuTest_Click(object sender, EventArgs e)
        {
            if (_isRunningDiagnostics) return;

            _isRunningDiagnostics = true;
            _cancellationTokenSource = new System.Threading.CancellationTokenSource();
            UpdateButtonStates();
            
            try
            {
                _logger.LogInfo("Starting MTU analysis...");
                var result = await _mtuService.PerformMtuAnalysisAsync();
                
                _logger.LogInfo("=== MTU ANALYSIS RESULTS ===");
                _logger.LogInfo($"Optimal MTU: {result.OptimalMtu}");
                
                foreach (var test in result.MtuTests)
                {
                    if (test.Success)
                    {
                        _logger.LogSuccess($"Interface {test.InterfaceName}: Max working MTU = {test.MaxWorkingMtu}, First failing = {test.FirstFailingMtu}");
                        _logger.LogInfo($"  Test targets: {string.Join(", ", test.TestTargets)}");
                    }
                    else
                    {
                        _logger.LogError($"Interface {test.InterfaceName}: Failed - {test.ErrorMessage}");
                    }
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("MTU analysis cancelled by user");
            }
            catch (Exception ex)
            {
                _logger.LogError($"MTU analysis failed: {ex.Message}");
            }
            finally
            {
                _isRunningDiagnostics = false;
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = null;
                UpdateButtonStates();
            }
        }

        /// <summary>
        /// Handles the Stop button click
        /// </summary>
        private void btnStop_Click(object sender, EventArgs e)
        {
            _logger.LogInfo("Stop button clicked!");
            if (_cancellationTokenSource != null)
            {
                _cancellationTokenSource.Cancel();
                _logger.LogInfo("Stop requested by user - cancellation token triggered");
            }
            else
            {
                _logger.LogWarning("Stop button clicked but no cancellation token available");
            }
        }

        /// <summary>
        /// Handles the Send Email button click
        /// </summary>
        private void btnSendEmail_Click(object sender, EventArgs e)
        {
            try
            {
                _logger.LogInfo("Opening log files for email sharing...");
                
                // Get the log directory from config
                var logDirectory = _config?.LogDirectory ?? Path.Combine(Application.StartupPath, "Logs");
                
                if (Directory.Exists(logDirectory))
                {
                    // Open the log directory in Windows Explorer
                    System.Diagnostics.Process.Start("explorer.exe", logDirectory);
                    _logger.LogSuccess($"Log directory opened: {logDirectory}");
                    _logger.LogInfo("You can now copy the log files and paste them into your email client");
                    
                    // Show a helpful message to the user
                    MessageBox.Show($"Log directory opened in Windows Explorer!\n\nLocation: {logDirectory}\n\n" +
                        "You can now:\n" +
                        "1. Select the log files you want to share\n" +
                        "2. Copy them (Ctrl+C)\n" +
                        "3. Open your email client\n" +
                        "4. Paste the files as attachments\n\n" +
                        "This method is more reliable than direct email sending.",
                        "Log Files Ready for Email", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _logger.LogWarning("Log directory not found. Creating it now...");
                    Directory.CreateDirectory(logDirectory);
                    System.Diagnostics.Process.Start("explorer.exe", logDirectory);
                    _logger.LogSuccess($"Log directory created and opened: {logDirectory}");
                    
                    MessageBox.Show($"Log directory created and opened!\n\nLocation: {logDirectory}\n\n" +
                        "Log files will appear here as you run diagnostics.",
                        "Log Directory Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to open log directory: {ex.Message}");
                MessageBox.Show($"Failed to open log directory:\n\n{ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Handles the Clear Log button click
        /// </summary>
        private void btnClearLog_Click(object sender, EventArgs e)
        {
            _logger.ClearLog();
            _logger.LogInfo("Log display and log file cleared by user");
        }

        #endregion

        #region Menu Event Handlers

        /// <summary>
        /// Handles the File > Open Configuration menu click
        /// </summary>
        private void openConfigurationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "XML Configuration Files|*.xml|All Files|*.*";
                dialog.Title = "Open Configuration File";
                
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _config = new AppConfig(dialog.FileName);
                        _logger.LogInfo($"Configuration loaded from: {dialog.FileName}");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Failed to load configuration: {ex.Message}", "Configuration Error", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        /// <summary>
        /// Handles the File > Save Configuration menu click
        /// </summary>
        private void saveConfigurationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "XML Configuration Files|*.xml|All Files|*.*";
                dialog.Title = "Save Configuration File";
                dialog.FileName = "config.xml";
                
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _config.SaveConfiguration();
                        _logger.LogInfo($"Configuration saved to: {dialog.FileName}");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Failed to save configuration: {ex.Message}", "Configuration Error", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        /// <summary>
        /// Handles the File > Set Log Location menu click
        /// </summary>
        private void setLogLocationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Select Log Directory";
                dialog.SelectedPath = _config.LogDirectory;
                
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    _config.LogDirectory = dialog.SelectedPath;
                    _logger.Configure(_config.LogDirectory, _config.LogFileName, _config.EnableDetailedLogging);
                    _logger.LogInfo($"Log directory changed to: {dialog.SelectedPath}");
                }
            }
        }

        /// <summary>
        /// Handles the Edit > Configuration Editor menu click
        /// </summary>
        private void configurationEditorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                using (var editor = new ConfigEditor(_config))
                {
                    if (editor.ShowDialog() == DialogResult.OK)
                    {
                        _config.SaveConfiguration();
                        _logger.LogInfo("Configuration updated successfully");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open configuration editor: {ex.Message}", "Configuration Editor Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Handles the Help > About menu click
        /// </summary>
        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "K-Network - Network Monitoring Tool\n\n" +
                "By: Nader Barakat\n" +
                "Website: https://www.naderb.org\n\n" +
                "A comprehensive network diagnostics tool for Windows.\n" +
                "Open source and free to use.\n\n" +
                "Built with .NET Framework 4.8",
                "About K-Network",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        /// <summary>
        /// Handles the File > Exit menu click
        /// </summary>
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Handles the View > Clear Log menu click
        /// </summary>
        private void clearLogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnClearLog_Click(sender, e);
        }

        /// <summary>
        /// Handles the Tools > Ping menu click
        /// </summary>
        private void pingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnPing_Click(sender, e);
        }

        /// <summary>
        /// Handles the Tools > Trace Route menu click
        /// </summary>
        private void traceRouteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnTraceRoute_Click(sender, e);
        }

        /// <summary>
        /// Handles the Tools > DNS Check menu click
        /// </summary>
        private void dnsCheckToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnDnsCheck_Click(sender, e);
        }

        /// <summary>
        /// Handles the Tools > Proxy Check menu click
        /// </summary>
        private void proxyCheckToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnProxyCheck_Click(sender, e);
        }

        /// <summary>
        /// Handles the Tools > Connectivity menu click
        /// </summary>
        private void connectivityToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnConnectivity_Click(sender, e);
        }

        #endregion
    }
}
