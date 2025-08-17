using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Text;
using System.Xml.Serialization;
using System.Threading.Tasks;

namespace DatabaseConfigurator
{
    public partial class MainForm : Form
    {
        private ConnectionInfo? currentConnection;
        private string currentTheme = "Light";
        private Font standardFont = new Font("Segoe UI", 10F, FontStyle.Regular);
        private Font headerFont = new Font("Segoe UI", 11F, FontStyle.Bold);
        private Font buttonFont = new Font("Segoe UI", 10F, FontStyle.Regular);
        
        public MainForm()
        {
            InitializeComponent();
            InitializeDefaults();
            InitializeEventHandlers();
            ApplyFonts();
            this.Load += MainForm_Load;
        }
        
        private void ApplyFonts()
        {
            // Apply fonts to all controls
            this.Font = standardFont;
            
            // Apply header font to group boxes
            grpServerConnection.Font = headerFont;
            grpDatabaseSettings.Font = headerFont;
            grpAdvancedSettings.Font = headerFont;
            
            // Apply standard font to controls inside group boxes
            foreach (Control grp in new[] { grpServerConnection, grpDatabaseSettings, grpAdvancedSettings })
            {
                foreach (Control ctrl in grp.Controls)
                {
                    if (ctrl is Label || ctrl is TextBox || ctrl is ComboBox || 
                        ctrl is RadioButton || ctrl is CheckBox || ctrl is NumericUpDown)
                    {
                        ctrl.Font = standardFont;
                    }
                    else if (ctrl is Button)
                    {
                        ctrl.Font = buttonFont;
                    }
                }
            }
            
            // Apply button font to main buttons
            btnCreateDatabase.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSaveConfig.Font = buttonFont;
            btnLoadConfig.Font = buttonFont;
            
            // Apply font to log
            rtbLog.Font = new Font("Consolas", 9F, FontStyle.Regular);
        }
        
        private void ApplyTheme(string themeName)
        {
            currentTheme = themeName;
            Color backColor, foreColor, controlBackColor, buttonBackColor, buttonForeColor;
            
            switch (themeName)
            {
                case "Dark":
                    backColor = Color.FromArgb(30, 30, 30);
                    foreColor = Color.FromArgb(220, 220, 220);
                    controlBackColor = Color.FromArgb(45, 45, 45);
                    buttonBackColor = Color.FromArgb(60, 60, 60);
                    buttonForeColor = Color.White;
                    break;
                    
                case "Blue":
                    backColor = Color.FromArgb(240, 244, 248);
                    foreColor = Color.FromArgb(30, 57, 91);
                    controlBackColor = Color.FromArgb(250, 251, 252);
                    buttonBackColor = Color.FromArgb(51, 122, 183);
                    buttonForeColor = Color.White;
                    break;
                    
                default: // Light theme
                    backColor = SystemColors.Control;
                    foreColor = SystemColors.ControlText;
                    controlBackColor = SystemColors.Window;
                    buttonBackColor = SystemColors.Control;
                    buttonForeColor = SystemColors.ControlText;
                    break;
            }
            
            // Apply theme to form
            this.BackColor = backColor;
            this.ForeColor = foreColor;
            
            // Apply theme to all controls
            ApplyThemeToControls(this.Controls, backColor, foreColor, controlBackColor, buttonBackColor, buttonForeColor);
        }
        
        private void ApplyThemeToControls(Control.ControlCollection controls, Color backColor, Color foreColor, 
            Color controlBackColor, Color buttonBackColor, Color buttonForeColor)
        {
            foreach (Control control in controls)
            {
                if (control is GroupBox || control is TabControl || control is TabPage)
                {
                    control.BackColor = backColor;
                    control.ForeColor = foreColor;
                    ApplyThemeToControls(control.Controls, backColor, foreColor, controlBackColor, buttonBackColor, buttonForeColor);
                }
                else if (control is Button)
                {
                    control.BackColor = buttonBackColor;
                    control.ForeColor = buttonForeColor;
                    if (control is Button btn)
                    {
                        btn.FlatStyle = currentTheme == "Dark" ? FlatStyle.Flat : FlatStyle.Standard;
                        if (currentTheme == "Dark")
                        {
                            btn.FlatAppearance.BorderColor = Color.FromArgb(100, 100, 100);
                        }
                    }
                }
                else if (control is TextBox || control is ComboBox || control is NumericUpDown || control is ListBox)
                {
                    control.BackColor = controlBackColor;
                    control.ForeColor = foreColor;
                }
                else if (control is Label || control is RadioButton || control is CheckBox)
                {
                    control.BackColor = backColor;
                    control.ForeColor = foreColor;
                }
                else if (control is RichTextBox rtb)
                {
                    rtb.BackColor = controlBackColor;
                    rtb.ForeColor = foreColor;
                }
                else if (control is ProgressBar)
                {
                    // Progress bar keeps default appearance
                }
                else if (control is StatusStrip)
                {
                    control.BackColor = backColor;
                    control.ForeColor = foreColor;
                }
                
                if (control.Controls.Count > 0)
                {
                    ApplyThemeToControls(control.Controls, backColor, foreColor, controlBackColor, buttonBackColor, buttonForeColor);
                }
            }
        }
        
        private void MainForm_Load(object? sender, EventArgs e)
        {
            LogMessage("Application initialized. Ready to configure database.", Color.Green);
            UpdateConnectionStatus();
        }

        private void InitializeEventHandlers()
        {
            btnConnectionSettings.Click += BtnConnectionSettings_Click;
            btnCreateDatabase.Click += BtnCreateDatabase_Click;
            btnBrowseDataFile.Click += BtnBrowseDataFile_Click;
            btnBrowseLogFile.Click += BtnBrowseLogFile_Click;
            btnSaveConfig.Click += BtnSaveConfig_Click;
            btnLoadConfig.Click += BtnLoadConfig_Click;
            chkAutoGrowth.CheckedChanged += ChkAutoGrowth_CheckedChanged;
            cboTheme.SelectedIndexChanged += CboTheme_SelectedIndexChanged;
        }
        
        private void CboTheme_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cboTheme.SelectedItem != null)
            {
                string theme = cboTheme.SelectedItem.ToString() ?? "Light";
                ApplyTheme(theme);
            }
        }

        private void InitializeDefaults()
        {
            cboCollation.SelectedIndex = 0;
            cboRecoveryModel.SelectedIndex = 1; // SIMPLE
            cboCompatibilityLevel.SelectedIndex = 1; // SQL Server 2019
            cboTheme.SelectedIndex = 0; // Light theme
        }
        
        private void BtnConnectionSettings_Click(object? sender, EventArgs e)
        {
            using (var settingsForm = new ConnectionSettingsForm())
            {
                if (settingsForm.ShowDialog() == DialogResult.OK && settingsForm.SelectedConnection != null)
                {
                    currentConnection = settingsForm.SelectedConnection;
                    UpdateConnectionStatus();
                    LogMessage($"Connected to: {currentConnection.ServerName}", Color.Green);
                }
            }
        }
        
        private void UpdateConnectionStatus()
        {
            if (currentConnection == null)
            {
                lblConnectionStatus.Text = "Not connected. Click 'Connection Settings' to connect.";
                lblConnectionStatus.ForeColor = Color.Red;
                btnCreateDatabase.Enabled = false;
                btnRefreshDatabases.Enabled = false;
                txtConnectionString.Text = string.Empty;
            }
            else
            {
                lblConnectionStatus.Text = $"Connected to: {currentConnection.Name}";
                lblConnectionStatus.ForeColor = Color.Green;
                btnCreateDatabase.Enabled = true;
                btnRefreshDatabases.Enabled = true;
                
                // Display masked connection string
                string maskedConnectionString = GetMaskedConnectionString(currentConnection.GetConnectionString());
                txtConnectionString.Text = maskedConnectionString;
            }
        }
        
        private string GetMaskedConnectionString(string connectionString)
        {
            try
            {
                var builder = new SqlConnectionStringBuilder(connectionString);
                var maskedBuilder = new SqlConnectionStringBuilder
                {
                    DataSource = builder.DataSource,
                    InitialCatalog = builder.InitialCatalog,
                    IntegratedSecurity = builder.IntegratedSecurity,
                    ConnectTimeout = builder.ConnectTimeout,
                    ApplicationName = builder.ApplicationName,
                    Encrypt = builder.Encrypt,
                    TrustServerCertificate = builder.TrustServerCertificate
                };
                
                if (!builder.IntegratedSecurity && !string.IsNullOrEmpty(builder.UserID))
                {
                    maskedBuilder.UserID = builder.UserID;
                    maskedBuilder.Password = "********"; // Mask the password
                }
                
                return maskedBuilder.ConnectionString;
            }
            catch
            {
                // If parsing fails, return the original but try to mask password
                return System.Text.RegularExpressions.Regex.Replace(
                    connectionString, 
                    @"(Password|Pwd)\s*=\s*[^;]+", 
                    "Password=********", 
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            }
        }

        private void AuthMode_CheckedChanged(object? sender, EventArgs e)
        {
            bool sqlAuth = rbSqlAuth.Checked;
            txtUsername.Enabled = sqlAuth;
            txtPassword.Enabled = sqlAuth;
            UpdateConnectionString();
        }

        private void ConnectionInfo_Changed(object? sender, EventArgs e)
        {
            UpdateConnectionString();
        }

        private void ChkAutoGrowth_CheckedChanged(object? sender, EventArgs e)
        {
            numFileGrowthMB.Enabled = chkAutoGrowth.Checked;
        }

        private void UpdateConnectionString()
        {
            try
            {
                string server = string.IsNullOrWhiteSpace(txtPort.Text) || txtPort.Text == "1433"
                    ? txtServerName.Text
                    : $"{txtServerName.Text},{txtPort.Text}";

                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder
                {
                    DataSource = server,
                    IntegratedSecurity = rbWindowsAuth.Checked,
                    ConnectTimeout = (int)numConnectionTimeout.Value
                };

                if (rbSqlAuth.Checked)
                {
                    builder.UserID = txtUsername.Text;
                    builder.Password = txtPassword.Text;
                }

                if (!string.IsNullOrWhiteSpace(txtDatabaseName.Text))
                {
                    builder.InitialCatalog = txtDatabaseName.Text;
                }

                txtConnectionString.Text = builder.ConnectionString;
            }
            catch (Exception ex)
            {
                txtConnectionString.Text = $"Error building connection string: {ex.Message}";
            }
        }

        private async void BtnTestConnection_Click(object? sender, EventArgs e)
        {
            btnTestConnection.Enabled = false;
            progressBar.Style = ProgressBarStyle.Marquee;
            statusLabel.Text = "Testing connection...";

            try
            {
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(txtConnectionString.Text);
                builder.InitialCatalog = "master"; // Connect to master for testing

                await Task.Run(() =>
                {
                    using (SqlConnection conn = new SqlConnection(builder.ConnectionString))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand("SELECT @@VERSION", conn))
                        {
                            string? version = cmd.ExecuteScalar()?.ToString();
                            this.Invoke(new Action(() =>
                            {
                                LogMessage($"Connection successful! Server version: {version?.Split('\n')[0]}", Color.Green);
                            }));
                        }
                    }
                });

                statusLabel.Text = "Connection test successful";
            }
            catch (Exception ex)
            {
                LogMessage($"Connection failed: {ex.Message}", Color.Red);
                statusLabel.Text = "Connection test failed";
            }
            finally
            {
                btnTestConnection.Enabled = true;
                progressBar.Style = ProgressBarStyle.Continuous;
                progressBar.Value = 0;
            }
        }

        private async void BtnCreateDatabase_Click(object? sender, EventArgs e)
        {
            if (currentConnection == null)
            {
                MessageBox.Show("Please connect to a server first.", "Not Connected", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            if (string.IsNullOrWhiteSpace(txtDatabaseName.Text))
            {
                MessageBox.Show("Please enter a database name.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Are you sure you want to create database '{txtDatabaseName.Text}'?", 
                "Confirm Database Creation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            btnCreateDatabase.Enabled = false;
            progressBar.Value = 0;
            progressBar.Maximum = 100;
            statusLabel.Text = "Creating database...";

            try
            {
                await CreateDatabase();
                MessageBox.Show($"Database '{txtDatabaseName.Text}' created successfully!", 
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                statusLabel.Text = "Database created successfully";
            }
            catch (Exception ex)
            {
                LogMessage($"Error creating database: {ex.Message}", Color.Red);
                MessageBox.Show($"Failed to create database: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                statusLabel.Text = "Database creation failed";
            }
            finally
            {
                btnCreateDatabase.Enabled = true;
                progressBar.Value = 0;
            }
        }

        private async Task CreateDatabase()
        {
            if (currentConnection == null)
            {
                throw new InvalidOperationException("No connection available");
            }
            
            string connectionString = currentConnection.GetConnectionString();
            string dbName = txtDatabaseName.Text;

            await Task.Run(() =>
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    
                    // Check if database exists
                    UpdateProgress(10, "Checking if database exists...");
                    using (SqlCommand checkCmd = new SqlCommand(
                        $"SELECT COUNT(*) FROM sys.databases WHERE name = @dbName", conn))
                    {
                        checkCmd.Parameters.AddWithValue("@dbName", dbName);
                        int exists = (int)checkCmd.ExecuteScalar();
                        if (exists > 0)
                        {
                            throw new Exception($"Database '{dbName}' already exists.");
                        }
                    }

                    // Build CREATE DATABASE statement
                    UpdateProgress(20, "Building database creation script...");
                    StringBuilder createScript = new StringBuilder();
                    createScript.AppendLine($"CREATE DATABASE [{dbName}]");

                    if (!string.IsNullOrWhiteSpace(txtDataFilePath.Text) || !string.IsNullOrWhiteSpace(txtLogFilePath.Text))
                    {
                        createScript.AppendLine("ON PRIMARY");
                        
                        if (!string.IsNullOrWhiteSpace(txtDataFilePath.Text))
                        {
                            string? dataPath = Path.GetDirectoryName(txtDataFilePath.Text);
                            string? dataFile = Path.GetFileName(txtDataFilePath.Text);
                            if (string.IsNullOrWhiteSpace(dataFile))
                                dataFile = $"{dbName}.mdf";
                            
                            createScript.AppendLine($"(NAME = N'{dbName}_Data',");
                            createScript.AppendLine($" FILENAME = N'{Path.Combine(dataPath ?? "", dataFile)}',");
                            createScript.AppendLine($" SIZE = {numInitialSizeMB.Value}MB,");
                            
                            if (numMaxSizeMB.Value > 0)
                                createScript.AppendLine($" MAXSIZE = {numMaxSizeMB.Value}MB,");
                            else
                                createScript.AppendLine(" MAXSIZE = UNLIMITED,");
                            
                            if (chkAutoGrowth.Checked)
                                createScript.AppendLine($" FILEGROWTH = {numFileGrowthMB.Value}MB)");
                            else
                                createScript.AppendLine(" FILEGROWTH = 0)");
                        }

                        if (!string.IsNullOrWhiteSpace(txtLogFilePath.Text))
                        {
                            createScript.AppendLine("LOG ON");
                            string? logPath = Path.GetDirectoryName(txtLogFilePath.Text);
                            string? logFile = Path.GetFileName(txtLogFilePath.Text);
                            if (string.IsNullOrWhiteSpace(logFile))
                                logFile = $"{dbName}_log.ldf";
                            
                            createScript.AppendLine($"(NAME = N'{dbName}_Log',");
                            createScript.AppendLine($" FILENAME = N'{Path.Combine(logPath ?? "", logFile)}',");
                            createScript.AppendLine($" SIZE = {Math.Max(8, (int)(numInitialSizeMB.Value / 4))}MB,");
                            
                            if (numMaxSizeMB.Value > 0)
                                createScript.AppendLine($" MAXSIZE = {Math.Max(numMaxSizeMB.Value / 4, 100)}MB,");
                            else
                                createScript.AppendLine(" MAXSIZE = UNLIMITED,");
                            
                            if (chkAutoGrowth.Checked)
                                createScript.AppendLine($" FILEGROWTH = {Math.Max(10, numFileGrowthMB.Value / 4)}MB)");
                            else
                                createScript.AppendLine(" FILEGROWTH = 0)");
                        }
                    }

                    if (cboCollation.SelectedItem != null && cboCollation.SelectedIndex > 0)
                    {
                        createScript.AppendLine($"COLLATE {cboCollation.SelectedItem}");
                    }

                    // Create the database
                    UpdateProgress(40, "Creating database...");
                    LogMessage($"Executing: {createScript.ToString()}", Color.Blue);
                    
                    using (SqlCommand createCmd = new SqlCommand(createScript.ToString(), conn))
                    {
                        createCmd.ExecuteNonQuery();
                    }

                    // Set database options
                    UpdateProgress(60, "Configuring database options...");
                    
                    // Set recovery model
                    if (cboRecoveryModel.SelectedItem != null)
                    {
                        string? recoveryModel = cboRecoveryModel.SelectedItem.ToString();
                        if (!string.IsNullOrEmpty(recoveryModel))
                        {
                            using (SqlCommand cmd = new SqlCommand(
                                $"ALTER DATABASE [{dbName}] SET RECOVERY {recoveryModel}", conn))
                            {
                                cmd.ExecuteNonQuery();
                            }
                            LogMessage($"Set recovery model to {recoveryModel}", Color.Blue);
                        }
                    }

                    // Set compatibility level
                    if (cboCompatibilityLevel.SelectedItem != null)
                    {
                        string? compatLevel = cboCompatibilityLevel.SelectedItem.ToString();
                        int level = ExtractCompatibilityLevel(compatLevel ?? "");
                        if (level > 0)
                        {
                            using (SqlCommand cmd = new SqlCommand(
                                $"ALTER DATABASE [{dbName}] SET COMPATIBILITY_LEVEL = {level}", conn))
                            {
                                cmd.ExecuteNonQuery();
                            }
                            LogMessage($"Set compatibility level to {level}", Color.Blue);
                        }
                    }

                    UpdateProgress(80, "Setting database properties...");

                    // Set auto options
                    if (!chkAutoShrink.Checked)
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            $"ALTER DATABASE [{dbName}] SET AUTO_SHRINK OFF", conn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }

                    if (chkAutoCreateStats.Checked)
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            $"ALTER DATABASE [{dbName}] SET AUTO_CREATE_STATISTICS ON", conn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }

                    if (chkAutoUpdateStats.Checked)
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            $"ALTER DATABASE [{dbName}] SET AUTO_UPDATE_STATISTICS ON", conn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }

                    UpdateProgress(100, "Database created successfully!");
                    LogMessage($"Database '{dbName}' created successfully!", Color.Green);
                }
            });
        }

        private int ExtractCompatibilityLevel(string compatText)
        {
            // Extract number from text like "SQL Server 2019 (150)"
            int start = compatText.IndexOf('(');
            int end = compatText.IndexOf(')');
            if (start >= 0 && end > start)
            {
                string levelStr = compatText.Substring(start + 1, end - start - 1);
                if (int.TryParse(levelStr, out int level))
                    return level;
            }
            return 0;
        }

        private void UpdateProgress(int value, string message)
        {
            if (!IsHandleCreated)
                return;
                
            if (InvokeRequired)
            {
                this.BeginInvoke(new Action(() => UpdateProgress(value, message)));
                return;
            }
            
            progressBar.Value = value;
            statusLabel.Text = message;
            LogMessage(message, Color.Black);
        }

        private void BtnBrowseDataFile_Click(object? sender, EventArgs e)
        {
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "SQL Server Data Files (*.mdf)|*.mdf|All Files (*.*)|*.*";
                dlg.Title = "Select Data File Location";
                dlg.FileName = $"{txtDatabaseName.Text ?? "Database"}.mdf";
                
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    txtDataFilePath.Text = dlg.FileName;
                }
            }
        }

        private void BtnBrowseLogFile_Click(object? sender, EventArgs e)
        {
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "SQL Server Log Files (*.ldf)|*.ldf|All Files (*.*)|*.*";
                dlg.Title = "Select Log File Location";
                dlg.FileName = $"{txtDatabaseName.Text ?? "Database"}_log.ldf";
                
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    txtLogFilePath.Text = dlg.FileName;
                }
            }
        }

        private void BtnSaveConfig_Click(object? sender, EventArgs e)
        {
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "XML Configuration Files (*.xml)|*.xml|All Files (*.*)|*.*";
                dlg.Title = "Save Configuration";
                dlg.FileName = "DatabaseConfig.xml";
                
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        DatabaseConfig config = GetCurrentConfiguration();
                        XmlSerializer serializer = new XmlSerializer(typeof(DatabaseConfig));
                        
                        using (FileStream fs = new FileStream(dlg.FileName, FileMode.Create))
                        {
                            serializer.Serialize(fs, config);
                        }
                        
                        LogMessage($"Configuration saved to {dlg.FileName}", Color.Green);
                        MessageBox.Show("Configuration saved successfully!", "Success", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        LogMessage($"Error saving configuration: {ex.Message}", Color.Red);
                        MessageBox.Show($"Failed to save configuration: {ex.Message}", 
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnLoadConfig_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "XML Configuration Files (*.xml)|*.xml|All Files (*.*)|*.*";
                dlg.Title = "Load Configuration";
                
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        XmlSerializer serializer = new XmlSerializer(typeof(DatabaseConfig));
                        
                        using (FileStream fs = new FileStream(dlg.FileName, FileMode.Open))
                        {
                            object? deserialized = serializer.Deserialize(fs);
                            if (deserialized is DatabaseConfig config)
                            {
                                LoadConfiguration(config);
                            }
                        }
                        
                        LogMessage($"Configuration loaded from {dlg.FileName}", Color.Green);
                        MessageBox.Show("Configuration loaded successfully!", "Success", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        LogMessage($"Error loading configuration: {ex.Message}", Color.Red);
                        MessageBox.Show($"Failed to load configuration: {ex.Message}", 
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private DatabaseConfig GetCurrentConfiguration()
        {
            return new DatabaseConfig
            {
                ServerName = txtServerName.Text,
                Port = txtPort.Text,
                UseWindowsAuth = rbWindowsAuth.Checked,
                Username = txtUsername.Text,
                Password = txtPassword.Text, // In production, consider encrypting this
                ConnectionTimeout = (int)numConnectionTimeout.Value,
                DatabaseName = txtDatabaseName.Text,
                Collation = cboCollation.SelectedItem?.ToString(),
                RecoveryModel = cboRecoveryModel.SelectedItem?.ToString() ?? "SIMPLE",
                CompatibilityLevel = cboCompatibilityLevel.SelectedItem?.ToString(),
                DataFilePath = txtDataFilePath.Text,
                LogFilePath = txtLogFilePath.Text,
                InitialSizeMB = (int)numInitialSizeMB.Value,
                MaxSizeMB = (int)numMaxSizeMB.Value,
                FileGrowthMB = (int)numFileGrowthMB.Value,
                AutoGrowth = chkAutoGrowth.Checked,
                AutoShrink = chkAutoShrink.Checked,
                AutoCreateStats = chkAutoCreateStats.Checked,
                AutoUpdateStats = chkAutoUpdateStats.Checked
            };
        }

        private void LoadConfiguration(DatabaseConfig config)
        {
            txtServerName.Text = config.ServerName;
            txtPort.Text = config.Port;
            rbWindowsAuth.Checked = config.UseWindowsAuth;
            rbSqlAuth.Checked = !config.UseWindowsAuth;
            txtUsername.Text = config.Username ?? "";
            txtPassword.Text = config.Password ?? "";
            numConnectionTimeout.Value = config.ConnectionTimeout;
            txtDatabaseName.Text = config.DatabaseName ?? "";
            
            if (!string.IsNullOrEmpty(config.Collation))
                cboCollation.SelectedItem = config.Collation;
            if (!string.IsNullOrEmpty(config.RecoveryModel))
                cboRecoveryModel.SelectedItem = config.RecoveryModel;
            if (!string.IsNullOrEmpty(config.CompatibilityLevel))
                cboCompatibilityLevel.SelectedItem = config.CompatibilityLevel;
            
            txtDataFilePath.Text = config.DataFilePath ?? "";
            txtLogFilePath.Text = config.LogFilePath ?? "";
            numInitialSizeMB.Value = config.InitialSizeMB;
            numMaxSizeMB.Value = config.MaxSizeMB;
            numFileGrowthMB.Value = config.FileGrowthMB;
            chkAutoGrowth.Checked = config.AutoGrowth;
            chkAutoShrink.Checked = config.AutoShrink;
            chkAutoCreateStats.Checked = config.AutoCreateStats;
            chkAutoUpdateStats.Checked = config.AutoUpdateStats;
        }

        private void LogMessage(string message, Color color)
        {
            if (!IsHandleCreated)
                return;
                
            if (InvokeRequired)
            {
                this.BeginInvoke(new Action(() => LogMessage(message, color)));
                return;
            }
            
            rtbLog.SelectionStart = rtbLog.TextLength;
            rtbLog.SelectionLength = 0;
            rtbLog.SelectionColor = color;
            rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\n");
            rtbLog.ScrollToCaret();
        }
        
        private string GetConnectionString()
        {
            // Return the connection string from current connection
            if (currentConnection == null)
            {
                return string.Empty;
            }
            return currentConnection.GetConnectionString();
        }
        
        private void UpdateStatus(string message)
        {
            if (!IsHandleCreated)
                return;
                
            if (InvokeRequired)
            {
                this.BeginInvoke(new Action(() => UpdateStatus(message)));
                return;
            }
            
            statusLabel.Text = message;
        }
    }
}
