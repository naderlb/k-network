using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KNetwork.Services
{
    /// <summary>
    /// Service for sending diagnostic logs via email
    /// Supports Outlook, SMTP, and clipboard copy options
    /// </summary>
    public class EmailService
    {
        private readonly Logger _logger;

        public EmailService()
        {
            _logger = Logger.Instance;
        }

        /// <summary>
        /// Sends diagnostic logs via email with multiple options
        /// </summary>
        public async Task<EmailResult> SendDiagnosticLogsAsync(string recipientEmail, string subject = null)
        {
            _logger.LogInfo("Starting email diagnostic logs process");

            try
            {
                // Generate email content
                var emailContent = await GenerateEmailContentAsync();
                
                if (string.IsNullOrEmpty(subject))
                {
                    subject = $"K-Network Diagnostic Report - {Environment.MachineName} - {DateTime.Now:yyyy-MM-dd HH:mm}";
                }

                // Try different email methods in order of preference
                var result = await TrySendViaOutlookAsync(recipientEmail, subject, emailContent);
                if (result.Success) return result;

                result = await TrySendViaSMTPAsync(recipientEmail, subject, emailContent);
                if (result.Success) return result;

                result = await CopyToClipboardAsync(recipientEmail, subject, emailContent);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Email sending failed: {ex.Message}");
                return new EmailResult
                {
                    Success = false,
                    Method = "Error",
                    Message = $"Failed to send email: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Tries to send email via Outlook
        /// </summary>
        private async Task<EmailResult> TrySendViaOutlookAsync(string recipientEmail, string subject, string content)
        {
            try
            {
                _logger.LogInfo("Attempting to send via Outlook");

                // Check if Outlook is installed
                if (!IsOutlookInstalled())
                {
                    return new EmailResult
                    {
                        Success = false,
                        Method = "Outlook",
                        Message = "Outlook is not installed"
                    };
                }

                // Create mailto URL
                var mailtoUrl = $"mailto:{recipientEmail}?subject={Uri.EscapeDataString(subject)}&body={Uri.EscapeDataString(content)}";
                
                // Launch Outlook
                Process.Start(mailtoUrl);

                _logger.LogSuccess("Outlook launched successfully");
                return new EmailResult
                {
                    Success = true,
                    Method = "Outlook",
                    Message = "Outlook launched with pre-filled email. Please review and send."
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Outlook sending failed: {ex.Message}");
                return new EmailResult
                {
                    Success = false,
                    Method = "Outlook",
                    Message = $"Outlook failed: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Tries to send email via SMTP
        /// </summary>
        private async Task<EmailResult> TrySendViaSMTPAsync(string recipientEmail, string subject, string content)
        {
            try
            {
                _logger.LogInfo("Attempting to send via SMTP");

                // Get SMTP settings from user
                var smtpSettings = await GetSMTPSettingsAsync();
                if (smtpSettings == null)
                {
                    return new EmailResult
                    {
                        Success = false,
                        Method = "SMTP",
                        Message = "SMTP settings not provided"
                    };
                }

                using (var client = new SmtpClient(smtpSettings.Server, smtpSettings.Port))
                {
                    client.EnableSsl = smtpSettings.UseSSL;
                    client.Credentials = new NetworkCredential(smtpSettings.Username, smtpSettings.Password);

                    var message = new MailMessage
                    {
                        From = new MailAddress(smtpSettings.Username),
                        Subject = subject,
                        Body = content,
                        IsBodyHtml = false
                    };

                    message.To.Add(recipientEmail);

                    await client.SendMailAsync(message);
                }

                _logger.LogSuccess("Email sent via SMTP successfully");
                return new EmailResult
                {
                    Success = true,
                    Method = "SMTP",
                    Message = "Email sent successfully via SMTP"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"SMTP sending failed: {ex.Message}");
                return new EmailResult
                {
                    Success = false,
                    Method = "SMTP",
                    Message = $"SMTP failed: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Copies email content to clipboard as fallback
        /// </summary>
        private async Task<EmailResult> CopyToClipboardAsync(string recipientEmail, string subject, string content)
        {
            try
            {
                _logger.LogInfo("Copying email content to clipboard");

                var emailTemplate = $@"To: {recipientEmail}
Subject: {subject}

{content}

---
Generated by K-Network Diagnostic Tool
By: Nader Barakat
Website: https://www.naderb.org";

                Clipboard.SetText(emailTemplate);

                _logger.LogSuccess("Email content copied to clipboard");
                return new EmailResult
                {
                    Success = true,
                    Method = "Clipboard",
                    Message = "Email content copied to clipboard. Please paste into your email client."
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Clipboard copy failed: {ex.Message}");
                return new EmailResult
                {
                    Success = false,
                    Method = "Clipboard",
                    Message = $"Clipboard failed: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Generates comprehensive email content with diagnostic information
        /// </summary>
        private async Task<string> GenerateEmailContentAsync()
        {
            var content = new StringBuilder();
            
            content.AppendLine("K-Network Diagnostic Report");
            content.AppendLine("==========================");
            content.AppendLine();
            content.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            content.AppendLine($"Computer: {Environment.MachineName}");
            content.AppendLine($"User: {Environment.UserName}");
            content.AppendLine($"OS: {Environment.OSVersion.VersionString}");
            content.AppendLine($"Domain: {Environment.UserDomainName}");
            content.AppendLine();
            content.AppendLine("System Information:");
            content.AppendLine("------------------");
            content.AppendLine($"Processor Count: {Environment.ProcessorCount}");
            content.AppendLine($"Working Set: {Environment.WorkingSet / 1024 / 1024} MB");
            content.AppendLine($"System Directory: {Environment.SystemDirectory}");
            content.AppendLine();

            // Add recent log entries
            content.AppendLine("Recent Diagnostic Logs:");
            content.AppendLine("----------------------");
            var logContent = await GetRecentLogContentAsync();
            content.AppendLine(logContent);
            content.AppendLine();

            // Add network configuration
            content.AppendLine("Network Configuration:");
            content.AppendLine("---------------------");
            var networkInfo = await GetNetworkConfigurationAsync();
            content.AppendLine(networkInfo);
            content.AppendLine();

            content.AppendLine("---");
            content.AppendLine("This report was generated by K-Network Diagnostic Tool");
            content.AppendLine("For technical support, please include this information.");
            content.AppendLine();
            content.AppendLine("K-Network - Network Monitoring Tool");
            content.AppendLine("By: Nader Barakat");
            content.AppendLine("Website: https://www.naderb.org");

            return content.ToString();
        }

        /// <summary>
        /// Gets recent log content from the log file
        /// </summary>
        private async Task<string> GetRecentLogContentAsync()
        {
            try
            {
                var logFilePath = Logger.Instance.GetLogFilePath();
                if (File.Exists(logFilePath))
                {
                    var lines = File.ReadAllLines(logFilePath);
                    var recentLines = lines.Skip(Math.Max(0, lines.Length - 50)); // Get last 50 lines
                    return string.Join(Environment.NewLine, recentLines);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to read log file: {ex.Message}");
            }
            
            return "Log file not available or could not be read.";
        }

        /// <summary>
        /// Gets basic network configuration information
        /// </summary>
        private async Task<string> GetNetworkConfigurationAsync()
        {
            try
            {
                var info = new StringBuilder();
                
                var interfaces = System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces()
                    .Where(ni => ni.OperationalStatus == System.Net.NetworkInformation.OperationalStatus.Up)
                    .Where(ni => ni.NetworkInterfaceType != System.Net.NetworkInformation.NetworkInterfaceType.Loopback);

                foreach (var ni in interfaces)
                {
                    info.AppendLine($"Interface: {ni.Name}");
                    info.AppendLine($"  Type: {ni.NetworkInterfaceType}");
                    info.AppendLine($"  Status: {ni.OperationalStatus}");
                    
                    var ipProps = ni.GetIPProperties();
                    foreach (var addr in ipProps.UnicastAddresses)
                    {
                        if (addr.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                        {
                            info.AppendLine($"  IPv4: {addr.Address}/{addr.PrefixLength}");
                        }
                    }
                    
                    foreach (var gateway in ipProps.GatewayAddresses)
                    {
                        info.AppendLine($"  Gateway: {gateway.Address}");
                    }
                    
                    info.AppendLine();
                }

                return info.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to get network configuration: {ex.Message}");
                return "Network configuration could not be retrieved.";
            }
        }

        /// <summary>
        /// Checks if Outlook is installed
        /// </summary>
        private bool IsOutlookInstalled()
        {
            try
            {
                var outlookPath = @"C:\Program Files\Microsoft Office\root\Office16\OUTLOOK.EXE";
                if (File.Exists(outlookPath)) return true;

                outlookPath = @"C:\Program Files (x86)\Microsoft Office\root\Office16\OUTLOOK.EXE";
                if (File.Exists(outlookPath)) return true;

                // Check registry for Outlook installation
                using (var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Office"))
                {
                    if (key != null)
                    {
                        var subKeys = key.GetSubKeyNames();
                        foreach (var subKey in subKeys)
                        {
                            if (subKey.StartsWith("1") && subKey.Contains("."))
                            {
                                using (var officeKey = key.OpenSubKey(subKey + @"\Outlook\InstallRoot"))
                                {
                                    if (officeKey != null)
                                    {
                                        var outlookExe = Path.Combine(officeKey.GetValue("Path", "").ToString(), "OUTLOOK.EXE");
                                        if (File.Exists(outlookExe)) return true;
                                    }
                                }
                            }
                        }
                    }
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Gets SMTP settings from user input
        /// </summary>
        private async Task<SMTPSettings> GetSMTPSettingsAsync()
        {
            try
            {
                using (var dialog = new EmailSettingsDialog())
                {
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        return dialog.Settings;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to get SMTP settings: {ex.Message}");
            }

            return null;
        }
    }

    /// <summary>
    /// Represents the result of an email sending operation
    /// </summary>
    public class EmailResult
    {
        public bool Success { get; set; }
        public string Method { get; set; }
        public string Message { get; set; }
    }

    /// <summary>
    /// Represents SMTP settings for email sending
    /// </summary>
    public class SMTPSettings
    {
        public string Server { get; set; }
        public int Port { get; set; } = 587;
        public bool UseSSL { get; set; } = true;
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
