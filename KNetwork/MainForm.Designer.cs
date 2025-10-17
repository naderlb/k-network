namespace KNetwork
{
    partial class MainForm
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openConfigurationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveConfigurationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.setLogLocationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.configurationEditorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clearLogToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.traceRouteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dnsCheckToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.proxyCheckToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.connectivityToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.panelSpacer = new System.Windows.Forms.Panel();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnPing = new System.Windows.Forms.Button();
            this.btnTraceRoute = new System.Windows.Forms.Button();
            this.btnDnsCheck = new System.Windows.Forms.Button();
            this.btnProxyCheck = new System.Windows.Forms.Button();
            this.btnConnectivity = new System.Windows.Forms.Button();
            this.btnTcpPing = new System.Windows.Forms.Button();
            this.btnStunTest = new System.Windows.Forms.Button();
            this.btnMtuTest = new System.Windows.Forms.Button();
            this.btnSendEmail = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnClearLog = new System.Windows.Forms.Button();
            this.panelLog = new System.Windows.Forms.Panel();
            this.txtLogOutput = new System.Windows.Forms.TextBox();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip1.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.panelLog.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.editToolStripMenuItem,
            this.viewToolStripMenuItem,
            this.toolsToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1200, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openConfigurationToolStripMenuItem,
            this.saveConfigurationToolStripMenuItem,
            this.toolStripSeparator1,
            this.setLogLocationToolStripMenuItem,
            this.toolStripSeparator2,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // openConfigurationToolStripMenuItem
            // 
            this.openConfigurationToolStripMenuItem.Name = "openConfigurationToolStripMenuItem";
            this.openConfigurationToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.openConfigurationToolStripMenuItem.Text = "Open Configuration";
            this.openConfigurationToolStripMenuItem.Click += new System.EventHandler(this.openConfigurationToolStripMenuItem_Click);
            // 
            // saveConfigurationToolStripMenuItem
            // 
            this.saveConfigurationToolStripMenuItem.Name = "saveConfigurationToolStripMenuItem";
            this.saveConfigurationToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.saveConfigurationToolStripMenuItem.Text = "Save Configuration";
            this.saveConfigurationToolStripMenuItem.Click += new System.EventHandler(this.saveConfigurationToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(177, 6);
            // 
            // setLogLocationToolStripMenuItem
            // 
            this.setLogLocationToolStripMenuItem.Name = "setLogLocationToolStripMenuItem";
            this.setLogLocationToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.setLogLocationToolStripMenuItem.Text = "Set Log Location";
            this.setLogLocationToolStripMenuItem.Click += new System.EventHandler(this.setLogLocationToolStripMenuItem_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(177, 6);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.configurationEditorToolStripMenuItem});
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(39, 20);
            this.editToolStripMenuItem.Text = "Edit";
            // 
            // configurationEditorToolStripMenuItem
            // 
            this.configurationEditorToolStripMenuItem.Name = "configurationEditorToolStripMenuItem";
            this.configurationEditorToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.configurationEditorToolStripMenuItem.Text = "Configuration Editor";
            this.configurationEditorToolStripMenuItem.Click += new System.EventHandler(this.configurationEditorToolStripMenuItem_Click);
            // 
            // viewToolStripMenuItem
            // 
            this.viewToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.clearLogToolStripMenuItem});
            this.viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            this.viewToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.viewToolStripMenuItem.Text = "View";
            // 
            // clearLogToolStripMenuItem
            // 
            this.clearLogToolStripMenuItem.Name = "clearLogToolStripMenuItem";
            this.clearLogToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.clearLogToolStripMenuItem.Text = "Clear Log";
            this.clearLogToolStripMenuItem.Click += new System.EventHandler(this.clearLogToolStripMenuItem_Click);
            // 
            // toolsToolStripMenuItem
            // 
            this.toolsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.pingToolStripMenuItem,
            this.traceRouteToolStripMenuItem,
            this.dnsCheckToolStripMenuItem,
            this.proxyCheckToolStripMenuItem,
            this.connectivityToolStripMenuItem});
            this.toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            this.toolsToolStripMenuItem.Size = new System.Drawing.Size(46, 20);
            this.toolsToolStripMenuItem.Text = "Tools";
            // 
            // pingToolStripMenuItem
            // 
            this.pingToolStripMenuItem.Name = "pingToolStripMenuItem";
            this.pingToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.pingToolStripMenuItem.Text = "Ping";
            this.pingToolStripMenuItem.Click += new System.EventHandler(this.pingToolStripMenuItem_Click);
            // 
            // traceRouteToolStripMenuItem
            // 
            this.traceRouteToolStripMenuItem.Name = "traceRouteToolStripMenuItem";
            this.traceRouteToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.traceRouteToolStripMenuItem.Text = "Trace Route";
            this.traceRouteToolStripMenuItem.Click += new System.EventHandler(this.traceRouteToolStripMenuItem_Click);
            // 
            // dnsCheckToolStripMenuItem
            // 
            this.dnsCheckToolStripMenuItem.Name = "dnsCheckToolStripMenuItem";
            this.dnsCheckToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.dnsCheckToolStripMenuItem.Text = "DNS Check";
            this.dnsCheckToolStripMenuItem.Click += new System.EventHandler(this.dnsCheckToolStripMenuItem_Click);
            // 
            // proxyCheckToolStripMenuItem
            // 
            this.proxyCheckToolStripMenuItem.Name = "proxyCheckToolStripMenuItem";
            this.proxyCheckToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.proxyCheckToolStripMenuItem.Text = "Proxy Check";
            this.proxyCheckToolStripMenuItem.Click += new System.EventHandler(this.proxyCheckToolStripMenuItem_Click);
            // 
            // connectivityToolStripMenuItem
            // 
            this.connectivityToolStripMenuItem.Name = "connectivityToolStripMenuItem";
            this.connectivityToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.connectivityToolStripMenuItem.Text = "Connectivity";
            this.connectivityToolStripMenuItem.Click += new System.EventHandler(this.connectivityToolStripMenuItem_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            // 
            // panelMain
            // 
            this.panelMain.Controls.Add(this.panelButtons);
            this.panelMain.Controls.Add(this.panelSpacer);
            this.panelMain.Controls.Add(this.panelLog);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 24);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1200, 726);
            this.panelMain.TabIndex = 1;
            this.panelMain.Padding = new System.Windows.Forms.Padding(0);
            // 
            // panelButtons
            // 
            this.panelButtons.Controls.Add(this.btnStart);
            this.panelButtons.Controls.Add(this.btnPing);
            this.panelButtons.Controls.Add(this.btnTraceRoute);
            this.panelButtons.Controls.Add(this.btnDnsCheck);
            this.panelButtons.Controls.Add(this.btnProxyCheck);
            this.panelButtons.Controls.Add(this.btnConnectivity);
            this.panelButtons.Controls.Add(this.btnTcpPing);
            this.panelButtons.Controls.Add(this.btnStunTest);
            this.panelButtons.Controls.Add(this.btnMtuTest);
            this.panelButtons.Controls.Add(this.btnSendEmail);
            this.panelButtons.Controls.Add(this.btnStop);
            this.panelButtons.Controls.Add(this.btnClearLog);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelButtons.Location = new System.Drawing.Point(0, 0);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Padding = new System.Windows.Forms.Padding(10);
            this.panelButtons.Size = new System.Drawing.Size(1200, 80);
            this.panelButtons.TabIndex = 0;
            // 
            // panelSpacer
            // 
            this.panelSpacer.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSpacer.Location = new System.Drawing.Point(0, 80);
            this.panelSpacer.Name = "panelSpacer";
            this.panelSpacer.Size = new System.Drawing.Size(1200, 40);
            this.panelSpacer.TabIndex = 1;
            // 
            // btnStart
            // 
            this.btnStart.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnStart.Location = new System.Drawing.Point(13, 13);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(120, 50);
            this.btnStart.TabIndex = 0;
            this.btnStart.Text = "Start All Tests";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnPing
            // 
            this.btnPing.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPing.Location = new System.Drawing.Point(150, 13);
            this.btnPing.Name = "btnPing";
            this.btnPing.Size = new System.Drawing.Size(100, 50);
            this.btnPing.TabIndex = 1;
            this.btnPing.Text = "Ping";
            this.btnPing.UseVisualStyleBackColor = false;
            this.btnPing.Click += new System.EventHandler(this.btnPing_Click);
            // 
            // btnTraceRoute
            // 
            this.btnTraceRoute.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnTraceRoute.Location = new System.Drawing.Point(265, 13);
            this.btnTraceRoute.Name = "btnTraceRoute";
            this.btnTraceRoute.Size = new System.Drawing.Size(100, 50);
            this.btnTraceRoute.TabIndex = 2;
            this.btnTraceRoute.Text = "Trace Route";
            this.btnTraceRoute.UseVisualStyleBackColor = false;
            this.btnTraceRoute.Click += new System.EventHandler(this.btnTraceRoute_Click);
            // 
            // btnDnsCheck
            // 
            this.btnDnsCheck.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDnsCheck.Location = new System.Drawing.Point(380, 13);
            this.btnDnsCheck.Name = "btnDnsCheck";
            this.btnDnsCheck.Size = new System.Drawing.Size(100, 50);
            this.btnDnsCheck.TabIndex = 3;
            this.btnDnsCheck.Text = "DNS Check";
            this.btnDnsCheck.UseVisualStyleBackColor = false;
            this.btnDnsCheck.Click += new System.EventHandler(this.btnDnsCheck_Click);
            // 
            // btnProxyCheck
            // 
            this.btnProxyCheck.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnProxyCheck.Location = new System.Drawing.Point(495, 13);
            this.btnProxyCheck.Name = "btnProxyCheck";
            this.btnProxyCheck.Size = new System.Drawing.Size(100, 50);
            this.btnProxyCheck.TabIndex = 4;
            this.btnProxyCheck.Text = "Proxy Check";
            this.btnProxyCheck.UseVisualStyleBackColor = false;
            this.btnProxyCheck.Click += new System.EventHandler(this.btnProxyCheck_Click);
            // 
            // btnConnectivity
            // 
            this.btnConnectivity.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnConnectivity.Location = new System.Drawing.Point(610, 13);
            this.btnConnectivity.Name = "btnConnectivity";
            this.btnConnectivity.Size = new System.Drawing.Size(100, 50);
            this.btnConnectivity.TabIndex = 5;
            this.btnConnectivity.Text = "Connectivity";
            this.btnConnectivity.UseVisualStyleBackColor = false;
            this.btnConnectivity.Click += new System.EventHandler(this.btnConnectivity_Click);
            // 
            // btnTcpPing
            // 
            this.btnTcpPing.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnTcpPing.Location = new System.Drawing.Point(725, 13);
            this.btnTcpPing.Name = "btnTcpPing";
            this.btnTcpPing.Size = new System.Drawing.Size(100, 50);
            this.btnTcpPing.TabIndex = 6;
            this.btnTcpPing.Text = "TCP Ping";
            this.btnTcpPing.UseVisualStyleBackColor = false;
            this.btnTcpPing.Click += new System.EventHandler(this.btnTcpPing_Click);
            // 
            // btnStunTest
            // 
            this.btnStunTest.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnStunTest.Location = new System.Drawing.Point(840, 13);
            this.btnStunTest.Name = "btnStunTest";
            this.btnStunTest.Size = new System.Drawing.Size(100, 50);
            this.btnStunTest.TabIndex = 7;
            this.btnStunTest.Text = "STUN Test";
            this.btnStunTest.UseVisualStyleBackColor = false;
            this.btnStunTest.Click += new System.EventHandler(this.btnStunTest_Click);
            // 
            // btnMtuTest
            // 
            this.btnMtuTest.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnMtuTest.Location = new System.Drawing.Point(955, 13);
            this.btnMtuTest.Name = "btnMtuTest";
            this.btnMtuTest.Size = new System.Drawing.Size(100, 50);
            this.btnMtuTest.TabIndex = 8;
            this.btnMtuTest.Text = "MTU Test";
            this.btnMtuTest.UseVisualStyleBackColor = false;
            this.btnMtuTest.Click += new System.EventHandler(this.btnMtuTest_Click);
            // 
            // btnSendEmail
            // 
            this.btnSendEmail.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSendEmail.Location = new System.Drawing.Point(1065, 13);
            this.btnSendEmail.Name = "btnSendEmail";
            this.btnSendEmail.Size = new System.Drawing.Size(100, 50);
            this.btnSendEmail.TabIndex = 9;
            this.btnSendEmail.Text = "Open Logs";
            this.btnSendEmail.UseVisualStyleBackColor = false;
            this.btnSendEmail.Click += new System.EventHandler(this.btnSendEmail_Click);
            // 
            // btnStop
            // 
            this.btnStop.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnStop.Location = new System.Drawing.Point(1070, 13);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(100, 50);
            this.btnStop.TabIndex = 10;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = false;
            this.btnStop.Visible = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnClearLog
            // 
            this.btnClearLog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearLog.Location = new System.Drawing.Point(960, 13);
            this.btnClearLog.Name = "btnClearLog";
            this.btnClearLog.Size = new System.Drawing.Size(100, 50);
            this.btnClearLog.TabIndex = 11;
            this.btnClearLog.Text = "Clear Log";
            this.btnClearLog.UseVisualStyleBackColor = false;
            this.btnClearLog.Click += new System.EventHandler(this.btnClearLog_Click);
            // 
            // panelLog
            // 
            this.panelLog.Controls.Add(this.txtLogOutput);
            this.panelLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLog.Location = new System.Drawing.Point(0, 120);
            this.panelLog.Name = "panelLog";
            this.panelLog.Padding = new System.Windows.Forms.Padding(10, 20, 10, 10);
            this.panelLog.Size = new System.Drawing.Size(1200, 606);
            this.panelLog.TabIndex = 2;
            // 
            // txtLogOutput
            // 
            this.txtLogOutput.BackColor = System.Drawing.Color.Black;
            this.txtLogOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLogOutput.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLogOutput.ForeColor = System.Drawing.Color.LimeGreen;
            this.txtLogOutput.Location = new System.Drawing.Point(10, 20);
            this.txtLogOutput.Multiline = true;
            this.txtLogOutput.Name = "txtLogOutput";
            this.txtLogOutput.ReadOnly = true;
            this.txtLogOutput.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtLogOutput.Size = new System.Drawing.Size(1180, 576);
            this.txtLogOutput.TabIndex = 0;
            this.txtLogOutput.WordWrap = false;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.toolStripStatusLabel2});
            this.statusStrip1.Location = new System.Drawing.Point(0, 750);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1200, 22);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(1183, 17);
            this.toolStripStatusLabel1.Spring = true;
            this.toolStripStatusLabel1.Text = "K-Network - Network Monitoring Tool | By: Nader Barakat | Website: https://www.naderb.org";
            this.toolStripStatusLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(39, 17);
            this.toolStripStatusLabel2.Text = "Ready";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 772);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "K-Network - Network Monitoring Tool | By: Nader Barakat | https://www.naderb.org";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.panelButtons.ResumeLayout(false);
            this.panelLog.ResumeLayout(false);
            this.panelLog.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openConfigurationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveConfigurationToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem setLogLocationToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem configurationEditorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clearLogToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem traceRouteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dnsCheckToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem proxyCheckToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem connectivityToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Panel panelSpacer;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnPing;
        private System.Windows.Forms.Button btnTraceRoute;
        private System.Windows.Forms.Button btnDnsCheck;
        private System.Windows.Forms.Button btnProxyCheck;
        private System.Windows.Forms.Button btnConnectivity;
        private System.Windows.Forms.Button btnTcpPing;
        private System.Windows.Forms.Button btnStunTest;
        private System.Windows.Forms.Button btnMtuTest;
        private System.Windows.Forms.Button btnSendEmail;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnClearLog;
        private System.Windows.Forms.Panel panelLog;
        private System.Windows.Forms.TextBox txtLogOutput;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
    }
}

