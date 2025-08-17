using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Microsoft.SqlServer.Management.Common;
using Microsoft.SqlServer.Management.Smo;

namespace DatabaseConfigurator
{
    public partial class MainForm : Form
    {
        private Server? currentServer;
        private Database? selectedDatabase;
        
        private void InitializeManageTabEventHandlers()
        {
            // Database list event handlers
            btnRefreshDatabases.Click += BtnRefreshDatabases_Click;
            btnDeleteDatabase.Click += BtnDeleteDatabase_Click;
            lstDatabases.SelectedIndexChanged += LstDatabases_SelectedIndexChanged;
            
            // Database operations event handlers
            btnApplyChanges.Click += BtnApplyChanges_Click;
            btnBackupDatabase.Click += BtnBackupDatabase_Click;
            btnRestoreDatabase.Click += BtnRestoreDatabase_Click;
            btnShrinkDatabase.Click += BtnShrinkDatabase_Click;
            
            // Initially disable buttons that require a selected database
            SetDatabaseOperationButtonsEnabled(false);
        }
        
        private void SetDatabaseOperationButtonsEnabled(bool enabled)
        {
            btnDeleteDatabase.Enabled = enabled;
            btnApplyChanges.Enabled = enabled;
            btnBackupDatabase.Enabled = enabled;
            btnShrinkDatabase.Enabled = enabled;
            propertyGridDatabase.Enabled = enabled;
        }
        
        private async void BtnRefreshDatabases_Click(object? sender, EventArgs e)
        {
            try
            {
                UpdateStatus("Refreshing database list...");
                progressBar.Style = ProgressBarStyle.Marquee;
                
                // Clear existing items
                lstDatabases.Items.Clear();
                propertyGridDatabase.SelectedObject = null;
                txtDatabaseInfo.Clear();
                selectedDatabase = null;
                SetDatabaseOperationButtonsEnabled(false);
                
                await Task.Run(() =>
                {
                    // Connect to server
                    var connectionString = GetConnectionString();
                    if (string.IsNullOrEmpty(connectionString))
                    {
                        throw new InvalidOperationException("Connection string is not configured. Please test connection first.");
                    }
                    
                    // Create SqlConnection and use it with ServerConnection
                    var sqlConnection = new SqlConnection(connectionString);
                    sqlConnection.Open();
                    var serverConnection = new ServerConnection(sqlConnection);
                    currentServer = new Server(serverConnection);
                    
                    // Get list of databases
                    var databases = new List<string>();
                    foreach (Database db in currentServer.Databases)
                    {
                        if (!db.IsSystemObject) // Exclude system databases if desired
                        {
                            databases.Add(db.Name);
                        }
                    }
                    
                    // Update UI on main thread
                    this.Invoke(new Action(() =>
                    {
                        foreach (var dbName in databases.OrderBy(n => n))
                        {
                            lstDatabases.Items.Add(dbName);
                        }
                        
                        LogMessage($"Found {databases.Count} user database(s)", Color.Green);
                    }));
                });
                
                UpdateStatus("Database list refreshed successfully");
            }
            catch (Exception ex)
            {
                LogMessage($"Error refreshing databases: {ex.Message}", Color.Red);
                MessageBox.Show($"Failed to refresh database list: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Failed to refresh database list");
            }
            finally
            {
                progressBar.Style = ProgressBarStyle.Continuous;
                progressBar.Value = 0;
            }
        }
        
        private void LstDatabases_SelectedIndexChanged(object? sender, EventArgs e)
        {
            try
            {
                if (lstDatabases.SelectedItem == null || currentServer == null)
                {
                    selectedDatabase = null;
                    propertyGridDatabase.SelectedObject = null;
                    txtDatabaseInfo.Clear();
                    SetDatabaseOperationButtonsEnabled(false);
                    return;
                }
                
                string selectedDbName = lstDatabases.SelectedItem.ToString()!;
                selectedDatabase = currentServer.Databases[selectedDbName];
                
                if (selectedDatabase != null)
                {
                    // Create a wrapper object for the property grid
                    var dbProperties = new DatabaseProperties(selectedDatabase);
                    propertyGridDatabase.SelectedObject = dbProperties;
                    
                    // Display database information
                    DisplayDatabaseInfo(selectedDatabase);
                    
                    SetDatabaseOperationButtonsEnabled(true);
                    LogMessage($"Selected database: {selectedDbName}", Color.Blue);
                }
            }
            catch (Exception ex)
            {
                LogMessage($"Error selecting database: {ex.Message}", Color.Red);
                propertyGridDatabase.SelectedObject = null;
                txtDatabaseInfo.Clear();
                SetDatabaseOperationButtonsEnabled(false);
            }
        }
        
        private void DisplayDatabaseInfo(Database db)
        {
            try
            {
                var info = new System.Text.StringBuilder();
                info.AppendLine($"Database: {db.Name}");
                info.AppendLine($"Status: {db.Status}");
                info.AppendLine($"Recovery Model: {db.RecoveryModel}");
                info.AppendLine($"Compatibility Level: {db.CompatibilityLevel}");
                info.AppendLine($"Collation: {db.Collation}");
                info.AppendLine($"Size: {db.Size:F2} MB");
                info.AppendLine($"Space Available: {db.SpaceAvailable / 1024.0:F2} MB");
                info.AppendLine($"Created: {db.CreateDate}");
                info.AppendLine($"Last Backup: {db.LastBackupDate}");
                info.AppendLine($"Last Log Backup: {db.LastLogBackupDate}");
                info.AppendLine($"Auto Shrink: {db.AutoShrink}");
                info.AppendLine($"Auto Create Statistics: {db.AutoCreateStatisticsEnabled}");
                info.AppendLine($"Auto Update Statistics: {db.AutoUpdateStatisticsEnabled}");
                
                txtDatabaseInfo.Text = info.ToString();
            }
            catch (Exception ex)
            {
                txtDatabaseInfo.Text = $"Error retrieving database info: {ex.Message}";
            }
        }
        
        private async void BtnDeleteDatabase_Click(object? sender, EventArgs e)
        {
            if (selectedDatabase == null || currentServer == null)
                return;
                
            string dbName = selectedDatabase.Name;
            var result = MessageBox.Show(
                $"Are you sure you want to delete the database '{dbName}'?\n\nThis action cannot be undone!",
                "Confirm Database Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
                
            if (result != DialogResult.Yes)
                return;
                
            try
            {
                UpdateStatus($"Deleting database '{dbName}'...");
                progressBar.Style = ProgressBarStyle.Marquee;
                
                await Task.Run(() =>
                {
                    // Kill all connections to the database
                    currentServer.KillAllProcesses(dbName);
                    
                    // Drop the database
                    currentServer.Databases[dbName].Drop();
                });
                
                // Remove from list
                lstDatabases.Items.Remove(dbName);
                propertyGridDatabase.SelectedObject = null;
                txtDatabaseInfo.Clear();
                selectedDatabase = null;
                SetDatabaseOperationButtonsEnabled(false);
                
                LogMessage($"Database '{dbName}' deleted successfully", Color.Green);
                UpdateStatus("Database deleted successfully");
            }
            catch (Exception ex)
            {
                LogMessage($"Error deleting database: {ex.Message}", Color.Red);
                MessageBox.Show($"Failed to delete database: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Failed to delete database");
            }
            finally
            {
                progressBar.Style = ProgressBarStyle.Continuous;
                progressBar.Value = 0;
            }
        }
        
        private async void BtnApplyChanges_Click(object? sender, EventArgs e)
        {
            if (selectedDatabase == null || propertyGridDatabase.SelectedObject == null)
                return;
                
            try
            {
                UpdateStatus("Applying changes to database...");
                progressBar.Style = ProgressBarStyle.Marquee;
                
                var dbProperties = propertyGridDatabase.SelectedObject as DatabaseProperties;
                if (dbProperties == null)
                    return;
                    
                await Task.Run(() =>
                {
                    // Apply the changes from the property grid
                    dbProperties.ApplyChanges();
                    selectedDatabase.Alter();
                });
                
                // Refresh the database info display
                DisplayDatabaseInfo(selectedDatabase);
                
                LogMessage($"Changes applied to database '{selectedDatabase.Name}'", Color.Green);
                UpdateStatus("Changes applied successfully");
            }
            catch (Exception ex)
            {
                LogMessage($"Error applying changes: {ex.Message}", Color.Red);
                MessageBox.Show($"Failed to apply changes: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Failed to apply changes");
            }
            finally
            {
                progressBar.Style = ProgressBarStyle.Continuous;
                progressBar.Value = 0;
            }
        }
        
        private async void BtnBackupDatabase_Click(object? sender, EventArgs e)
        {
            if (selectedDatabase == null || currentServer == null)
                return;
                
            try
            {
                using (var saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "Backup Files (*.bak)|*.bak|All Files (*.*)|*.*";
                    saveDialog.FileName = $"{selectedDatabase.Name}_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
                    
                    if (saveDialog.ShowDialog() != DialogResult.OK)
                        return;
                        
                    UpdateStatus($"Backing up database '{selectedDatabase.Name}'...");
                    progressBar.Style = ProgressBarStyle.Continuous;
                    progressBar.Value = 0;
                    
                    await Task.Run(() =>
                    {
                        var backup = new Backup
                        {
                            Action = BackupActionType.Database,
                            Database = selectedDatabase.Name,
                            BackupSetDescription = $"Full backup of {selectedDatabase.Name}",
                            BackupSetName = $"{selectedDatabase.Name} Backup",
                            CompressionOption = BackupCompressionOptions.Default
                        };
                        
                        backup.Devices.AddDevice(saveDialog.FileName, DeviceType.File);
                        
                        // Subscribe to progress events
                        backup.PercentComplete += (s, args) =>
                        {
                            this.Invoke(new Action(() =>
                            {
                                progressBar.Value = args.Percent;
                                UpdateStatus($"Backup progress: {args.Percent}%");
                            }));
                        };
                        
                        backup.Complete += (s, args) =>
                        {
                            this.Invoke(new Action(() =>
                            {
                                LogMessage($"Backup completed successfully: {saveDialog.FileName}", Color.Green);
                            }));
                        };
                        
                        backup.SqlBackup(currentServer);
                    });
                    
                    UpdateStatus("Backup completed successfully");
                    MessageBox.Show($"Database backed up successfully to:\n{saveDialog.FileName}",
                        "Backup Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                LogMessage($"Error during backup: {ex.Message}", Color.Red);
                MessageBox.Show($"Backup failed: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Backup failed");
            }
            finally
            {
                progressBar.Value = 0;
            }
        }
        
        private async void BtnRestoreDatabase_Click(object? sender, EventArgs e)
        {
            if (currentServer == null)
                return;
                
            try
            {
                using (var openDialog = new OpenFileDialog())
                {
                    openDialog.Filter = "Backup Files (*.bak)|*.bak|All Files (*.*)|*.*";
                    
                    if (openDialog.ShowDialog() != DialogResult.OK)
                        return;
                        
                    // Get database name for restore
                    string dbName = selectedDatabase?.Name ?? "";
                    var inputBox = new Form
                    {
                        Width = 400,
                        Height = 150,
                        FormBorderStyle = FormBorderStyle.FixedDialog,
                        Text = "Restore Database",
                        StartPosition = FormStartPosition.CenterScreen
                    };
                    
                    var textLabel = new Label { Left = 20, Top = 20, Text = "Database Name:", Width = 100 };
                    var textBox = new TextBox { Left = 120, Top = 20, Width = 240, Text = dbName };
                    var confirmation = new Button { Text = "OK", Left = 200, Width = 75, Top = 70, DialogResult = DialogResult.OK };
                    var cancel = new Button { Text = "Cancel", Left = 285, Width = 75, Top = 70, DialogResult = DialogResult.Cancel };
                    
                    inputBox.Controls.Add(textLabel);
                    inputBox.Controls.Add(textBox);
                    inputBox.Controls.Add(confirmation);
                    inputBox.Controls.Add(cancel);
                    inputBox.AcceptButton = confirmation;
                    
                    if (inputBox.ShowDialog() != DialogResult.OK || string.IsNullOrWhiteSpace(textBox.Text))
                        return;
                        
                    dbName = textBox.Text;
                    
                    UpdateStatus($"Restoring database '{dbName}'...");
                    progressBar.Style = ProgressBarStyle.Continuous;
                    progressBar.Value = 0;
                    
                    await Task.Run(() =>
                    {
                        // Kill all connections to the database if it exists
                        if (currentServer.Databases.Contains(dbName))
                        {
                            currentServer.KillAllProcesses(dbName);
                        }
                        
                        var restore = new Restore
                        {
                            Action = RestoreActionType.Database,
                            Database = dbName,
                            ReplaceDatabase = true,
                            NoRecovery = false
                        };
                        
                        restore.Devices.AddDevice(openDialog.FileName, DeviceType.File);
                        
                        // Subscribe to progress events
                        restore.PercentComplete += (s, args) =>
                        {
                            this.Invoke(new Action(() =>
                            {
                                progressBar.Value = args.Percent;
                                UpdateStatus($"Restore progress: {args.Percent}%");
                            }));
                        };
                        
                        restore.Complete += (s, args) =>
                        {
                            this.Invoke(new Action(() =>
                            {
                                LogMessage($"Restore completed successfully: {dbName}", Color.Green);
                            }));
                        };
                        
                        restore.SqlRestore(currentServer);
                    });
                    
                    // Refresh the database list
                    BtnRefreshDatabases_Click(null, EventArgs.Empty);
                    
                    UpdateStatus("Restore completed successfully");
                    MessageBox.Show($"Database '{dbName}' restored successfully from:\n{openDialog.FileName}",
                        "Restore Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                LogMessage($"Error during restore: {ex.Message}", Color.Red);
                MessageBox.Show($"Restore failed: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Restore failed");
            }
            finally
            {
                progressBar.Value = 0;
            }
        }
        
        private async void BtnShrinkDatabase_Click(object? sender, EventArgs e)
        {
            if (selectedDatabase == null)
                return;
                
            var result = MessageBox.Show(
                $"Are you sure you want to shrink the database '{selectedDatabase.Name}'?\n\n" +
                "This operation may take some time and could impact performance.",
                "Confirm Database Shrink",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
                
            if (result != DialogResult.Yes)
                return;
                
            try
            {
                UpdateStatus($"Shrinking database '{selectedDatabase.Name}'...");
                progressBar.Style = ProgressBarStyle.Marquee;
                
                await Task.Run(() =>
                {
                    selectedDatabase.Shrink(10, ShrinkMethod.Default);
                });
                
                // Refresh the database info
                DisplayDatabaseInfo(selectedDatabase);
                
                LogMessage($"Database '{selectedDatabase.Name}' shrunk successfully", Color.Green);
                UpdateStatus("Database shrink completed");
                
                MessageBox.Show($"Database '{selectedDatabase.Name}' has been shrunk successfully.",
                    "Shrink Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                LogMessage($"Error shrinking database: {ex.Message}", Color.Red);
                MessageBox.Show($"Failed to shrink database: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Database shrink failed");
            }
            finally
            {
                progressBar.Style = ProgressBarStyle.Continuous;
                progressBar.Value = 0;
            }
        }
    }
    
    // Wrapper class for database properties to display in PropertyGrid
    public class DatabaseProperties
    {
        private readonly Database database;
        
        public DatabaseProperties(Database db)
        {
            database = db;
        }
        
        [Category("General")]
        [Description("The name of the database")]
        [ReadOnly(true)]
        public string Name => database.Name;
        
        [Category("General")]
        [Description("The current status of the database")]
        [ReadOnly(true)]
        public DatabaseStatus Status => database.Status;
        
        [Category("General")]
        [Description("The owner of the database")]
        [ReadOnly(true)]
        public string Owner => database.Owner;
        
        [Category("Options")]
        [Description("The recovery model for the database")]
        public RecoveryModel RecoveryModel
        {
            get => database.RecoveryModel;
            set => database.RecoveryModel = value;
        }
        
        [Category("Options")]
        [Description("The compatibility level of the database")]
        public CompatibilityLevel CompatibilityLevel
        {
            get => database.CompatibilityLevel;
            set => database.CompatibilityLevel = value;
        }
        
        [Category("Options")]
        [Description("The collation of the database")]
        [ReadOnly(true)]
        public string Collation => database.Collation;
        
        [Category("Automatic Options")]
        [Description("Whether the database automatically shrinks")]
        public bool AutoShrink
        {
            get => database.AutoShrink;
            set => database.AutoShrink = value;
        }
        
        [Category("Automatic Options")]
        [Description("Whether statistics are automatically created")]
        public bool AutoCreateStatistics
        {
            get => database.AutoCreateStatisticsEnabled;
            set => database.AutoCreateStatisticsEnabled = value;
        }
        
        [Category("Automatic Options")]
        [Description("Whether statistics are automatically updated")]
        public bool AutoUpdateStatistics
        {
            get => database.AutoUpdateStatisticsEnabled;
            set => database.AutoUpdateStatisticsEnabled = value;
        }
        
        [Category("Automatic Options")]
        [Description("Whether statistics are automatically updated asynchronously")]
        public bool AutoUpdateStatisticsAsync
        {
            get => database.AutoUpdateStatisticsAsync;
            set => database.AutoUpdateStatisticsAsync = value;
        }
        
        [Category("State")]
        [Description("Whether the database is read-only")]
        public bool ReadOnly
        {
            get => database.ReadOnly;
            set => database.ReadOnly = value;
        }
        
        [Category("State")]
        [Description("The user access mode for the database")]
        public DatabaseUserAccess UserAccess
        {
            get => database.UserAccess;
            set => database.UserAccess = value;
        }
        
        [Category("Size")]
        [Description("The size of the database in MB")]
        [ReadOnly(true)]
        public double Size => database.Size;
        
        [Category("Size")]
        [Description("The available space in the database in MB")]
        [ReadOnly(true)]
        public double SpaceAvailable => database.SpaceAvailable / 1024.0;
        
        [Category("Dates")]
        [Description("The date the database was created")]
        [ReadOnly(true)]
        public DateTime CreateDate => database.CreateDate;
        
        [Category("Dates")]
        [Description("The date of the last full backup")]
        [ReadOnly(true)]
        public DateTime LastBackupDate => database.LastBackupDate;
        
        [Category("Dates")]
        [Description("The date of the last log backup")]
        [ReadOnly(true)]
        public DateTime LastLogBackupDate => database.LastLogBackupDate;
        
        public void ApplyChanges()
        {
            // The changes are already applied directly to the database object
            // through the property setters
        }
    }
}
