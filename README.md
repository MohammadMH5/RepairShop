```markdown
# RepairShop - Home Appliance & TV Repair Management System

A web-based management system for repair shops specializing in home appliances and televisions. Built with ASP.NET Core Razor Pages following Clean Architecture principles.

## Overview

RepairShop is a single-admin web application designed for small repair shop owners. It allows the shop owner to register and manage customers, record repair jobs with replaced parts and costs, track repair status, generate profit reports, and backup/restore the database. The system is intended for the shop owner only; no customer-facing portal is provided.

## Features

### Customer Management
- Create, edit, view, and delete customers
- Dual search: by name and by phone number (separate inputs)
- Autocomplete suggestions for names (minimum 3 characters)
- Prevent duplicate phone numbers
- View customer repair history

### Repair Management
- Register repair jobs with device details (type, brand, model)
- Dynamic parts table (add/remove rows in the browser)
- Automatic calculation of parts cost and total cost
- Four repair statuses: Received, InProgress, Completed, Delivered
- Automatic DeliveredDate tracking
- Filter repairs by status and search across multiple fields

### Profit Reporting
- Three report periods:
  - Weekly: Last 7 rolling days
  - Monthly: From the start of the current Persian month
  - Yearly: From the start of the current Persian year
- Metrics: total revenue, parts cost, labor cost, net profit
- Daily breakdown table
- Average revenue and profit per repair
- Persian (Jalali) date formatting

### Backup & Restore
- Manual backup creation
- Backup file listing with size and creation date
- Download backup files
- Restore from backup with two-step confirmation
- Delete old backups

### Security
- Cookie-based authentication
- PBKDF2 password hashing (100,000 iterations, SHA-256)
- Rate limiting on login (5 attempts per 5 minutes in production)
- HTTPS enforcement
- Anti-CSRF protection (built into Razor Pages)
- Admin password change functionality

## Architecture

The project follows Clean Architecture with four layers and one-way dependencies:

```
RepairShop.Web (Presentation - Razor Pages)
       |
       v
RepairShop.Infrastructure (Database, Services, Security)
       |
       v
RepairShop.Application (DTOs, Service Interfaces)
       |
       v
RepairShop.Domain (Entities, Enums - no dependencies)
```

### Layer Responsibilities

| Layer | Responsibility |
|-------|----------------|
| Domain | Business entities (Customer, Repair, RepairPart, Admin), enums (RepairStatus, ReportPeriod) |
| Application | DTOs, service interfaces, infrastructure contracts (IAppDbContext, IPasswordHasher, IBackupService) |
| Infrastructure | EF Core DbContext, entity configurations, service implementations, password hashing, backup service, database seeder |
| Web | Razor Pages, layout, static assets, application startup configuration |

Dependency Rule: Inner layers never reference outer layers.

## Technologies

- .NET 8 / ASP.NET Core
- Razor Pages (no MVC controllers)
- Entity Framework Core 8.0.34
- SQL Server Express
- Bootstrap 5 (RTL)
- Bootstrap Icons
- JavaScript (vanilla, fetch API)
- PBKDF2 (via System.Security.Cryptography)

## Prerequisites

- .NET 8 SDK
- SQL Server Express (or SQL Server Developer/Standard)
- Visual Studio 2022 (or VS Code with C# extension)
- dotnet-ef CLI tool version 8.0.34

## Getting Started

### 1. Clone the Repository

```bash
git clone <repository-url>
cd RepairShop
```

### 2. Install EF Core CLI Tool

```bash
dotnet tool install --global dotnet-ef --version 8.0.34
```

### 3. Configure Connection String

Open `RepairShop.Web/appsettings.json` and update the connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=RepairShopDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

### 4. Build the Solution

```bash
dotnet build
```

### 5. Run the Application

In Visual Studio: set `RepairShop.Web` as the Startup Project and press F5.

Or from the CLI:

```bash
cd RepairShop.Web
dotnet run
```

The application will automatically create the database, apply pending migrations, and seed the default admin user.

### 6. Login

- URL: https://localhost:7xxx
- Username: admin
- Password: Admin@123

Important: Change the default password immediately after the first login.

## Configuration

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=RepairShopDb;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "AdminSeed": {
    "Username": "admin",
    "Password": "Admin@123",
    "FullName": "System Administrator"
  },
  "Backup": {
    "FolderPath": "C:\\RepairShopBackups"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

### Configuration Keys

| Key | Description |
|-----|-------------|
| ConnectionStrings:DefaultConnection | SQL Server connection string |
| AdminSeed:Username | Default admin username (used only on first seed) |
| AdminSeed:Password | Default admin password (used only on first seed) |
| AdminSeed:FullName | Default admin display name |
| Backup:FolderPath | Directory where backup files are saved |

## Usage

### Dashboard
Shows summary statistics: total customers, today's repairs, in-progress repairs, today's revenue. Lists the 5 most recent repairs.

### Customers
- List: Search by name and/or phone with autocomplete
- Create: Enter name, phone, address, and notes
- Edit: Update customer information
- Details: View customer info and repair history

### Repairs
- List: Filter by status and search across name, phone, device, brand
- Create: Select customer, enter device details, add parts dynamically, enter labor cost, total is calculated automatically
- Edit: Update repair info and replace parts
- Details: View full repair, change status, view cost breakdown

### Reports
- Select period (Weekly / Monthly / Yearly)
- View summary cards (revenue, parts cost, labor cost, net profit)
- View daily breakdown table

### Backup
- Create new backup
- View list of existing backups
- Download, restore, or delete backups

## Security

### Authentication
- Cookie-based authentication with HttpOnly, Secure, and SameSite=Strict flags
- Cookie expiration: 8 hours (or 30 days if Remember Me is selected)
- Automatic redirect to /Login for unauthenticated users

### Password Hashing
- Algorithm: PBKDF2 with SHA-256
- Iterations: 100,000
- Salt: 16 bytes per password (random)
- Key size: 32 bytes
- Storage format: {iterations}.{salt}.{hash} (Base64 encoded)

### Rate Limiting
- Login endpoint: 5 attempts per 5 minutes (production)
- Development mode allows more attempts for testing

### Other Protections
- HTTPS enforced via HSTS
- Anti-CSRF tokens on all forms (automatic in Razor Pages)
- Authorization required on all pages except /Login

### Recommendations for Production
- Change the default admin password
- Use a real SSL certificate (e.g., Let's Encrypt)
- Configure a strong database password
- Enable automatic backups
- Review rate limiting thresholds

## Backup & Restore

### How It Works
Backups are created using SQL Server's native BACKUP DATABASE command and stored as .bak files in the configured folder.

### Process
1. Navigate to Backup from the sidebar
2. Click Create New Backup
3. The file is saved with a timestamp (e.g., RepairShopDb_20241122_143000.bak)

### Restore
1. Click the Restore button next to a backup
2. Confirm the action (type RESTORE to proceed)
3. Restart the application after restore completes

Warning: Restoring overwrites the current database. Create a fresh backup before restoring.

### Storage Location
Default: C:\RepairShopBackups (configurable via appsettings.json).

Note: SQL Server service account must have write access to the backup folder.

## Project Structure

```
RepairShop/
├── RepairShop.Domain/
│   ├── Common/
│   │   └── BaseEntity.cs
│   ├── Entities/
│   │   ├── Admin.cs
│   │   ├── Customer.cs
│   │   ├── Repair.cs
│   │   └── RepairPart.cs
│   └── Enums/
│       ├── RepairStatus.cs
│       └── ReportPeriod.cs
│
├── RepairShop.Application/
│   ├── Common/
│   │   ├── Interfaces/
│   │   │   ├── IAppDbContext.cs
│   │   │   ├── IPasswordHasher.cs
│   │   │   └── IBackupService.cs
│   │   └── Models/
│   │       └── PagedResult.cs
│   ├── DTOs/
│   │   ├── Auth/
│   │   ├── Customers/
│   │   ├── Repairs/
│   │   └── Reports/
│   └── Services/
│       └── Interfaces/
│           ├── IAuthService.cs
│           ├── ICustomerService.cs
│           ├── IRepairService.cs
│           └── IReportService.cs
│
├── RepairShop.Infrastructure/
│   ├── Persistence/
│   │   ├── AppDbContext.cs
│   │   ├── Configurations/
│   │   ├── Migrations/
│   │   └── Seed/
│   │       └── DbSeeder.cs
│   ├── Security/
│   │   └── PasswordHasher.cs
│   ├── Backup/
│   │   └── BackupService.cs
│   ├── Services/
│   │   ├── AuthService.cs
│   │   ├── CustomerService.cs
│   │   ├── RepairService.cs
│   │   └── ReportService.cs
│   └── DependencyInjection.cs
│
└── RepairShop.Web/
    ├── Pages/
    │   ├── Shared/
    │   │   └── _Layout.cshtml
    │   ├── Customers/
    │   ├── Repairs/
    │   ├── Reports/
    │   ├── Backup/
    │   ├── Index.cshtml
    │   ├── Login.cshtml
    │   └── ChangePassword.cshtml
    ├── wwwroot/
    │   ├── css/site.css
    │   ├── js/parts-table.js
    │   └── lib/
    ├── Program.cs
    └── appsettings.json
```

## Database

### Tables

| Table | Description |
|-------|-------------|
| Admins | System administrator (single record) |
| Customers | Customer records |
| Repairs | Repair jobs |
| RepairParts | Parts used in each repair |
| __EFMigrationsHistory | EF Core migration tracking |

### Relationships

- Customer to Repairs: One-to-many
- Repair to RepairParts: One-to-many (Cascade delete)
- Customer to Repairs: Restrict delete (cannot delete customer with repairs)

### Adding New Migrations

```bash
dotnet ef migrations add MigrationName \
  --project RepairShop.Infrastructure\RepairShop.Infrastructure.csproj \
  --startup-project RepairShop.Web\RepairShop.Web.csproj \
  --output-dir Persistence\Migrations
```

Migrations are applied automatically at application startup via db.Database.MigrateAsync().

## Deployment Notes

### For Local Use
The application works out of the box with SQL Server Express on localhost.

### For Internet Deployment
1. Install IIS and the .NET 8 Hosting Bundle
2. Publish the project:

```bash
dotnet publish -c Release -o ./publish
```

3. Create an IIS site pointing to the publish folder
4. Configure SSL with a real certificate (e.g., Let's Encrypt via win-acme)
5. Update appsettings.json:
   - Change ConnectionStrings:DefaultConnection to point to the production server
   - Set AdminSeed:Password to a strong password
   - Update Backup:FolderPath to a path with adequate disk space
6. Set ASPNETCORE_ENVIRONMENT to Production
7. Configure SQL Server to accept remote connections and enable backups to the backup folder

### Important Production Checklist
- [ ] Change default admin password
- [ ] Use HTTPS only (never HTTP)
- [ ] Configure real SSL certificate
- [ ] Set up automatic backups (Windows Task Scheduler + SQL Agent)
- [ ] Restrict SQL Server access to application server only
- [ ] Enable Windows Firewall rules
- [ ] Monitor application logs
- [ ] Plan regular database backups (daily/weekly)

## License

This project was developed for educational and practical purposes. Feel free to use and modify it as needed.

## Support

For questions or issues, please refer to the project documentation or contact the developer.

---

Version: 1.0.0
Framework: .NET 8
Database: SQL Server Express
```
