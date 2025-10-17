using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace KNetwork.Services
{
    /// <summary>
    /// Centralized logging service for the K-Network application
    /// Handles both UI logging and file logging
    /// </summary>
    public class Logger
    {
        private static Logger _instance;
        private static readonly object _lock = new object();
        private string _logDirectory;
        private string _logFileName;
        private TextBox _logTextBox;
        private bool _enableDetailedLogging;

        private Logger()
        {
            _logDirectory = "logs";
            _logFileName = "knetwork.log";
            _enableDetailedLogging = true;
        }

        public static Logger Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                            _instance = new Logger();
                    }
                }
                return _instance;
            }
        }

        /// <summary>
        /// Sets the UI text box for real-time logging display
        /// </summary>
        public void SetLogTextBox(TextBox textBox)
        {
            _logTextBox = textBox;
        }

        /// <summary>
        /// Configures logging settings
        /// </summary>
        public void Configure(string logDirectory, string logFileName, bool enableDetailedLogging)
        {
            _logDirectory = logDirectory;
            _logFileName = logFileName;
            _enableDetailedLogging = enableDetailedLogging;
        }

        /// <summary>
        /// Logs an information message
        /// </summary>
        public void LogInfo(string message)
        {
            LogMessage("INFO", message);
        }

        /// <summary>
        /// Logs a warning message
        /// </summary>
        public void LogWarning(string message)
        {
            LogMessage("WARN", message);
        }

        /// <summary>
        /// Logs an error message
        /// </summary>
        public void LogError(string message)
        {
            LogMessage("ERROR", message);
        }

        /// <summary>
        /// Logs a debug message (only if detailed logging is enabled)
        /// </summary>
        public void LogDebug(string message)
        {
            if (_enableDetailedLogging)
            {
                LogMessage("DEBUG", message);
            }
        }

        /// <summary>
        /// Logs a success message
        /// </summary>
        public void LogSuccess(string message)
        {
            LogMessage("SUCCESS", message);
        }

        /// <summary>
        /// Logs a network operation result
        /// </summary>
        public void LogNetwork(string operation, string details)
        {
            LogMessage("NETWORK", $"{operation}: {details}");
        }

        /// <summary>
        /// Core logging method that handles both UI and file logging
        /// </summary>
        private void LogMessage(string level, string message)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            string logEntry = $"[{timestamp}] [{level}] {message}";

            // Update UI if text box is available
            if (_logTextBox != null)
            {
                try
                {
                    if (_logTextBox.InvokeRequired)
                    {
                        _logTextBox.Invoke(new Action(() => AppendToLogTextBox(logEntry)));
                    }
                    else
                    {
                        AppendToLogTextBox(logEntry);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Failed to update UI log: {ex.Message}");
                }
            }

            // Write to file
            WriteToLogFile(logEntry);
        }

        /// <summary>
        /// Appends message to the log text box with proper formatting
        /// </summary>
        private void AppendToLogTextBox(string logEntry)
        {
            try
            {
                if (_logTextBox.TextLength > 100000) // Limit log size to prevent memory issues
                {
                    _logTextBox.Text = _logTextBox.Text.Substring(50000); // Keep last half
                }

                _logTextBox.AppendText(logEntry + Environment.NewLine);
                _logTextBox.SelectionStart = _logTextBox.TextLength;
                _logTextBox.ScrollToCaret();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to append to log text box: {ex.Message}");
            }
        }

        /// <summary>
        /// Writes log entry to file
        /// </summary>
        private void WriteToLogFile(string logEntry)
        {
            try
            {
                // Ensure log directory exists
                if (!Directory.Exists(_logDirectory))
                {
                    Directory.CreateDirectory(_logDirectory);
                }

                string logFilePath = Path.Combine(_logDirectory, _logFileName);
                
                // Use a lock to prevent concurrent access issues
                lock (_lock)
                {
                    using (StreamWriter writer = new StreamWriter(logFilePath, true, Encoding.UTF8))
                    {
                        writer.WriteLine(logEntry);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to write to log file: {ex.Message}");
            }
        }

        /// <summary>
        /// Clears the log display
        /// </summary>
        public void ClearLog()
        {
            if (_logTextBox != null)
            {
                try
                {
                    if (_logTextBox.InvokeRequired)
                    {
                        _logTextBox.Invoke(new Action(() => _logTextBox.Clear()));
                    }
                    else
                    {
                        _logTextBox.Clear();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Failed to clear log: {ex.Message}");
                }
            }
            
            // Also clear the log file
            ClearLogFile();
        }
        
        /// <summary>
        /// Clears the log file
        /// </summary>
        private void ClearLogFile()
        {
            try
            {
                if (!string.IsNullOrEmpty(_logDirectory) && !string.IsNullOrEmpty(_logFileName))
                {
                    var logFilePath = Path.Combine(_logDirectory, _logFileName);
                    if (File.Exists(logFilePath))
                    {
                        File.WriteAllText(logFilePath, string.Empty);
                        System.Diagnostics.Debug.WriteLine($"Log file cleared: {logFilePath}");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to clear log file: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets the current log file path
        /// </summary>
        public string GetLogFilePath()
        {
            return Path.Combine(_logDirectory, _logFileName);
        }

        /// <summary>
        /// Creates a new log file with timestamp
        /// </summary>
        public void CreateNewLogFile()
        {
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            _logFileName = $"knetwork_{timestamp}.log";
            LogInfo($"Created new log file: {_logFileName}");
        }
    }
}


