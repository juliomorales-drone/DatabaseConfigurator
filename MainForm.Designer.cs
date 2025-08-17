namespace DatabaseConfigurator
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabConnection;
        private System.Windows.Forms.TabPage tabCreateDatabase;
        private System.Windows.Forms.TabPage tabManageDatabase;
        private System.Windows.Forms.GroupBox grpServerConnection;
        private System.Windows.Forms.GroupBox grpDatabaseSettings;
        private System.Windows.Forms.GroupBox grpAdvancedSettings;
        private System.Windows.Forms.TextBox txtServerName;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.RadioButton rbWindowsAuth;
        private System.Windows.Forms.RadioButton rbSqlAuth;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtDatabaseName;
        private System.Windows.Forms.ComboBox cboCollation;
        private System.Windows.Forms.ComboBox cboRecoveryModel;
        private System.Windows.Forms.TextBox txtDataFilePath;
        private System.Windows.Forms.TextBox txtLogFilePath;
        private System.Windows.Forms.NumericUpDown numInitialSizeMB;
        private System.Windows.Forms.NumericUpDown numMaxSizeMB;
        private System.Windows.Forms.NumericUpDown numFileGrowthMB;
        private System.Windows.Forms.CheckBox chkAutoGrowth;
        private System.Windows.Forms.CheckBox chkAutoShrink;
        private System.Windows.Forms.CheckBox chkAutoCreateStats;
        private System.Windows.Forms.CheckBox chkAutoUpdateStats;
        private System.Windows.Forms.Button btnTestConnection;
        private System.Windows.Forms.Button btnCreateDatabase;
        private System.Windows.Forms.Button btnBrowseDataFile;
        private System.Windows.Forms.Button btnBrowseLogFile;
        private System.Windows.Forms.Button btnSaveConfig;
        private System.Windows.Forms.Button btnLoadConfig;
        private System.Windows.Forms.TextBox txtConnectionString;
        private System.Windows.Forms.RichTextBox rtbLog;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.Label lblServerName;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblDatabaseName;
        private System.Windows.Forms.Label lblCollation;
        private System.Windows.Forms.Label lblRecoveryModel;
        private System.Windows.Forms.Label lblDataFile;
        private System.Windows.Forms.Label lblLogFile;
        private System.Windows.Forms.Label lblInitialSize;
        private System.Windows.Forms.Label lblMaxSize;
        private System.Windows.Forms.Label lblFileGrowth;
        private System.Windows.Forms.Label lblConnectionString;
        private System.Windows.Forms.NumericUpDown numConnectionTimeout;
        private System.Windows.Forms.Label lblConnectionTimeout;
        private System.Windows.Forms.ComboBox cboCompatibilityLevel;
        private System.Windows.Forms.Label lblCompatibilityLevel;
        private System.Windows.Forms.Button btnConnectionSettings;
        private System.Windows.Forms.Label lblConnectionStatus;
        private System.Windows.Forms.ComboBox cboTheme;
        private System.Windows.Forms.Label lblTheme;
        
        // Manage Database Tab Controls
        private System.Windows.Forms.GroupBox grpExistingDatabases;
        private System.Windows.Forms.ListBox lstDatabases;
        private System.Windows.Forms.Button btnRefreshDatabases;
        private System.Windows.Forms.Button btnDeleteDatabase;
        private System.Windows.Forms.GroupBox grpDatabaseProperties;
        private System.Windows.Forms.PropertyGrid propertyGridDatabase;
        private System.Windows.Forms.Button btnApplyChanges;
        private System.Windows.Forms.Button btnBackupDatabase;
        private System.Windows.Forms.Button btnRestoreDatabase;
        private System.Windows.Forms.Button btnShrinkDatabase;
        private System.Windows.Forms.Label lblDatabaseInfo;
        private System.Windows.Forms.TextBox txtDatabaseInfo;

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
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabCreateDatabase = new System.Windows.Forms.TabPage();
            this.tabManageDatabase = new System.Windows.Forms.TabPage();
            this.grpServerConnection = new System.Windows.Forms.GroupBox();
            this.lblConnectionTimeout = new System.Windows.Forms.Label();
            this.numConnectionTimeout = new System.Windows.Forms.NumericUpDown();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.rbSqlAuth = new System.Windows.Forms.RadioButton();
            this.rbWindowsAuth = new System.Windows.Forms.RadioButton();
            this.lblPort = new System.Windows.Forms.Label();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.lblServerName = new System.Windows.Forms.Label();
            this.txtServerName = new System.Windows.Forms.TextBox();
            this.btnTestConnection = new System.Windows.Forms.Button();
            this.btnConnectionSettings = new System.Windows.Forms.Button();
            this.lblConnectionStatus = new System.Windows.Forms.Label();
            this.cboTheme = new System.Windows.Forms.ComboBox();
            this.lblTheme = new System.Windows.Forms.Label();
            
            this.grpDatabaseSettings = new System.Windows.Forms.GroupBox();
            this.lblCompatibilityLevel = new System.Windows.Forms.Label();
            this.cboCompatibilityLevel = new System.Windows.Forms.ComboBox();
            this.lblRecoveryModel = new System.Windows.Forms.Label();
            this.cboRecoveryModel = new System.Windows.Forms.ComboBox();
            this.lblCollation = new System.Windows.Forms.Label();
            this.cboCollation = new System.Windows.Forms.ComboBox();
            this.lblDatabaseName = new System.Windows.Forms.Label();
            this.txtDatabaseName = new System.Windows.Forms.TextBox();
            
            this.grpAdvancedSettings = new System.Windows.Forms.GroupBox();
            this.chkAutoUpdateStats = new System.Windows.Forms.CheckBox();
            this.chkAutoCreateStats = new System.Windows.Forms.CheckBox();
            this.chkAutoShrink = new System.Windows.Forms.CheckBox();
            this.chkAutoGrowth = new System.Windows.Forms.CheckBox();
            this.lblFileGrowth = new System.Windows.Forms.Label();
            this.numFileGrowthMB = new System.Windows.Forms.NumericUpDown();
            this.lblMaxSize = new System.Windows.Forms.Label();
            this.numMaxSizeMB = new System.Windows.Forms.NumericUpDown();
            this.lblInitialSize = new System.Windows.Forms.Label();
            this.numInitialSizeMB = new System.Windows.Forms.NumericUpDown();
            this.btnBrowseLogFile = new System.Windows.Forms.Button();
            this.btnBrowseDataFile = new System.Windows.Forms.Button();
            this.lblLogFile = new System.Windows.Forms.Label();
            this.txtLogFilePath = new System.Windows.Forms.TextBox();
            this.lblDataFile = new System.Windows.Forms.Label();
            this.txtDataFilePath = new System.Windows.Forms.TextBox();
            
            this.lblConnectionString = new System.Windows.Forms.Label();
            this.txtConnectionString = new System.Windows.Forms.TextBox();
            this.btnCreateDatabase = new System.Windows.Forms.Button();
            this.btnSaveConfig = new System.Windows.Forms.Button();
            this.btnLoadConfig = new System.Windows.Forms.Button();
            this.rtbLog = new System.Windows.Forms.RichTextBox();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            
            // Manage Database Tab Controls
            this.grpExistingDatabases = new System.Windows.Forms.GroupBox();
            this.lstDatabases = new System.Windows.Forms.ListBox();
            this.btnRefreshDatabases = new System.Windows.Forms.Button();
            this.btnDeleteDatabase = new System.Windows.Forms.Button();
            this.grpDatabaseProperties = new System.Windows.Forms.GroupBox();
            this.propertyGridDatabase = new System.Windows.Forms.PropertyGrid();
            this.btnApplyChanges = new System.Windows.Forms.Button();
            this.btnBackupDatabase = new System.Windows.Forms.Button();
            this.btnRestoreDatabase = new System.Windows.Forms.Button();
            this.btnShrinkDatabase = new System.Windows.Forms.Button();
            this.lblDatabaseInfo = new System.Windows.Forms.Label();
            this.txtDatabaseInfo = new System.Windows.Forms.TextBox();
            
            this.tabControl.SuspendLayout();
            this.tabCreateDatabase.SuspendLayout();
            this.tabManageDatabase.SuspendLayout();
            this.grpServerConnection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numConnectionTimeout)).BeginInit();
            this.grpDatabaseSettings.SuspendLayout();
            this.grpAdvancedSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numFileGrowthMB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxSizeMB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInitialSizeMB)).BeginInit();
            this.statusStrip.SuspendLayout();
            this.grpExistingDatabases.SuspendLayout();
            this.grpDatabaseProperties.SuspendLayout();
            this.SuspendLayout();
            
            // Initialize tab controls
            InitializeManageTabControls();
            
            // grpServerConnection
            this.grpServerConnection.Controls.Add(this.lblConnectionStatus);
            this.grpServerConnection.Controls.Add(this.btnConnectionSettings);
            this.grpServerConnection.Controls.Add(this.lblConnectionTimeout);
            this.grpServerConnection.Controls.Add(this.numConnectionTimeout);
            this.grpServerConnection.Controls.Add(this.lblPassword);
            this.grpServerConnection.Controls.Add(this.lblUsername);
            this.grpServerConnection.Controls.Add(this.txtPassword);
            this.grpServerConnection.Controls.Add(this.txtUsername);
            this.grpServerConnection.Controls.Add(this.rbSqlAuth);
            this.grpServerConnection.Controls.Add(this.rbWindowsAuth);
            this.grpServerConnection.Controls.Add(this.lblPort);
            this.grpServerConnection.Controls.Add(this.txtPort);
            this.grpServerConnection.Controls.Add(this.lblServerName);
            this.grpServerConnection.Controls.Add(this.txtServerName);
            this.grpServerConnection.Controls.Add(this.btnTestConnection);
            this.grpServerConnection.Location = new System.Drawing.Point(12, 12);
            this.grpServerConnection.Name = "grpServerConnection";
            this.grpServerConnection.Size = new System.Drawing.Size(400, 250);
            this.grpServerConnection.TabIndex = 0;
            this.grpServerConnection.TabStop = false;
            this.grpServerConnection.Text = "Server Connection";
            
            // lblServerName
            this.lblServerName.AutoSize = true;
            this.lblServerName.Location = new System.Drawing.Point(6, 25);
            this.lblServerName.Name = "lblServerName";
            this.lblServerName.Size = new System.Drawing.Size(120, 13);
            this.lblServerName.TabIndex = 0;
            this.lblServerName.Text = "Server Name/IP:";
            
            // txtServerName
            this.txtServerName.Location = new System.Drawing.Point(130, 22);
            this.txtServerName.Name = "txtServerName";
            this.txtServerName.Size = new System.Drawing.Size(250, 20);
            this.txtServerName.TabIndex = 1;
            this.txtServerName.Text = "localhost";
            
            // lblPort
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(6, 51);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(29, 13);
            this.lblPort.TabIndex = 2;
            this.lblPort.Text = "Port:";
            
            // txtPort
            this.txtPort.Location = new System.Drawing.Point(130, 48);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(100, 20);
            this.txtPort.TabIndex = 3;
            this.txtPort.Text = "1433";
            
            // rbWindowsAuth
            this.rbWindowsAuth.AutoSize = true;
            this.rbWindowsAuth.Checked = true;
            this.rbWindowsAuth.Location = new System.Drawing.Point(9, 80);
            this.rbWindowsAuth.Name = "rbWindowsAuth";
            this.rbWindowsAuth.Size = new System.Drawing.Size(140, 17);
            this.rbWindowsAuth.TabIndex = 4;
            this.rbWindowsAuth.TabStop = true;
            this.rbWindowsAuth.Text = "Windows Authentication";
            this.rbWindowsAuth.UseVisualStyleBackColor = true;
            
            // rbSqlAuth
            this.rbSqlAuth.AutoSize = true;
            this.rbSqlAuth.Location = new System.Drawing.Point(9, 103);
            this.rbSqlAuth.Name = "rbSqlAuth";
            this.rbSqlAuth.Size = new System.Drawing.Size(151, 17);
            this.rbSqlAuth.TabIndex = 5;
            this.rbSqlAuth.Text = "SQL Server Authentication";
            this.rbSqlAuth.UseVisualStyleBackColor = true;
            
            // lblUsername
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(6, 129);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(58, 13);
            this.lblUsername.TabIndex = 6;
            this.lblUsername.Text = "Username:";
            
            // txtUsername
            this.txtUsername.Enabled = false;
            this.txtUsername.Location = new System.Drawing.Point(130, 126);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(250, 20);
            this.txtUsername.TabIndex = 7;
            
            // lblPassword
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(6, 155);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(56, 13);
            this.lblPassword.TabIndex = 8;
            this.lblPassword.Text = "Password:";
            
            // txtPassword
            this.txtPassword.Enabled = false;
            this.txtPassword.Location = new System.Drawing.Point(130, 152);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(250, 20);
            this.txtPassword.TabIndex = 9;
            
            // lblConnectionTimeout
            this.lblConnectionTimeout.AutoSize = true;
            this.lblConnectionTimeout.Location = new System.Drawing.Point(6, 181);
            this.lblConnectionTimeout.Name = "lblConnectionTimeout";
            this.lblConnectionTimeout.Size = new System.Drawing.Size(102, 13);
            this.lblConnectionTimeout.TabIndex = 10;
            this.lblConnectionTimeout.Text = "Connection Timeout:";
            
            // numConnectionTimeout
            this.numConnectionTimeout.Location = new System.Drawing.Point(130, 179);
            this.numConnectionTimeout.Maximum = new decimal(new int[] {300, 0, 0, 0});
            this.numConnectionTimeout.Minimum = new decimal(new int[] {5, 0, 0, 0});
            this.numConnectionTimeout.Name = "numConnectionTimeout";
            this.numConnectionTimeout.Size = new System.Drawing.Size(100, 20);
            this.numConnectionTimeout.TabIndex = 11;
            this.numConnectionTimeout.Value = new decimal(new int[] {30, 0, 0, 0});
            
            // btnTestConnection
            this.btnTestConnection.Location = new System.Drawing.Point(280, 210);
            this.btnTestConnection.Name = "btnTestConnection";
            this.btnTestConnection.Size = new System.Drawing.Size(100, 23);
            this.btnTestConnection.TabIndex = 12;
            this.btnTestConnection.Text = "Test Connection";
            this.btnTestConnection.UseVisualStyleBackColor = true;
            
            // btnConnectionSettings
            this.btnConnectionSettings.Location = new System.Drawing.Point(9, 210);
            this.btnConnectionSettings.Name = "btnConnectionSettings";
            this.btnConnectionSettings.Size = new System.Drawing.Size(120, 23);
            this.btnConnectionSettings.TabIndex = 13;
            this.btnConnectionSettings.Text = "Connection Settings";
            this.btnConnectionSettings.UseVisualStyleBackColor = true;
            
            // lblConnectionStatus
            this.lblConnectionStatus.AutoSize = true;
            this.lblConnectionStatus.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblConnectionStatus.Location = new System.Drawing.Point(135, 215);
            this.lblConnectionStatus.Name = "lblConnectionStatus";
            this.lblConnectionStatus.Size = new System.Drawing.Size(109, 13);
            this.lblConnectionStatus.TabIndex = 14;
            this.lblConnectionStatus.Text = "No connection selected";
            
            // grpDatabaseSettings
            this.grpDatabaseSettings.Controls.Add(this.lblCompatibilityLevel);
            this.grpDatabaseSettings.Controls.Add(this.cboCompatibilityLevel);
            this.grpDatabaseSettings.Controls.Add(this.lblRecoveryModel);
            this.grpDatabaseSettings.Controls.Add(this.cboRecoveryModel);
            this.grpDatabaseSettings.Controls.Add(this.lblCollation);
            this.grpDatabaseSettings.Controls.Add(this.cboCollation);
            this.grpDatabaseSettings.Controls.Add(this.lblDatabaseName);
            this.grpDatabaseSettings.Controls.Add(this.txtDatabaseName);
            this.grpDatabaseSettings.Location = new System.Drawing.Point(418, 12);
            this.grpDatabaseSettings.Name = "grpDatabaseSettings";
            this.grpDatabaseSettings.Size = new System.Drawing.Size(400, 160);
            this.grpDatabaseSettings.TabIndex = 1;
            this.grpDatabaseSettings.TabStop = false;
            this.grpDatabaseSettings.Text = "Database Settings";
            
            // lblDatabaseName
            this.lblDatabaseName.AutoSize = true;
            this.lblDatabaseName.Location = new System.Drawing.Point(6, 25);
            this.lblDatabaseName.Name = "lblDatabaseName";
            this.lblDatabaseName.Size = new System.Drawing.Size(87, 13);
            this.lblDatabaseName.TabIndex = 0;
            this.lblDatabaseName.Text = "Database Name:";
            
            // txtDatabaseName
            this.txtDatabaseName.Location = new System.Drawing.Point(130, 22);
            this.txtDatabaseName.Name = "txtDatabaseName";
            this.txtDatabaseName.Size = new System.Drawing.Size(250, 20);
            this.txtDatabaseName.TabIndex = 1;
            
            // lblCollation
            this.lblCollation.AutoSize = true;
            this.lblCollation.Location = new System.Drawing.Point(6, 51);
            this.lblCollation.Name = "lblCollation";
            this.lblCollation.Size = new System.Drawing.Size(50, 13);
            this.lblCollation.TabIndex = 2;
            this.lblCollation.Text = "Collation:";
            
            // cboCollation
            this.cboCollation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCollation.FormattingEnabled = true;
            this.cboCollation.Items.AddRange(new object[] {
            "SQL_Latin1_General_CP1_CI_AS",
            "Latin1_General_CI_AS",
            "Latin1_General_CS_AS",
            "SQL_Latin1_General_CP1_CS_AS",
            "Latin1_General_BIN",
            "Latin1_General_BIN2"});
            this.cboCollation.Location = new System.Drawing.Point(130, 48);
            this.cboCollation.Name = "cboCollation";
            this.cboCollation.Size = new System.Drawing.Size(250, 21);
            this.cboCollation.TabIndex = 3;
            
            // lblRecoveryModel
            this.lblRecoveryModel.AutoSize = true;
            this.lblRecoveryModel.Location = new System.Drawing.Point(6, 78);
            this.lblRecoveryModel.Name = "lblRecoveryModel";
            this.lblRecoveryModel.Size = new System.Drawing.Size(87, 13);
            this.lblRecoveryModel.TabIndex = 4;
            this.lblRecoveryModel.Text = "Recovery Model:";
            
            // cboRecoveryModel
            this.cboRecoveryModel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRecoveryModel.FormattingEnabled = true;
            this.cboRecoveryModel.Items.AddRange(new object[] {
            "FULL",
            "SIMPLE",
            "BULK_LOGGED"});
            this.cboRecoveryModel.Location = new System.Drawing.Point(130, 75);
            this.cboRecoveryModel.Name = "cboRecoveryModel";
            this.cboRecoveryModel.Size = new System.Drawing.Size(250, 21);
            this.cboRecoveryModel.TabIndex = 5;
            
            // lblCompatibilityLevel
            this.lblCompatibilityLevel.AutoSize = true;
            this.lblCompatibilityLevel.Location = new System.Drawing.Point(6, 105);
            this.lblCompatibilityLevel.Name = "lblCompatibilityLevel";
            this.lblCompatibilityLevel.Size = new System.Drawing.Size(98, 13);
            this.lblCompatibilityLevel.TabIndex = 6;
            this.lblCompatibilityLevel.Text = "Compatibility Level:";
            
            // cboCompatibilityLevel
            this.cboCompatibilityLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCompatibilityLevel.FormattingEnabled = true;
            this.cboCompatibilityLevel.Items.AddRange(new object[] {
            "SQL Server 2022 (160)",
            "SQL Server 2019 (150)",
            "SQL Server 2017 (140)",
            "SQL Server 2016 (130)",
            "SQL Server 2014 (120)",
            "SQL Server 2012 (110)"});
            this.cboCompatibilityLevel.Location = new System.Drawing.Point(130, 102);
            this.cboCompatibilityLevel.Name = "cboCompatibilityLevel";
            this.cboCompatibilityLevel.Size = new System.Drawing.Size(250, 21);
            this.cboCompatibilityLevel.TabIndex = 7;
            
            // grpAdvancedSettings
            this.grpAdvancedSettings.Controls.Add(this.chkAutoUpdateStats);
            this.grpAdvancedSettings.Controls.Add(this.chkAutoCreateStats);
            this.grpAdvancedSettings.Controls.Add(this.chkAutoShrink);
            this.grpAdvancedSettings.Controls.Add(this.chkAutoGrowth);
            this.grpAdvancedSettings.Controls.Add(this.lblFileGrowth);
            this.grpAdvancedSettings.Controls.Add(this.numFileGrowthMB);
            this.grpAdvancedSettings.Controls.Add(this.lblMaxSize);
            this.grpAdvancedSettings.Controls.Add(this.numMaxSizeMB);
            this.grpAdvancedSettings.Controls.Add(this.lblInitialSize);
            this.grpAdvancedSettings.Controls.Add(this.numInitialSizeMB);
            this.grpAdvancedSettings.Controls.Add(this.btnBrowseLogFile);
            this.grpAdvancedSettings.Controls.Add(this.btnBrowseDataFile);
            this.grpAdvancedSettings.Controls.Add(this.lblLogFile);
            this.grpAdvancedSettings.Controls.Add(this.txtLogFilePath);
            this.grpAdvancedSettings.Controls.Add(this.lblDataFile);
            this.grpAdvancedSettings.Controls.Add(this.txtDataFilePath);
            this.grpAdvancedSettings.Location = new System.Drawing.Point(12, 268);
            this.grpAdvancedSettings.Name = "grpAdvancedSettings";
            this.grpAdvancedSettings.Size = new System.Drawing.Size(806, 200);
            this.grpAdvancedSettings.TabIndex = 2;
            this.grpAdvancedSettings.TabStop = false;
            this.grpAdvancedSettings.Text = "Advanced Settings";
            
            // lblDataFile
            this.lblDataFile.AutoSize = true;
            this.lblDataFile.Location = new System.Drawing.Point(6, 25);
            this.lblDataFile.Name = "lblDataFile";
            this.lblDataFile.Size = new System.Drawing.Size(75, 13);
            this.lblDataFile.TabIndex = 0;
            this.lblDataFile.Text = "Data File Path:";
            
            // txtDataFilePath
            this.txtDataFilePath.Location = new System.Drawing.Point(130, 22);
            this.txtDataFilePath.Name = "txtDataFilePath";
            this.txtDataFilePath.Size = new System.Drawing.Size(550, 20);
            this.txtDataFilePath.TabIndex = 1;
            
            // btnBrowseDataFile
            this.btnBrowseDataFile.Location = new System.Drawing.Point(686, 20);
            this.btnBrowseDataFile.Name = "btnBrowseDataFile";
            this.btnBrowseDataFile.Size = new System.Drawing.Size(75, 23);
            this.btnBrowseDataFile.TabIndex = 2;
            this.btnBrowseDataFile.Text = "Browse...";
            this.btnBrowseDataFile.UseVisualStyleBackColor = true;
            
            // lblLogFile
            this.lblLogFile.AutoSize = true;
            this.lblLogFile.Location = new System.Drawing.Point(6, 51);
            this.lblLogFile.Name = "lblLogFile";
            this.lblLogFile.Size = new System.Drawing.Size(72, 13);
            this.lblLogFile.TabIndex = 3;
            this.lblLogFile.Text = "Log File Path:";
            
            // txtLogFilePath
            this.txtLogFilePath.Location = new System.Drawing.Point(130, 48);
            this.txtLogFilePath.Name = "txtLogFilePath";
            this.txtLogFilePath.Size = new System.Drawing.Size(550, 20);
            this.txtLogFilePath.TabIndex = 4;
            
            // btnBrowseLogFile
            this.btnBrowseLogFile.Location = new System.Drawing.Point(686, 46);
            this.btnBrowseLogFile.Name = "btnBrowseLogFile";
            this.btnBrowseLogFile.Size = new System.Drawing.Size(75, 23);
            this.btnBrowseLogFile.TabIndex = 5;
            this.btnBrowseLogFile.Text = "Browse...";
            this.btnBrowseLogFile.UseVisualStyleBackColor = true;
            
            // lblInitialSize
            this.lblInitialSize.AutoSize = true;
            this.lblInitialSize.Location = new System.Drawing.Point(6, 80);
            this.lblInitialSize.Name = "lblInitialSize";
            this.lblInitialSize.Size = new System.Drawing.Size(84, 13);
            this.lblInitialSize.TabIndex = 6;
            this.lblInitialSize.Text = "Initial Size (MB):";
            
            // numInitialSizeMB
            this.numInitialSizeMB.Location = new System.Drawing.Point(130, 78);
            this.numInitialSizeMB.Maximum = new decimal(new int[] {1000000, 0, 0, 0});
            this.numInitialSizeMB.Minimum = new decimal(new int[] {8, 0, 0, 0});
            this.numInitialSizeMB.Name = "numInitialSizeMB";
            this.numInitialSizeMB.Size = new System.Drawing.Size(100, 20);
            this.numInitialSizeMB.TabIndex = 7;
            this.numInitialSizeMB.Value = new decimal(new int[] {100, 0, 0, 0});
            
            // lblMaxSize
            this.lblMaxSize.AutoSize = true;
            this.lblMaxSize.Location = new System.Drawing.Point(250, 80);
            this.lblMaxSize.Name = "lblMaxSize";
            this.lblMaxSize.Size = new System.Drawing.Size(79, 13);
            this.lblMaxSize.TabIndex = 8;
            this.lblMaxSize.Text = "Max Size (MB):";
            
            // numMaxSizeMB
            this.numMaxSizeMB.Location = new System.Drawing.Point(335, 78);
            this.numMaxSizeMB.Maximum = new decimal(new int[] {2147483647, 0, 0, 0});
            this.numMaxSizeMB.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numMaxSizeMB.Name = "numMaxSizeMB";
            this.numMaxSizeMB.Size = new System.Drawing.Size(100, 20);
            this.numMaxSizeMB.TabIndex = 9;
            this.numMaxSizeMB.Value = new decimal(new int[] {0, 0, 0, 0});
            
            // lblFileGrowth
            this.lblFileGrowth.AutoSize = true;
            this.lblFileGrowth.Location = new System.Drawing.Point(455, 80);
            this.lblFileGrowth.Name = "lblFileGrowth";
            this.lblFileGrowth.Size = new System.Drawing.Size(89, 13);
            this.lblFileGrowth.TabIndex = 10;
            this.lblFileGrowth.Text = "File Growth (MB):";
            
            // numFileGrowthMB
            this.numFileGrowthMB.Location = new System.Drawing.Point(550, 78);
            this.numFileGrowthMB.Maximum = new decimal(new int[] {10000, 0, 0, 0});
            this.numFileGrowthMB.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.numFileGrowthMB.Name = "numFileGrowthMB";
            this.numFileGrowthMB.Size = new System.Drawing.Size(100, 20);
            this.numFileGrowthMB.TabIndex = 11;
            this.numFileGrowthMB.Value = new decimal(new int[] {64, 0, 0, 0});
            
            // chkAutoGrowth
            this.chkAutoGrowth.AutoSize = true;
            this.chkAutoGrowth.Checked = true;
            this.chkAutoGrowth.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAutoGrowth.Location = new System.Drawing.Point(9, 120);
            this.chkAutoGrowth.Name = "chkAutoGrowth";
            this.chkAutoGrowth.Size = new System.Drawing.Size(85, 17);
            this.chkAutoGrowth.TabIndex = 12;
            this.chkAutoGrowth.Text = "Auto Growth";
            this.chkAutoGrowth.UseVisualStyleBackColor = true;
            
            // chkAutoShrink
            this.chkAutoShrink.AutoSize = true;
            this.chkAutoShrink.Location = new System.Drawing.Point(130, 120);
            this.chkAutoShrink.Name = "chkAutoShrink";
            this.chkAutoShrink.Size = new System.Drawing.Size(82, 17);
            this.chkAutoShrink.TabIndex = 13;
            this.chkAutoShrink.Text = "Auto Shrink";
            this.chkAutoShrink.UseVisualStyleBackColor = true;
            
            // chkAutoCreateStats
            this.chkAutoCreateStats.AutoSize = true;
            this.chkAutoCreateStats.Checked = true;
            this.chkAutoCreateStats.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAutoCreateStats.Location = new System.Drawing.Point(9, 150);
            this.chkAutoCreateStats.Name = "chkAutoCreateStats";
            this.chkAutoCreateStats.Size = new System.Drawing.Size(139, 17);
            this.chkAutoCreateStats.TabIndex = 14;
            this.chkAutoCreateStats.Text = "Auto Create Statistics";
            this.chkAutoCreateStats.UseVisualStyleBackColor = true;
            
            // chkAutoUpdateStats
            this.chkAutoUpdateStats.AutoSize = true;
            this.chkAutoUpdateStats.Checked = true;
            this.chkAutoUpdateStats.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAutoUpdateStats.Location = new System.Drawing.Point(160, 150);
            this.chkAutoUpdateStats.Name = "chkAutoUpdateStats";
            this.chkAutoUpdateStats.Size = new System.Drawing.Size(141, 17);
            this.chkAutoUpdateStats.TabIndex = 15;
            this.chkAutoUpdateStats.Text = "Auto Update Statistics";
            this.chkAutoUpdateStats.UseVisualStyleBackColor = true;
            
            // lblConnectionString
            this.lblConnectionString.AutoSize = true;
            this.lblConnectionString.Location = new System.Drawing.Point(418, 180);
            this.lblConnectionString.Name = "lblConnectionString";
            this.lblConnectionString.Size = new System.Drawing.Size(94, 13);
            this.lblConnectionString.TabIndex = 3;
            this.lblConnectionString.Text = "Connection String:";
            
            // txtConnectionString
            this.txtConnectionString.Location = new System.Drawing.Point(418, 196);
            this.txtConnectionString.Multiline = true;
            this.txtConnectionString.Name = "txtConnectionString";
            this.txtConnectionString.ReadOnly = true;
            this.txtConnectionString.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtConnectionString.Size = new System.Drawing.Size(400, 66);
            this.txtConnectionString.TabIndex = 4;
            
            // lblTheme
            this.lblTheme.AutoSize = true;
            this.lblTheme.Location = new System.Drawing.Point(12, 480);
            this.lblTheme.Name = "lblTheme";
            this.lblTheme.Size = new System.Drawing.Size(43, 13);
            this.lblTheme.TabIndex = 15;
            this.lblTheme.Text = "Theme:";
            
            // cboTheme
            this.cboTheme.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTheme.FormattingEnabled = true;
            this.cboTheme.Items.AddRange(new object[] {
            "Light",
            "Dark",
            "Blue"});
            this.cboTheme.Location = new System.Drawing.Point(61, 477);
            this.cboTheme.Name = "cboTheme";
            this.cboTheme.Size = new System.Drawing.Size(100, 21);
            this.cboTheme.TabIndex = 16;
            
            // btnCreateDatabase
            this.btnCreateDatabase.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnCreateDatabase.Location = new System.Drawing.Point(668, 474);
            this.btnCreateDatabase.Name = "btnCreateDatabase";
            this.btnCreateDatabase.Size = new System.Drawing.Size(150, 35);
            this.btnCreateDatabase.TabIndex = 5;
            this.btnCreateDatabase.Text = "Create Database";
            this.btnCreateDatabase.UseVisualStyleBackColor = true;
            
            // btnSaveConfig
            this.btnSaveConfig.Location = new System.Drawing.Point(506, 474);
            this.btnSaveConfig.Name = "btnSaveConfig";
            this.btnSaveConfig.Size = new System.Drawing.Size(75, 35);
            this.btnSaveConfig.TabIndex = 6;
            this.btnSaveConfig.Text = "Save Config";
            this.btnSaveConfig.UseVisualStyleBackColor = true;
            
            // btnLoadConfig
            this.btnLoadConfig.Location = new System.Drawing.Point(587, 474);
            this.btnLoadConfig.Name = "btnLoadConfig";
            this.btnLoadConfig.Size = new System.Drawing.Size(75, 35);
            this.btnLoadConfig.TabIndex = 7;
            this.btnLoadConfig.Text = "Load Config";
            this.btnLoadConfig.UseVisualStyleBackColor = true;
            
            // rtbLog
            this.rtbLog.Location = new System.Drawing.Point(12, 515);
            this.rtbLog.Name = "rtbLog";
            this.rtbLog.ReadOnly = true;
            this.rtbLog.Size = new System.Drawing.Size(806, 150);
            this.rtbLog.TabIndex = 8;
            this.rtbLog.Text = "";
            
            // progressBar
            this.progressBar.Location = new System.Drawing.Point(12, 671);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(806, 23);
            this.progressBar.TabIndex = 9;
            
            // statusStrip
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 697);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(830, 22);
            this.statusStrip.TabIndex = 10;
            this.statusStrip.Text = "statusStrip1";
            
            // statusLabel
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(39, 17);
            this.statusLabel.Text = "Ready";
            
            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(830, 719);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.rtbLog);
            this.Controls.Add(this.cboTheme);
            this.Controls.Add(this.lblTheme);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SQL Server Database Configurator";
            this.tabControl.ResumeLayout(false);
            this.tabCreateDatabase.ResumeLayout(false);
            this.tabManageDatabase.ResumeLayout(false);
            this.grpServerConnection.ResumeLayout(false);
            this.grpServerConnection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numConnectionTimeout)).EndInit();
            this.grpDatabaseSettings.ResumeLayout(false);
            this.grpDatabaseSettings.PerformLayout();
            this.grpAdvancedSettings.ResumeLayout(false);
            this.grpAdvancedSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numFileGrowthMB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxSizeMB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInitialSizeMB)).EndInit();
            this.grpExistingDatabases.ResumeLayout(false);
            this.grpDatabaseProperties.ResumeLayout(false);
            this.grpDatabaseProperties.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
