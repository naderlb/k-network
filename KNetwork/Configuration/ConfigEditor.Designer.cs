namespace KNetwork.Configuration
{
    partial class ConfigEditor
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageNetwork = new System.Windows.Forms.TabPage();
            this.groupBoxPing = new System.Windows.Forms.GroupBox();
            this.txtPingHosts = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.numPingTimeout = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBoxTraceRoute = new System.Windows.Forms.GroupBox();
            this.txtTraceRouteHosts = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.numTraceRouteMaxHops = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBoxDns = new System.Windows.Forms.GroupBox();
            this.txtDnsServers = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.numDnsTimeout = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.tabPageLogging = new System.Windows.Forms.TabPage();
            this.groupBoxLogging = new System.Windows.Forms.GroupBox();
            this.chkEnableDetailedLogging = new System.Windows.Forms.CheckBox();
            this.btnBrowseLogDirectory = new System.Windows.Forms.Button();
            this.txtLogFileName = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtLogDirectory = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPageNetwork.SuspendLayout();
            this.groupBoxPing.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPingTimeout)).BeginInit();
            this.groupBoxTraceRoute.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTraceRouteMaxHops)).BeginInit();
            this.groupBoxDns.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDnsTimeout)).BeginInit();
            this.tabPageLogging.SuspendLayout();
            this.groupBoxLogging.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageNetwork);
            this.tabControl1.Controls.Add(this.tabPageLogging);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(600, 400);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPageNetwork
            // 
            this.tabPageNetwork.Controls.Add(this.groupBoxDns);
            this.tabPageNetwork.Controls.Add(this.groupBoxTraceRoute);
            this.tabPageNetwork.Controls.Add(this.groupBoxPing);
            this.tabPageNetwork.Location = new System.Drawing.Point(4, 22);
            this.tabPageNetwork.Name = "tabPageNetwork";
            this.tabPageNetwork.Padding = new System.Windows.Forms.Padding(10);
            this.tabPageNetwork.Size = new System.Drawing.Size(592, 374);
            this.tabPageNetwork.TabIndex = 0;
            this.tabPageNetwork.Text = "Network Settings";
            this.tabPageNetwork.UseVisualStyleBackColor = true;
            // 
            // groupBoxPing
            // 
            this.groupBoxPing.Controls.Add(this.numPingTimeout);
            this.groupBoxPing.Controls.Add(this.label2);
            this.groupBoxPing.Controls.Add(this.txtPingHosts);
            this.groupBoxPing.Controls.Add(this.label1);
            this.groupBoxPing.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxPing.Location = new System.Drawing.Point(10, 10);
            this.groupBoxPing.Name = "groupBoxPing";
            this.groupBoxPing.Size = new System.Drawing.Size(572, 120);
            this.groupBoxPing.TabIndex = 0;
            this.groupBoxPing.TabStop = false;
            this.groupBoxPing.Text = "Ping Configuration";
            // 
            // txtPingHosts
            // 
            this.txtPingHosts.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPingHosts.Location = new System.Drawing.Point(15, 35);
            this.txtPingHosts.Multiline = true;
            this.txtPingHosts.Name = "txtPingHosts";
            this.txtPingHosts.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtPingHosts.Size = new System.Drawing.Size(540, 50);
            this.txtPingHosts.TabIndex = 1;
            this.txtPingHosts.TextChanged += new System.EventHandler(this.OnTextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ping Hosts:";
            // 
            // numPingTimeout
            // 
            this.numPingTimeout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numPingTimeout.Location = new System.Drawing.Point(450, 95);
            this.numPingTimeout.Maximum = new decimal(new int[] {
            30000,
            0,
            0,
            0});
            this.numPingTimeout.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numPingTimeout.Name = "numPingTimeout";
            this.numPingTimeout.Size = new System.Drawing.Size(105, 20);
            this.numPingTimeout.TabIndex = 3;
            this.numPingTimeout.Value = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.numPingTimeout.ValueChanged += new System.EventHandler(this.OnValueChanged);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(350, 97);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Timeout (ms):";
            // 
            // groupBoxTraceRoute
            // 
            this.groupBoxTraceRoute.Controls.Add(this.numTraceRouteMaxHops);
            this.groupBoxTraceRoute.Controls.Add(this.label4);
            this.groupBoxTraceRoute.Controls.Add(this.txtTraceRouteHosts);
            this.groupBoxTraceRoute.Controls.Add(this.label3);
            this.groupBoxTraceRoute.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxTraceRoute.Location = new System.Drawing.Point(10, 130);
            this.groupBoxTraceRoute.Name = "groupBoxTraceRoute";
            this.groupBoxTraceRoute.Size = new System.Drawing.Size(572, 120);
            this.groupBoxTraceRoute.TabIndex = 1;
            this.groupBoxTraceRoute.TabStop = false;
            this.groupBoxTraceRoute.Text = "Trace Route Configuration";
            // 
            // txtTraceRouteHosts
            // 
            this.txtTraceRouteHosts.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTraceRouteHosts.Location = new System.Drawing.Point(15, 35);
            this.txtTraceRouteHosts.Multiline = true;
            this.txtTraceRouteHosts.Name = "txtTraceRouteHosts";
            this.txtTraceRouteHosts.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTraceRouteHosts.Size = new System.Drawing.Size(540, 50);
            this.txtTraceRouteHosts.TabIndex = 1;
            this.txtTraceRouteHosts.TextChanged += new System.EventHandler(this.OnTextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Trace Route Hosts:";
            // 
            // numTraceRouteMaxHops
            // 
            this.numTraceRouteMaxHops.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numTraceRouteMaxHops.Location = new System.Drawing.Point(450, 95);
            this.numTraceRouteMaxHops.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numTraceRouteMaxHops.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numTraceRouteMaxHops.Name = "numTraceRouteMaxHops";
            this.numTraceRouteMaxHops.Size = new System.Drawing.Size(105, 20);
            this.numTraceRouteMaxHops.TabIndex = 3;
            this.numTraceRouteMaxHops.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.numTraceRouteMaxHops.ValueChanged += new System.EventHandler(this.OnValueChanged);
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(350, 97);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(94, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "Max Hops:";
            // 
            // groupBoxDns
            // 
            this.groupBoxDns.Controls.Add(this.numDnsTimeout);
            this.groupBoxDns.Controls.Add(this.label6);
            this.groupBoxDns.Controls.Add(this.txtDnsServers);
            this.groupBoxDns.Controls.Add(this.label5);
            this.groupBoxDns.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxDns.Location = new System.Drawing.Point(10, 250);
            this.groupBoxDns.Name = "groupBoxDns";
            this.groupBoxDns.Size = new System.Drawing.Size(572, 120);
            this.groupBoxDns.TabIndex = 2;
            this.groupBoxDns.TabStop = false;
            this.groupBoxDns.Text = "DNS Configuration";
            // 
            // txtDnsServers
            // 
            this.txtDnsServers.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDnsServers.Location = new System.Drawing.Point(15, 35);
            this.txtDnsServers.Multiline = true;
            this.txtDnsServers.Name = "txtDnsServers";
            this.txtDnsServers.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDnsServers.Size = new System.Drawing.Size(540, 50);
            this.txtDnsServers.TabIndex = 1;
            this.txtDnsServers.TextChanged += new System.EventHandler(this.OnTextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(15, 20);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(70, 13);
            this.label5.TabIndex = 0;
            this.label5.Text = "DNS Servers:";
            // 
            // numDnsTimeout
            // 
            this.numDnsTimeout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numDnsTimeout.Location = new System.Drawing.Point(450, 95);
            this.numDnsTimeout.Maximum = new decimal(new int[] {
            30000,
            0,
            0,
            0});
            this.numDnsTimeout.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numDnsTimeout.Name = "numDnsTimeout";
            this.numDnsTimeout.Size = new System.Drawing.Size(105, 20);
            this.numDnsTimeout.TabIndex = 3;
            this.numDnsTimeout.Value = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.numDnsTimeout.ValueChanged += new System.EventHandler(this.OnValueChanged);
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(350, 97);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(94, 13);
            this.label6.TabIndex = 2;
            this.label6.Text = "Timeout (ms):";
            // 
            // tabPageLogging
            // 
            this.tabPageLogging.Controls.Add(this.groupBoxLogging);
            this.tabPageLogging.Location = new System.Drawing.Point(4, 22);
            this.tabPageLogging.Name = "tabPageLogging";
            this.tabPageLogging.Padding = new System.Windows.Forms.Padding(10);
            this.tabPageLogging.Size = new System.Drawing.Size(592, 374);
            this.tabPageLogging.TabIndex = 1;
            this.tabPageLogging.Text = "Logging Settings";
            this.tabPageLogging.UseVisualStyleBackColor = true;
            // 
            // groupBoxLogging
            // 
            this.groupBoxLogging.Controls.Add(this.chkEnableDetailedLogging);
            this.groupBoxLogging.Controls.Add(this.btnBrowseLogDirectory);
            this.groupBoxLogging.Controls.Add(this.txtLogFileName);
            this.groupBoxLogging.Controls.Add(this.label8);
            this.groupBoxLogging.Controls.Add(this.txtLogDirectory);
            this.groupBoxLogging.Controls.Add(this.label7);
            this.groupBoxLogging.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxLogging.Location = new System.Drawing.Point(10, 10);
            this.groupBoxLogging.Name = "groupBoxLogging";
            this.groupBoxLogging.Size = new System.Drawing.Size(572, 354);
            this.groupBoxLogging.TabIndex = 0;
            this.groupBoxLogging.TabStop = false;
            this.groupBoxLogging.Text = "Logging Configuration";
            // 
            // chkEnableDetailedLogging
            // 
            this.chkEnableDetailedLogging.AutoSize = true;
            this.chkEnableDetailedLogging.Location = new System.Drawing.Point(15, 120);
            this.chkEnableDetailedLogging.Name = "chkEnableDetailedLogging";
            this.chkEnableDetailedLogging.Size = new System.Drawing.Size(140, 17);
            this.chkEnableDetailedLogging.TabIndex = 5;
            this.chkEnableDetailedLogging.Text = "Enable Detailed Logging";
            this.chkEnableDetailedLogging.UseVisualStyleBackColor = true;
            this.chkEnableDetailedLogging.CheckedChanged += new System.EventHandler(this.OnCheckedChanged);
            // 
            // btnBrowseLogDirectory
            // 
            this.btnBrowseLogDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowseLogDirectory.Location = new System.Drawing.Point(500, 35);
            this.btnBrowseLogDirectory.Name = "btnBrowseLogDirectory";
            this.btnBrowseLogDirectory.Size = new System.Drawing.Size(55, 23);
            this.btnBrowseLogDirectory.TabIndex = 2;
            this.btnBrowseLogDirectory.Text = "Browse";
            this.btnBrowseLogDirectory.UseVisualStyleBackColor = true;
            this.btnBrowseLogDirectory.Click += new System.EventHandler(this.btnBrowseLogDirectory_Click);
            // 
            // txtLogFileName
            // 
            this.txtLogFileName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLogFileName.Location = new System.Drawing.Point(15, 85);
            this.txtLogFileName.Name = "txtLogFileName";
            this.txtLogFileName.Size = new System.Drawing.Size(540, 20);
            this.txtLogFileName.TabIndex = 4;
            this.txtLogFileName.TextChanged += new System.EventHandler(this.OnTextChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(15, 70);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(80, 13);
            this.label8.TabIndex = 3;
            this.label8.Text = "Log File Name:";
            // 
            // txtLogDirectory
            // 
            this.txtLogDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLogDirectory.Location = new System.Drawing.Point(15, 35);
            this.txtLogDirectory.Name = "txtLogDirectory";
            this.txtLogDirectory.Size = new System.Drawing.Size(480, 20);
            this.txtLogDirectory.TabIndex = 1;
            this.txtLogDirectory.TextChanged += new System.EventHandler(this.OnTextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(15, 20);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(75, 13);
            this.label7.TabIndex = 0;
            this.label7.Text = "Log Directory:";
            // 
            // panelButtons
            // 
            this.panelButtons.Controls.Add(this.btnReset);
            this.panelButtons.Controls.Add(this.btnApply);
            this.panelButtons.Controls.Add(this.btnCancel);
            this.panelButtons.Controls.Add(this.btnOK);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Location = new System.Drawing.Point(0, 400);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(600, 50);
            this.panelButtons.TabIndex = 1;
            // 
            // btnReset
            // 
            this.btnReset.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnReset.Location = new System.Drawing.Point(15, 15);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(75, 25);
            this.btnReset.TabIndex = 0;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnApply
            // 
            this.btnApply.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnApply.Location = new System.Drawing.Point(345, 15);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(75, 25);
            this.btnApply.TabIndex = 1;
            this.btnApply.Text = "Apply";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(510, 15);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 25);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOK.Location = new System.Drawing.Point(430, 15);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 25);
            this.btnOK.TabIndex = 2;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // ConfigEditor
            // 
            this.AcceptButton = this.btnOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(600, 450);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.panelButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ConfigEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Configuration Editor";
            this.tabControl1.ResumeLayout(false);
            this.tabPageNetwork.ResumeLayout(false);
            this.groupBoxPing.ResumeLayout(false);
            this.groupBoxPing.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPingTimeout)).EndInit();
            this.groupBoxTraceRoute.ResumeLayout(false);
            this.groupBoxTraceRoute.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTraceRouteMaxHops)).EndInit();
            this.groupBoxDns.ResumeLayout(false);
            this.groupBoxDns.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDnsTimeout)).EndInit();
            this.tabPageLogging.ResumeLayout(false);
            this.groupBoxLogging.ResumeLayout(false);
            this.groupBoxLogging.PerformLayout();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageNetwork;
        private System.Windows.Forms.TabPage tabPageLogging;
        private System.Windows.Forms.GroupBox groupBoxPing;
        private System.Windows.Forms.TextBox txtPingHosts;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numPingTimeout;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBoxTraceRoute;
        private System.Windows.Forms.TextBox txtTraceRouteHosts;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numTraceRouteMaxHops;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBoxDns;
        private System.Windows.Forms.TextBox txtDnsServers;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numDnsTimeout;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox groupBoxLogging;
        private System.Windows.Forms.CheckBox chkEnableDetailedLogging;
        private System.Windows.Forms.Button btnBrowseLogDirectory;
        private System.Windows.Forms.TextBox txtLogFileName;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtLogDirectory;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
    }
}


