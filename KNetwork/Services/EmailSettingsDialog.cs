using System;
using System.Drawing;
using System.Windows.Forms;

namespace KNetwork.Services
{
    /// <summary>
    /// Dialog for configuring SMTP email settings
    /// </summary>
    public partial class EmailSettingsDialog : Form
    {
        public SMTPSettings Settings { get; private set; }

        public EmailSettingsDialog()
        {
            InitializeComponent();
            LoadDefaultSettings();
        }

        /// <summary>
        /// Loads default SMTP settings
        /// </summary>
        private void LoadDefaultSettings()
        {
            // Common SMTP settings
            cmbServer.Items.AddRange(new[]
            {
                "smtp.gmail.com",
                "smtp.outlook.com",
                "smtp.office365.com",
                "smtp.yahoo.com",
                "smtp.mail.yahoo.com",
                "smtp.aol.com",
                "smtp.zoho.com"
            });

            cmbServer.Text = "smtp.gmail.com";
            numPort.Value = 587;
            chkUseSSL.Checked = true;
        }

        /// <summary>
        /// Handles the OK button click
        /// </summary>
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (ValidateSettings())
            {
                Settings = new SMTPSettings
                {
                    Server = txtServer.Text.Trim(),
                    Port = (int)numPort.Value,
                    UseSSL = chkUseSSL.Checked,
                    Username = txtUsername.Text.Trim(),
                    Password = txtPassword.Text
                };

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        /// <summary>
        /// Handles the Cancel button click
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        /// <summary>
        /// Handles the Test Connection button click
        /// </summary>
        private void btnTest_Click(object sender, EventArgs e)
        {
            if (ValidateSettings())
            {
                try
                {
                    using (var client = new System.Net.Mail.SmtpClient(txtServer.Text.Trim(), (int)numPort.Value))
                    {
                        client.EnableSsl = chkUseSSL.Checked;
                        client.Credentials = new System.Net.NetworkCredential(txtUsername.Text.Trim(), txtPassword.Text);
                        
                        // Test connection
                        client.Send(new System.Net.Mail.MailMessage(txtUsername.Text.Trim(), txtUsername.Text.Trim(), "Test", "Test"));
                    }

                    MessageBox.Show("SMTP connection test successful!", "Test Result", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"SMTP connection test failed:\n{ex.Message}", "Test Result", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        /// <summary>
        /// Handles the server combo box selection change
        /// </summary>
        private void cmbServer_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtServer.Text = cmbServer.Text;
            UpdatePortForServer();
        }

        /// <summary>
        /// Updates port and SSL settings based on selected server
        /// </summary>
        private void UpdatePortForServer()
        {
            var server = cmbServer.Text.ToLower();
            
            if (server.Contains("gmail"))
            {
                numPort.Value = 587;
                chkUseSSL.Checked = true;
            }
            else if (server.Contains("outlook") || server.Contains("office365"))
            {
                numPort.Value = 587;
                chkUseSSL.Checked = true;
            }
            else if (server.Contains("yahoo"))
            {
                numPort.Value = 587;
                chkUseSSL.Checked = true;
            }
            else if (server.Contains("aol"))
            {
                numPort.Value = 587;
                chkUseSSL.Checked = true;
            }
            else if (server.Contains("zoho"))
            {
                numPort.Value = 587;
                chkUseSSL.Checked = true;
            }
        }

        /// <summary>
        /// Validates the SMTP settings
        /// </summary>
        private bool ValidateSettings()
        {
            if (string.IsNullOrWhiteSpace(txtServer.Text))
            {
                MessageBox.Show("Please enter an SMTP server.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtServer.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Please enter a username.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter a password.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }

            if (numPort.Value < 1 || numPort.Value > 65535)
            {
                MessageBox.Show("Please enter a valid port number (1-65535).", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numPort.Focus();
                return false;
            }

            return true;
        }
    }
}

