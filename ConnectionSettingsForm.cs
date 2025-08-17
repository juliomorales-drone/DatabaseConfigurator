using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DatabaseConfigurator
{
    public partial class ConnectionSettingsForm : Form
    {
        private ConnectionHistory connectionHistory;
        private ConnectionInfo? currentConnection;
        public ConnectionInfo? SelectedConnection { get; private set; }
        
        public ConnectionSettingsForm()
        {
            InitializeComponent();
            connectionHistory = ConnectionHistory.Load();
            LoadConnectionHistory();
            InitializeEventHandlers();
        }
        
        private void InitializeEventHandlers()
        {
            cboSavedConnections.SelectedIndexChanged += CboSavedConnections_SelectedIndexChanged;
            rbWindowsAuth.CheckedChanged += AuthMode_CheckedChanged;
            rbSqlAuth.CheckedChanged += AuthMode_CheckedChanged;
            btnTestConnection.Click += BtnTestConnection_Click;
            btnSaveConnection.Click += BtnSaveConnection_Click;
            btnDeleteConnection.Click += BtnDeleteConnection_Click;
            btnConnect.Click += BtnConnect_Click;
            btnCancel.Click += BtnCancel_Click;
        }
        
        private void LoadConnectionHistory()
        {
            cboSavedConnections.Items.Clear();
            cboSavedConnections.Items.Add("-- New Connection --");
            
            foreach (var conn in connectionHistory.Connections)
            {
                cboSavedConnections.Items.Add(conn);
            }
            
            cboSavedConnections.SelectedIndex = 0;
        }
        
        private void CboSavedConnections_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cboSavedConnections.SelectedIndex <= 0)
            {
                // New connection selected
                ClearFields();
                btnDeleteConnection.Enabled = false;
            }
            else if (cboSavedConnections.SelectedItem is ConnectionInfo conn)
            {
                LoadConnection(conn);
                btnDeleteConnection.Enabled = true;
            }
        }
        
        private void ClearFields()
        {
            txtConnectionName.Text = string.Empty;
            txtServerName.Text = "localhost";
            txtPort.Text = "1433";
            rbWindowsAuth.Checked = true;
            txtUsername.Text = string.Empty;
            txtPassword.Text = string.Empty;
            numConnectionTimeout.Value = 30;
            chkTrustCertificate.Checked = false;
            currentConnection = null;
        }
        
        private void LoadConnection(ConnectionInfo conn)
        {
            currentConnection = conn;
            txtConnectionName.Text = conn.Name;
            txtServerName.Text = conn.ServerName;
            txtPort.Text = conn.Port;
            rbWindowsAuth.Checked = conn.UseWindowsAuth;
            rbSqlAuth.Checked = !conn.UseWindowsAuth;
            txtUsername.Text = conn.Username ?? string.Empty;
            txtPassword.Text = conn.Password ?? string.Empty;
            numConnectionTimeout.Value = conn.ConnectionTimeout;
            chkTrustCertificate.Checked = conn.TrustServerCertificate;
        }
        
        private void AuthMode_CheckedChanged(object? sender, EventArgs e)
        {
            bool sqlAuth = rbSqlAuth.Checked;
            txtUsername.Enabled = sqlAuth;
            txtPassword.Enabled = sqlAuth;
        }
        
        private async void BtnTestConnection_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtServerName.Text))
            {
                MessageBox.Show("Please enter a server name.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            btnTestConnection.Enabled = false;
            lblStatus.Text = "Testing connection...";
            lblStatus.ForeColor = Color.Blue;
            
            try
            {
                var testConn = CreateConnectionFromFields();
                string connectionString = testConn.GetConnectionString();
                
                await Task.Run(() =>
                {
                    using (var conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        using (var cmd = new SqlCommand("SELECT @@VERSION", conn))
                        {
                            string? version = cmd.ExecuteScalar()?.ToString();
                            this.Invoke(new Action(() =>
                            {
                                lblStatus.Text = $"Connection successful! SQL Server {GetVersionShort(version)}";
                                lblStatus.ForeColor = Color.Green;
                            }));
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Connection failed: {ex.Message}";
                lblStatus.ForeColor = Color.Red;
            }
            finally
            {
                btnTestConnection.Enabled = true;
            }
        }
        
        private string GetVersionShort(string? fullVersion)
        {
            if (string.IsNullOrEmpty(fullVersion))
                return "Unknown";
                
            if (fullVersion.Contains("2022")) return "2022";
            if (fullVersion.Contains("2019")) return "2019";
            if (fullVersion.Contains("2017")) return "2017";
            if (fullVersion.Contains("2016")) return "2016";
            if (fullVersion.Contains("2014")) return "2014";
            if (fullVersion.Contains("2012")) return "2012";
            
            return fullVersion.Split('\n')[0].Split('-')[0].Trim();
        }
        
        private ConnectionInfo CreateConnectionFromFields()
        {
            return new ConnectionInfo
            {
                Name = string.IsNullOrWhiteSpace(txtConnectionName.Text) 
                    ? $"{txtServerName.Text}:{txtPort.Text}" 
                    : txtConnectionName.Text,
                ServerName = txtServerName.Text,
                Port = txtPort.Text,
                UseWindowsAuth = rbWindowsAuth.Checked,
                Username = rbSqlAuth.Checked ? txtUsername.Text : null,
                Password = rbSqlAuth.Checked ? txtPassword.Text : null,
                ConnectionTimeout = (int)numConnectionTimeout.Value,
                TrustServerCertificate = chkTrustCertificate.Checked
            };
        }
        
        private void BtnSaveConnection_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtConnectionName.Text))
            {
                MessageBox.Show("Please enter a connection name.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            if (string.IsNullOrWhiteSpace(txtServerName.Text))
            {
                MessageBox.Show("Please enter a server name.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            var conn = CreateConnectionFromFields();
            connectionHistory.AddConnection(conn);
            connectionHistory.Save();
            
            LoadConnectionHistory();
            
            // Select the saved connection
            for (int i = 1; i < cboSavedConnections.Items.Count; i++)
            {
                if (cboSavedConnections.Items[i] is ConnectionInfo c && c.Name == conn.Name)
                {
                    cboSavedConnections.SelectedIndex = i;
                    break;
                }
            }
            
            lblStatus.Text = "Connection saved successfully!";
            lblStatus.ForeColor = Color.Green;
        }
        
        private void BtnDeleteConnection_Click(object? sender, EventArgs e)
        {
            if (currentConnection == null)
                return;
                
            var result = MessageBox.Show($"Are you sure you want to delete the connection '{currentConnection.Name}'?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
            if (result == DialogResult.Yes)
            {
                connectionHistory.RemoveConnection(currentConnection.Name);
                connectionHistory.Save();
                LoadConnectionHistory();
                lblStatus.Text = "Connection deleted successfully!";
                lblStatus.ForeColor = Color.Blue;
            }
        }
        
        private void BtnConnect_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtServerName.Text))
            {
                MessageBox.Show("Please enter a server name.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            SelectedConnection = CreateConnectionFromFields();
            
            // Add to history if it's a new connection or update last used time
            if (!string.IsNullOrWhiteSpace(SelectedConnection.Name))
            {
                connectionHistory.AddConnection(SelectedConnection);
                connectionHistory.Save();
            }
            
            DialogResult = DialogResult.OK;
            Close();
        }
        
        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
