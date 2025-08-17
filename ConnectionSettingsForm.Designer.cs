namespace DatabaseConfigurator
{
    partial class ConnectionSettingsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cboSavedConnections;
        private System.Windows.Forms.GroupBox grpConnectionDetails;
        private System.Windows.Forms.TextBox txtConnectionName;
        private System.Windows.Forms.TextBox txtServerName;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.RadioButton rbWindowsAuth;
        private System.Windows.Forms.RadioButton rbSqlAuth;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.NumericUpDown numConnectionTimeout;
        private System.Windows.Forms.CheckBox chkTrustCertificate;
        private System.Windows.Forms.Button btnTestConnection;
        private System.Windows.Forms.Button btnSaveConnection;
        private System.Windows.Forms.Button btnDeleteConnection;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblSavedConnections;
        private System.Windows.Forms.Label lblConnectionName;
        private System.Windows.Forms.Label lblServerName;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblConnectionTimeout;
        private System.Windows.Forms.Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cboSavedConnections = new System.Windows.Forms.ComboBox();
            this.grpConnectionDetails = new System.Windows.Forms.GroupBox();
            this.lblConnectionName = new System.Windows.Forms.Label();
            this.txtConnectionName = new System.Windows.Forms.TextBox();
            this.lblServerName = new System.Windows.Forms.Label();
            this.txtServerName = new System.Windows.Forms.TextBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.rbWindowsAuth = new System.Windows.Forms.RadioButton();
            this.rbSqlAuth = new System.Windows.Forms.RadioButton();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblConnectionTimeout = new System.Windows.Forms.Label();
            this.numConnectionTimeout = new System.Windows.Forms.NumericUpDown();
            this.chkTrustCertificate = new System.Windows.Forms.CheckBox();
            this.btnTestConnection = new System.Windows.Forms.Button();
            this.btnSaveConnection = new System.Windows.Forms.Button();
            this.btnDeleteConnection = new System.Windows.Forms.Button();
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblSavedConnections = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.grpConnectionDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numConnectionTimeout)).BeginInit();
            this.SuspendLayout();
            
            // lblSavedConnections
            this.lblSavedConnections.AutoSize = true;
            this.lblSavedConnections.Location = new System.Drawing.Point(12, 15);
            this.lblSavedConnections.Name = "lblSavedConnections";
            this.lblSavedConnections.Size = new System.Drawing.Size(97, 13);
            this.lblSavedConnections.TabIndex = 0;
            this.lblSavedConnections.Text = "Saved Connections:";
            
            // cboSavedConnections
            this.cboSavedConnections.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSavedConnections.FormattingEnabled = true;
            this.cboSavedConnections.Location = new System.Drawing.Point(115, 12);
            this.cboSavedConnections.Name = "cboSavedConnections";
            this.cboSavedConnections.Size = new System.Drawing.Size(350, 21);
            this.cboSavedConnections.TabIndex = 1;
            
            // btnDeleteConnection
            this.btnDeleteConnection.Enabled = false;
            this.btnDeleteConnection.Location = new System.Drawing.Point(471, 11);
            this.btnDeleteConnection.Name = "btnDeleteConnection";
            this.btnDeleteConnection.Size = new System.Drawing.Size(75, 23);
            this.btnDeleteConnection.TabIndex = 2;
            this.btnDeleteConnection.Text = "Delete";
            this.btnDeleteConnection.UseVisualStyleBackColor = true;
            
            // grpConnectionDetails
            this.grpConnectionDetails.Controls.Add(this.chkTrustCertificate);
            this.grpConnectionDetails.Controls.Add(this.lblConnectionTimeout);
            this.grpConnectionDetails.Controls.Add(this.numConnectionTimeout);
            this.grpConnectionDetails.Controls.Add(this.lblPassword);
            this.grpConnectionDetails.Controls.Add(this.txtPassword);
            this.grpConnectionDetails.Controls.Add(this.lblUsername);
            this.grpConnectionDetails.Controls.Add(this.txtUsername);
            this.grpConnectionDetails.Controls.Add(this.rbSqlAuth);
            this.grpConnectionDetails.Controls.Add(this.rbWindowsAuth);
            this.grpConnectionDetails.Controls.Add(this.lblPort);
            this.grpConnectionDetails.Controls.Add(this.txtPort);
            this.grpConnectionDetails.Controls.Add(this.lblServerName);
            this.grpConnectionDetails.Controls.Add(this.txtServerName);
            this.grpConnectionDetails.Controls.Add(this.lblConnectionName);
            this.grpConnectionDetails.Controls.Add(this.txtConnectionName);
            this.grpConnectionDetails.Location = new System.Drawing.Point(12, 45);
            this.grpConnectionDetails.Name = "grpConnectionDetails";
            this.grpConnectionDetails.Size = new System.Drawing.Size(534, 280);
            this.grpConnectionDetails.TabIndex = 3;
            this.grpConnectionDetails.TabStop = false;
            this.grpConnectionDetails.Text = "Connection Details";
            
            // lblConnectionName
            this.lblConnectionName.AutoSize = true;
            this.lblConnectionName.Location = new System.Drawing.Point(6, 25);
            this.lblConnectionName.Name = "lblConnectionName";
            this.lblConnectionName.Size = new System.Drawing.Size(92, 13);
            this.lblConnectionName.TabIndex = 0;
            this.lblConnectionName.Text = "Connection Name:";
            
            // txtConnectionName
            this.txtConnectionName.Location = new System.Drawing.Point(130, 22);
            this.txtConnectionName.Name = "txtConnectionName";
            this.txtConnectionName.Size = new System.Drawing.Size(390, 20);
            this.txtConnectionName.TabIndex = 1;
            
            // lblServerName
            this.lblServerName.AutoSize = true;
            this.lblServerName.Location = new System.Drawing.Point(6, 51);
            this.lblServerName.Name = "lblServerName";
            this.lblServerName.Size = new System.Drawing.Size(87, 13);
            this.lblServerName.TabIndex = 2;
            this.lblServerName.Text = "Server Name/IP:";
            
            // txtServerName
            this.txtServerName.Location = new System.Drawing.Point(130, 48);
            this.txtServerName.Name = "txtServerName";
            this.txtServerName.Size = new System.Drawing.Size(280, 20);
            this.txtServerName.TabIndex = 3;
            this.txtServerName.Text = "localhost";
            
            // lblPort
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(416, 51);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(29, 13);
            this.lblPort.TabIndex = 4;
            this.lblPort.Text = "Port:";
            
            // txtPort
            this.txtPort.Location = new System.Drawing.Point(451, 48);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(69, 20);
            this.txtPort.TabIndex = 5;
            this.txtPort.Text = "1433";
            
            // rbWindowsAuth
            this.rbWindowsAuth.AutoSize = true;
            this.rbWindowsAuth.Checked = true;
            this.rbWindowsAuth.Location = new System.Drawing.Point(9, 85);
            this.rbWindowsAuth.Name = "rbWindowsAuth";
            this.rbWindowsAuth.Size = new System.Drawing.Size(140, 17);
            this.rbWindowsAuth.TabIndex = 6;
            this.rbWindowsAuth.TabStop = true;
            this.rbWindowsAuth.Text = "Windows Authentication";
            this.rbWindowsAuth.UseVisualStyleBackColor = true;
            
            // rbSqlAuth
            this.rbSqlAuth.AutoSize = true;
            this.rbSqlAuth.Location = new System.Drawing.Point(160, 85);
            this.rbSqlAuth.Name = "rbSqlAuth";
            this.rbSqlAuth.Size = new System.Drawing.Size(151, 17);
            this.rbSqlAuth.TabIndex = 7;
            this.rbSqlAuth.Text = "SQL Server Authentication";
            this.rbSqlAuth.UseVisualStyleBackColor = true;
            
            // lblUsername
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(6, 118);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(58, 13);
            this.lblUsername.TabIndex = 8;
            this.lblUsername.Text = "Username:";
            
            // txtUsername
            this.txtUsername.Enabled = false;
            this.txtUsername.Location = new System.Drawing.Point(130, 115);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(390, 20);
            this.txtUsername.TabIndex = 9;
            
            // lblPassword
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(6, 144);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(56, 13);
            this.lblPassword.TabIndex = 10;
            this.lblPassword.Text = "Password:";
            
            // txtPassword
            this.txtPassword.Enabled = false;
            this.txtPassword.Location = new System.Drawing.Point(130, 141);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(390, 20);
            this.txtPassword.TabIndex = 11;
            
            // lblConnectionTimeout
            this.lblConnectionTimeout.AutoSize = true;
            this.lblConnectionTimeout.Location = new System.Drawing.Point(6, 179);
            this.lblConnectionTimeout.Name = "lblConnectionTimeout";
            this.lblConnectionTimeout.Size = new System.Drawing.Size(102, 13);
            this.lblConnectionTimeout.TabIndex = 12;
            this.lblConnectionTimeout.Text = "Connection Timeout:";
            
            // numConnectionTimeout
            this.numConnectionTimeout.Location = new System.Drawing.Point(130, 177);
            this.numConnectionTimeout.Maximum = new decimal(new int[] {300, 0, 0, 0});
            this.numConnectionTimeout.Minimum = new decimal(new int[] {5, 0, 0, 0});
            this.numConnectionTimeout.Name = "numConnectionTimeout";
            this.numConnectionTimeout.Size = new System.Drawing.Size(100, 20);
            this.numConnectionTimeout.TabIndex = 13;
            this.numConnectionTimeout.Value = new decimal(new int[] {30, 0, 0, 0});
            
            // chkTrustCertificate
            this.chkTrustCertificate.AutoSize = true;
            this.chkTrustCertificate.Location = new System.Drawing.Point(9, 215);
            this.chkTrustCertificate.Name = "chkTrustCertificate";
            this.chkTrustCertificate.Size = new System.Drawing.Size(169, 17);
            this.chkTrustCertificate.TabIndex = 14;
            this.chkTrustCertificate.Text = "Trust Server Certificate (TLS)";
            this.chkTrustCertificate.UseVisualStyleBackColor = true;
            
            // btnTestConnection
            this.btnTestConnection.Location = new System.Drawing.Point(333, 245);
            this.btnTestConnection.Name = "btnTestConnection";
            this.btnTestConnection.Size = new System.Drawing.Size(100, 23);
            this.btnTestConnection.TabIndex = 15;
            this.btnTestConnection.Text = "Test Connection";
            this.btnTestConnection.UseVisualStyleBackColor = true;
            
            // btnSaveConnection
            this.btnSaveConnection.Location = new System.Drawing.Point(439, 245);
            this.btnSaveConnection.Name = "btnSaveConnection";
            this.btnSaveConnection.Size = new System.Drawing.Size(81, 23);
            this.btnSaveConnection.TabIndex = 16;
            this.btnSaveConnection.Text = "Save";
            this.btnSaveConnection.UseVisualStyleBackColor = true;
            
            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(12, 340);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(38, 13);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "Ready";
            
            // btnConnect
            this.btnConnect.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnConnect.Location = new System.Drawing.Point(364, 365);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(90, 30);
            this.btnConnect.TabIndex = 5;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = true;
            
            // btnCancel
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(460, 365);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(86, 30);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            
            // ConnectionSettingsForm
            this.AcceptButton = this.btnConnect;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(558, 407);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnConnect);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.grpConnectionDetails);
            this.Controls.Add(this.btnDeleteConnection);
            this.Controls.Add(this.cboSavedConnections);
            this.Controls.Add(this.lblSavedConnections);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ConnectionSettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Database Connection Settings";
            this.grpConnectionDetails.ResumeLayout(false);
            this.grpConnectionDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numConnectionTimeout)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
