using System;
using System.Xml.Serialization;

namespace DatabaseConfigurator
{
    [Serializable]
    public class DatabaseConfig
    {
        // Server Connection Settings
        [XmlElement("ServerName")]
        public string ServerName { get; set; } = "localhost";

        [XmlElement("Port")]
        public string Port { get; set; } = "1433";

        [XmlElement("UseWindowsAuth")]
        public bool UseWindowsAuth { get; set; } = true;

        [XmlElement("Username")]
        public string? Username { get; set; }

        [XmlElement("Password")]
        public string? Password { get; set; }

        [XmlElement("ConnectionTimeout")]
        public int ConnectionTimeout { get; set; } = 30;

        // Database Settings
        [XmlElement("DatabaseName")]
        public string? DatabaseName { get; set; }

        [XmlElement("Collation")]
        public string? Collation { get; set; }

        [XmlElement("RecoveryModel")]
        public string RecoveryModel { get; set; } = "SIMPLE";

        [XmlElement("CompatibilityLevel")]
        public string? CompatibilityLevel { get; set; }

        // File Settings
        [XmlElement("DataFilePath")]
        public string? DataFilePath { get; set; }

        [XmlElement("LogFilePath")]
        public string? LogFilePath { get; set; }

        [XmlElement("InitialSizeMB")]
        public int InitialSizeMB { get; set; } = 100;

        [XmlElement("MaxSizeMB")]
        public int MaxSizeMB { get; set; } = 0; // 0 means unlimited

        [XmlElement("FileGrowthMB")]
        public int FileGrowthMB { get; set; } = 64;

        // Database Options
        [XmlElement("AutoGrowth")]
        public bool AutoGrowth { get; set; } = true;

        [XmlElement("AutoShrink")]
        public bool AutoShrink { get; set; } = false;

        [XmlElement("AutoCreateStats")]
        public bool AutoCreateStats { get; set; } = true;

        [XmlElement("AutoUpdateStats")]
        public bool AutoUpdateStats { get; set; } = true;

        // Additional Settings
        [XmlElement("ConfigurationName")]
        public string? ConfigurationName { get; set; }

        [XmlElement("CreatedDate")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [XmlElement("ModifiedDate")]
        public DateTime ModifiedDate { get; set; } = DateTime.Now;

        [XmlElement("Description")]
        public string? Description { get; set; }

        // Default Constructor
        public DatabaseConfig()
        {
            // Initialize with defaults
        }

        // Copy Constructor
        public DatabaseConfig(DatabaseConfig source)
        {
            if (source != null)
            {
                ServerName = source.ServerName;
                Port = source.Port;
                UseWindowsAuth = source.UseWindowsAuth;
                Username = source.Username;
                Password = source.Password;
                ConnectionTimeout = source.ConnectionTimeout;
                DatabaseName = source.DatabaseName;
                Collation = source.Collation;
                RecoveryModel = source.RecoveryModel;
                CompatibilityLevel = source.CompatibilityLevel;
                DataFilePath = source.DataFilePath;
                LogFilePath = source.LogFilePath;
                InitialSizeMB = source.InitialSizeMB;
                MaxSizeMB = source.MaxSizeMB;
                FileGrowthMB = source.FileGrowthMB;
                AutoGrowth = source.AutoGrowth;
                AutoShrink = source.AutoShrink;
                AutoCreateStats = source.AutoCreateStats;
                AutoUpdateStats = source.AutoUpdateStats;
                ConfigurationName = source.ConfigurationName;
                CreatedDate = source.CreatedDate;
                ModifiedDate = DateTime.Now;
                Description = source.Description;
            }
        }

        // Validation Method
        public bool Validate(out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(ServerName))
            {
                errorMessage = "Server name is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(DatabaseName))
            {
                errorMessage = "Database name is required.";
                return false;
            }

            if (!UseWindowsAuth && string.IsNullOrWhiteSpace(Username))
            {
                errorMessage = "Username is required for SQL Server authentication.";
                return false;
            }

            if (InitialSizeMB < 8)
            {
                errorMessage = "Initial size must be at least 8 MB.";
                return false;
            }

            if (MaxSizeMB > 0 && MaxSizeMB < InitialSizeMB)
            {
                errorMessage = "Maximum size must be greater than initial size.";
                return false;
            }

            if (ConnectionTimeout < 5 || ConnectionTimeout > 300)
            {
                errorMessage = "Connection timeout must be between 5 and 300 seconds.";
                return false;
            }

            return true;
        }

        // Get Connection String
        public string GetConnectionString(bool includeDatabase = true)
        {
            var builder = new System.Data.SqlClient.SqlConnectionStringBuilder();
            
            string server = string.IsNullOrWhiteSpace(Port) || Port == "1433"
                ? ServerName
                : $"{ServerName},{Port}";
            
            builder.DataSource = server;
            builder.IntegratedSecurity = UseWindowsAuth;
            builder.ConnectTimeout = ConnectionTimeout;

            if (!UseWindowsAuth)
            {
                builder.UserID = Username;
                builder.Password = Password;
            }

            if (includeDatabase && !string.IsNullOrWhiteSpace(DatabaseName))
            {
                builder.InitialCatalog = DatabaseName;
            }

            return builder.ConnectionString;
        }

        public override string ToString()
        {
            return string.IsNullOrWhiteSpace(ConfigurationName) 
                ? $"{DatabaseName} on {ServerName}" 
                : ConfigurationName;
        }
    }
}
