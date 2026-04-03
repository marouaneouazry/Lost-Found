# Lost and Found Application

A web application for managing lost and found items in a train system.

## Configuration

This application uses environment-specific configuration files:

### Development Setup
1. Copy `appsettings.Development.json` and update with your local settings
2. The file contains sensitive data and is excluded from git via `.gitignore`

### Production Setup
1. Update `appsettings.json` with your production values
2. Replace all placeholder values:
   - `YOUR_SERVER`: Your database server
   - `YOUR_DB_USER`/`YOUR_DB_PASSWORD`: Database credentials
   - `your-email@gmail.com`/`YOUR_APP_PASSWORD`: SMTP settings
   - `admin@yourdomain.com`/`CHANGE_THIS_PASSWORD`: Admin credentials

### Environment Variables (Alternative)
You can also use environment variables instead of configuration files:
- `ConnectionStrings:DefaultConnection`
- `EmailSettings:SmtpUsername`
- `EmailSettings:SmtpPassword`
- `AdminSettings:AdminEmail`
- `AdminSettings:AdminPassword`

## Security Notes
- Never commit sensitive credentials to version control
- Use strong, unique passwords for production
- Consider using Azure Key Vault or similar for production secrets
- The development configuration file is automatically excluded from git

## Getting Started
1. Install .NET 8.0 SDK
2. Run `dotnet restore`
3. Update configuration files with your settings
4. Run `dotnet ef database update` to create the database
5. Run `dotnet run` to start the application
