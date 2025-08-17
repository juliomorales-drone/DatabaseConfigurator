# SQL Server Database Configurator

A Windows Forms application for configuring and creating SQL Server databases with comprehensive settings and options.

## Features

- **Server Connection Configuration**
  - Support for both Windows and SQL Server authentication
  - Configurable server name/IP and port
  - Connection timeout settings
  - Real-time connection string display
  - Connection testing capability

- **Database Settings**
  - Database name specification
  - Collation selection
  - Recovery model options (FULL, SIMPLE, BULK_LOGGED)
  - SQL Server compatibility level selection (2012-2022)

- **Advanced File Configuration**
  - Custom data and log file paths
  - Initial size, maximum size, and file growth settings
  - Auto-growth and auto-shrink options
  - Auto-create and auto-update statistics settings

- **Configuration Management**
  - Save configurations to XML for reuse
  - Load saved configurations
  - Configuration validation

- **Real-time Feedback**
  - Progress bar for database creation
  - Detailed logging with color-coded messages
  - Status bar for current operation status

## Requirements

- .NET 8.0 or later
- Windows operating system
- SQL Server 2012 or later (for database creation)
- Appropriate permissions to create databases on the target SQL Server

## Installation

### From Source

1. Clone or download the project files
2. Open a terminal in the project directory
3. Build the project:
   ```powershell
   dotnet build
   ```
4. Run the application:
   ```powershell
   dotnet run
   ```

### Building an Executable

To create a standalone executable:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
```

The executable will be in the `bin\Release\net8.0-windows\win-x64\publish` directory.

## Usage

1. **Configure Server Connection**
   - Enter the SQL Server name or IP address
   - Specify the port (default: 1433)
   - Choose authentication method:
     - Windows Authentication (default)
     - SQL Server Authentication (requires username/password)
   - Test the connection before proceeding

2. **Set Database Parameters**
   - Enter the database name
   - Select collation (optional)
   - Choose recovery model
   - Select compatibility level

3. **Configure Advanced Settings** (Optional)
   - Specify custom file paths for data and log files
   - Set initial size, maximum size, and growth parameters
   - Configure auto-growth and statistics options

4. **Create Database**
   - Review the generated connection string
   - Click "Create Database" to execute
   - Monitor progress in the log window

5. **Save/Load Configurations**
   - Save current settings for future use
   - Load previously saved configurations

## Security Notes

- SQL Server credentials are stored in plain text in saved configurations
- For production use, consider implementing encryption for sensitive data
- Ensure saved configuration files are stored securely

## Error Handling

The application includes comprehensive error handling for:
- Connection failures
- Permission issues
- Existing database conflicts
- Invalid configuration parameters
- File system access issues

## Database Creation Script Example

The application generates T-SQL scripts similar to:

```sql
CREATE DATABASE [YourDatabase]
ON PRIMARY
(NAME = N'YourDatabase_Data',
 FILENAME = N'C:\SQLData\YourDatabase.mdf',
 SIZE = 100MB,
 MAXSIZE = UNLIMITED,
 FILEGROWTH = 64MB)
LOG ON
(NAME = N'YourDatabase_Log',
 FILENAME = N'C:\SQLData\YourDatabase_log.ldf',
 SIZE = 25MB,
 MAXSIZE = UNLIMITED,
 FILEGROWTH = 16MB)
COLLATE SQL_Latin1_General_CP1_CI_AS

ALTER DATABASE [YourDatabase] SET RECOVERY SIMPLE
ALTER DATABASE [YourDatabase] SET COMPATIBILITY_LEVEL = 150
ALTER DATABASE [YourDatabase] SET AUTO_CREATE_STATISTICS ON
ALTER DATABASE [YourDatabase] SET AUTO_UPDATE_STATISTICS ON
```

## Troubleshooting

### Connection Issues
- Verify SQL Server is running
- Check firewall settings for the SQL Server port
- Ensure SQL Server allows remote connections
- Verify authentication mode matches server configuration

### Permission Issues
- Ensure the account has CREATE DATABASE permission
- Check file system permissions for custom file paths
- Verify access to the master database

### Build Issues
- Ensure .NET 8.0 SDK is installed
- Check NuGet package restoration
- Verify Windows Forms support is available

## License

This application is provided as-is for database administration purposes.

## Support

For issues or questions, please check the application logs for detailed error messages and ensure all prerequisites are met.
