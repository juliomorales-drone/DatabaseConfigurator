using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace DatabaseConfigurator
{
    [Serializable]
    public class ConnectionInfo
    {
        public string Name { get; set; } = string.Empty;
        public string ServerName { get; set; } = string.Empty;
        public string Port { get; set; } = "1433";
        public bool UseWindowsAuth { get; set; } = true;
        public string? Username { get; set; }
        public string? Password { get; set; }
        public int ConnectionTimeout { get; set; } = 30;
        public bool TrustServerCertificate { get; set; } = false;
        public DateTime LastUsed { get; set; } = DateTime.Now;
        
        public override string ToString()
        {
            return $"{Name} ({ServerName}:{Port})";
        }
        
        public string GetConnectionString(string? databaseName = null)
        {
            var builder = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder
            {
                DataSource = string.IsNullOrWhiteSpace(Port) || Port == "1433" ? ServerName : $"{ServerName},{Port}",
                IntegratedSecurity = UseWindowsAuth,
                ConnectTimeout = ConnectionTimeout,
                TrustServerCertificate = TrustServerCertificate
            };
            
            if (!UseWindowsAuth)
            {
                builder.UserID = Username ?? string.Empty;
                builder.Password = Password ?? string.Empty;
            }
            
            if (!string.IsNullOrWhiteSpace(databaseName))
            {
                builder.InitialCatalog = databaseName;
            }
            else
            {
                builder.InitialCatalog = "master";
            }
            
            return builder.ConnectionString;
        }
    }
    
    public class ConnectionHistory
    {
        private static readonly string HistoryFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "DatabaseConfigurator",
            "connections.xml"
        );
        
        private List<ConnectionInfo> connections = new List<ConnectionInfo>();
        
        public List<ConnectionInfo> Connections => connections;
        
        public void AddConnection(ConnectionInfo connection)
        {
            // Update last used time
            connection.LastUsed = DateTime.Now;
            
            // Remove existing connection with same name if exists
            connections.RemoveAll(c => c.Name.Equals(connection.Name, StringComparison.OrdinalIgnoreCase));
            
            // Add to beginning of list
            connections.Insert(0, connection);
            
            // Keep only last 20 connections
            if (connections.Count > 20)
            {
                connections = connections.Take(20).ToList();
            }
        }
        
        public void RemoveConnection(string name)
        {
            connections.RemoveAll(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
        
        public ConnectionInfo? GetConnection(string name)
        {
            return connections.FirstOrDefault(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
        
        public void Save()
        {
            try
            {
                string? directory = Path.GetDirectoryName(HistoryFilePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                
                var serializer = new XmlSerializer(typeof(List<ConnectionInfo>));
                using (var writer = new StreamWriter(HistoryFilePath))
                {
                    serializer.Serialize(writer, connections);
                }
            }
            catch
            {
                // Silently fail if unable to save history
            }
        }
        
        public static ConnectionHistory Load()
        {
            var history = new ConnectionHistory();
            
            try
            {
                if (File.Exists(HistoryFilePath))
                {
                    var serializer = new XmlSerializer(typeof(List<ConnectionInfo>));
                    using (var reader = new StreamReader(HistoryFilePath))
                    {
                        var loaded = serializer.Deserialize(reader) as List<ConnectionInfo>;
                        if (loaded != null)
                        {
                            history.connections = loaded;
                        }
                    }
                }
            }
            catch
            {
                // Return empty history if unable to load
            }
            
            return history;
        }
    }
}
