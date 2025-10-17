using System;
using System.Drawing;
using System.Windows.Forms;

namespace KNetwork.Services
{
    /// <summary>
    /// Dialog for entering email recipient information
    /// </summary>
    public partial class EmailRecipientDialog : Form
    {
        public string RecipientEmail { get; private set; }
        public string Subject { get; private set; }

        public EmailRecipientDialog()
        {
            InitializeComponent();
            LoadDefaultValues();
        }

        /// <summary>
        /// Loads default values for the dialog
        /// </summary>
        private void LoadDefaultValues()
        {
            txtRecipientEmail.Text = "";
            txtSubject.Text = $"K-Network Diagnostic Report - {Environment.MachineName} - {DateTime.Now:yyyy-MM-dd HH:mm}";
        }

        /// <summary>
        /// Handles the OK button click
        /// </summary>
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                RecipientEmail = txtRecipientEmail.Text.Trim();
                Subject = txtSubject.Text.Trim();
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
        /// Validates the input fields
        /// </summary>
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtRecipientEmail.Text))
            {
                MessageBox.Show("Please enter a recipient email address.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRecipientEmail.Focus();
                return false;
            }

            if (!IsValidEmail(txtRecipientEmail.Text.Trim()))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRecipientEmail.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSubject.Text))
            {
                MessageBox.Show("Please enter a subject.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSubject.Focus();
                return false;
            }

            return true;
        }

        /// <summary>
        /// Validates email address format
        /// </summary>
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}

