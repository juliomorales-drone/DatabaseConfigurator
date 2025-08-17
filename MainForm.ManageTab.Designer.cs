namespace DatabaseConfigurator
{
    partial class MainForm
    {
        private void InitializeManageTabControls()
        {
            // Initialize Manage Database Tab Controls
            this.grpExistingDatabases.SuspendLayout();
            this.grpDatabaseProperties.SuspendLayout();
            
            // Create Connection tab
            this.tabConnection = new System.Windows.Forms.TabPage();
            this.tabConnection.Text = "Connection";
            this.tabConnection.UseVisualStyleBackColor = true;
            this.tabConnection.Name = "tabConnection";
            this.tabConnection.Padding = new System.Windows.Forms.Padding(3);
            this.tabConnection.Size = new System.Drawing.Size(798, 474);
            this.tabConnection.TabIndex = 0;
            
            // Add connection controls to Connection tab
            this.tabConnection.Controls.Add(this.grpServerConnection);
            this.tabConnection.Controls.Add(this.lblConnectionString);
            this.tabConnection.Controls.Add(this.txtConnectionString);
            
            // tabControl
            this.tabControl.Controls.Add(this.tabConnection);
            this.tabControl.Controls.Add(this.tabCreateDatabase);
            this.tabControl.Controls.Add(this.tabManageDatabase);
            this.tabControl.Location = new System.Drawing.Point(12, 12);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(806, 500);
            this.tabControl.TabIndex = 0;
            
            // tabCreateDatabase
            this.tabCreateDatabase.Controls.Add(this.grpDatabaseSettings);
            this.tabCreateDatabase.Controls.Add(this.grpAdvancedSettings);
            this.tabCreateDatabase.Controls.Add(this.btnSaveConfig);
            this.tabCreateDatabase.Controls.Add(this.btnLoadConfig);
            this.tabCreateDatabase.Controls.Add(this.btnCreateDatabase);
            this.tabCreateDatabase.Location = new System.Drawing.Point(4, 22);
            this.tabCreateDatabase.Name = "tabCreateDatabase";
            this.tabCreateDatabase.Padding = new System.Windows.Forms.Padding(3);
            this.tabCreateDatabase.Size = new System.Drawing.Size(798, 474);
            this.tabCreateDatabase.TabIndex = 1;
            this.tabCreateDatabase.Text = "Create Database";
            this.tabCreateDatabase.UseVisualStyleBackColor = true;
            
            // Adjust positions for Connection tab controls
            this.grpServerConnection.Location = new System.Drawing.Point(6, 6);
            this.lblConnectionString.Location = new System.Drawing.Point(6, 260);
            this.txtConnectionString.Location = new System.Drawing.Point(6, 276);
            
            // Adjust positions for Create tab controls
            this.grpDatabaseSettings.Location = new System.Drawing.Point(6, 6);
            this.grpAdvancedSettings.Location = new System.Drawing.Point(6, 172);
            this.btnSaveConfig.Location = new System.Drawing.Point(500, 435);
            this.btnLoadConfig.Location = new System.Drawing.Point(581, 435);
            this.btnCreateDatabase.Location = new System.Drawing.Point(642, 435);
            
            // tabManageDatabase
            this.tabManageDatabase.Controls.Add(this.grpExistingDatabases);
            this.tabManageDatabase.Controls.Add(this.grpDatabaseProperties);
            this.tabManageDatabase.Controls.Add(this.txtDatabaseInfo);
            this.tabManageDatabase.Location = new System.Drawing.Point(4, 22);
            this.tabManageDatabase.Name = "tabManageDatabase";
            this.tabManageDatabase.Padding = new System.Windows.Forms.Padding(3);
            this.tabManageDatabase.Size = new System.Drawing.Size(798, 474);
            this.tabManageDatabase.TabIndex = 1;
            this.tabManageDatabase.Text = "Manage Existing Databases";
            this.tabManageDatabase.UseVisualStyleBackColor = true;
            
            // grpExistingDatabases
            this.grpExistingDatabases.Controls.Add(this.lstDatabases);
            this.grpExistingDatabases.Controls.Add(this.btnRefreshDatabases);
            this.grpExistingDatabases.Controls.Add(this.btnDeleteDatabase);
            this.grpExistingDatabases.Location = new System.Drawing.Point(6, 6);
            this.grpExistingDatabases.Name = "grpExistingDatabases";
            this.grpExistingDatabases.Size = new System.Drawing.Size(250, 460);
            this.grpExistingDatabases.TabIndex = 0;
            this.grpExistingDatabases.TabStop = false;
            this.grpExistingDatabases.Text = "Existing Databases";
            
            // lstDatabases
            this.lstDatabases.FormattingEnabled = true;
            this.lstDatabases.Location = new System.Drawing.Point(6, 19);
            this.lstDatabases.Name = "lstDatabases";
            this.lstDatabases.Size = new System.Drawing.Size(238, 394);
            this.lstDatabases.TabIndex = 0;
            
            // btnRefreshDatabases
            this.btnRefreshDatabases.Location = new System.Drawing.Point(6, 419);
            this.btnRefreshDatabases.Name = "btnRefreshDatabases";
            this.btnRefreshDatabases.Size = new System.Drawing.Size(115, 35);
            this.btnRefreshDatabases.TabIndex = 1;
            this.btnRefreshDatabases.Text = "Refresh List";
            this.btnRefreshDatabases.UseVisualStyleBackColor = true;
            
            // btnDeleteDatabase
            this.btnDeleteDatabase.Location = new System.Drawing.Point(127, 419);
            this.btnDeleteDatabase.Name = "btnDeleteDatabase";
            this.btnDeleteDatabase.Size = new System.Drawing.Size(117, 35);
            this.btnDeleteDatabase.TabIndex = 2;
            this.btnDeleteDatabase.Text = "Delete Database";
            this.btnDeleteDatabase.UseVisualStyleBackColor = true;
            
            // grpDatabaseProperties
            this.grpDatabaseProperties.Controls.Add(this.lblDatabaseInfo);
            this.grpDatabaseProperties.Controls.Add(this.propertyGridDatabase);
            this.grpDatabaseProperties.Controls.Add(this.btnApplyChanges);
            this.grpDatabaseProperties.Controls.Add(this.btnShrinkDatabase);
            this.grpDatabaseProperties.Controls.Add(this.btnBackupDatabase);
            this.grpDatabaseProperties.Controls.Add(this.btnRestoreDatabase);
            this.grpDatabaseProperties.Location = new System.Drawing.Point(262, 6);
            this.grpDatabaseProperties.Name = "grpDatabaseProperties";
            this.grpDatabaseProperties.Size = new System.Drawing.Size(530, 340);
            this.grpDatabaseProperties.TabIndex = 1;
            this.grpDatabaseProperties.TabStop = false;
            this.grpDatabaseProperties.Text = "Database Properties";
            
            // lblDatabaseInfo
            this.lblDatabaseInfo.AutoSize = true;
            this.lblDatabaseInfo.Location = new System.Drawing.Point(6, 19);
            this.lblDatabaseInfo.Name = "lblDatabaseInfo";
            this.lblDatabaseInfo.Size = new System.Drawing.Size(134, 13);
            this.lblDatabaseInfo.TabIndex = 0;
            this.lblDatabaseInfo.Text = "Select a database to view properties";
            
            // propertyGridDatabase
            this.propertyGridDatabase.Location = new System.Drawing.Point(6, 35);
            this.propertyGridDatabase.Name = "propertyGridDatabase";
            this.propertyGridDatabase.Size = new System.Drawing.Size(518, 260);
            this.propertyGridDatabase.TabIndex = 1;
            
            // btnApplyChanges
            this.btnApplyChanges.Enabled = false;
            this.btnApplyChanges.Location = new System.Drawing.Point(6, 301);
            this.btnApplyChanges.Name = "btnApplyChanges";
            this.btnApplyChanges.Size = new System.Drawing.Size(125, 33);
            this.btnApplyChanges.TabIndex = 2;
            this.btnApplyChanges.Text = "Apply Changes";
            this.btnApplyChanges.UseVisualStyleBackColor = true;
            
            // btnShrinkDatabase
            this.btnShrinkDatabase.Enabled = false;
            this.btnShrinkDatabase.Location = new System.Drawing.Point(137, 301);
            this.btnShrinkDatabase.Name = "btnShrinkDatabase";
            this.btnShrinkDatabase.Size = new System.Drawing.Size(125, 33);
            this.btnShrinkDatabase.TabIndex = 3;
            this.btnShrinkDatabase.Text = "Shrink Database";
            this.btnShrinkDatabase.UseVisualStyleBackColor = true;
            
            // btnBackupDatabase
            this.btnBackupDatabase.Enabled = false;
            this.btnBackupDatabase.Location = new System.Drawing.Point(268, 301);
            this.btnBackupDatabase.Name = "btnBackupDatabase";
            this.btnBackupDatabase.Size = new System.Drawing.Size(125, 33);
            this.btnBackupDatabase.TabIndex = 4;
            this.btnBackupDatabase.Text = "Backup Database";
            this.btnBackupDatabase.UseVisualStyleBackColor = true;
            
            // btnRestoreDatabase
            this.btnRestoreDatabase.Enabled = false;
            this.btnRestoreDatabase.Location = new System.Drawing.Point(399, 301);
            this.btnRestoreDatabase.Name = "btnRestoreDatabase";
            this.btnRestoreDatabase.Size = new System.Drawing.Size(125, 33);
            this.btnRestoreDatabase.TabIndex = 5;
            this.btnRestoreDatabase.Text = "Restore Database";
            this.btnRestoreDatabase.UseVisualStyleBackColor = true;
            
            // txtDatabaseInfo
            this.txtDatabaseInfo.Location = new System.Drawing.Point(262, 352);
            this.txtDatabaseInfo.Multiline = true;
            this.txtDatabaseInfo.Name = "txtDatabaseInfo";
            this.txtDatabaseInfo.ReadOnly = true;
            this.txtDatabaseInfo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDatabaseInfo.Size = new System.Drawing.Size(530, 114);
            this.txtDatabaseInfo.TabIndex = 2;
            
            // Add the tab control to the main form
            this.Controls.Add(this.tabControl);
            
            // Adjust positions for common controls
            this.rtbLog.Location = new System.Drawing.Point(12, 518);
            this.progressBar.Location = new System.Drawing.Point(12, 674);
            
            this.grpExistingDatabases.ResumeLayout(false);
            this.grpDatabaseProperties.ResumeLayout(false);
            this.grpDatabaseProperties.PerformLayout();
            this.tabControl.ResumeLayout(false);
            this.tabCreateDatabase.ResumeLayout(false);
            this.tabCreateDatabase.PerformLayout();
            this.tabManageDatabase.ResumeLayout(false);
            this.tabManageDatabase.PerformLayout();
        }
    }
}
