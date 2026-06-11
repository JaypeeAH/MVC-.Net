# Compass Task Manager - Plugins & Packages Reference

## Overview
This document lists all NuGet packages (plugins) used in the CompassTaskManager application, their versions, purposes, and dependencies.

---

## ?? NuGet Packages Summary

**Total Packages:** 8 direct dependencies  
**Target Framework:** .NET 8.0 (net8.0-windows)  
**Package Manager:** NuGet  
**Project Type:** WPF Application

---

## 1. ?? LiveChartsCore.SkiaSharpView.WPF

**Version:** 2.0.0-rc2  
**Category:** Data Visualization / Charting  
**License:** MIT

### Purpose
Provides advanced charting and data visualization capabilities for WPF applications.

### Used For
- **Manager Analytics Dashboard** - Interactive trend charts
- **Incomplete Tasks Trend Chart** - Line charts with gradient fills
- **Category Breakdown Charts** - Horizontal bar charts
- **Interactive Data Visualizations** - Hover tooltips, animations

### Features Used
- Line charts with custom styling
- Bar charts (horizontal orientation)
- Hover tooltips
- Gradient fills
- Responsive charts
- Real-time data updates

### Dependencies
This package automatically includes:
- `LiveChartsCore` (core library)
- `LiveChartsCore.SkiaSharpView` (SkiaSharp rendering engine)
- `SkiaSharp` (2D graphics library)
- `HarfBuzzSharp` (text shaping engine)

### Files in Deployment
- `LiveChartsCore.dll`
- `LiveChartsCore.SkiaSharpView.dll`
- `LiveChartsCore.SkiaSharpView.WPF.dll`
- `SkiaSharp.dll`
- `HarfBuzzSharp.dll`
- `libSkiaSharp.dll` (native)
- `libHarfBuzzSharp.dll` (native)

### Documentation
- Website: https://livecharts.dev/
- GitHub: https://github.com/beto-rodriguez/LiveCharts2

---

## 2. ??? Microsoft.EntityFrameworkCore.SqlServer

**Version:** 8.0.11  
**Category:** ORM (Object-Relational Mapping) / Database  
**License:** MIT

### Purpose
Entity Framework Core database provider for Microsoft SQL Server.

### Used For
- Database connectivity to DBCompass SQL Server database
- LINQ queries for data retrieval
- Change tracking for data modifications
- Database migrations (if needed)

### Features Used
- SQL Server connectivity
- DbContext for data access
- Entity mapping to database tables
- Query optimization
- Parameterized queries (security)
- Connection pooling

### Models Mapped
- `LSW_Supervisor` - Supervisor information
- `LSW_TaskTemplates` - Task templates
- `LSW_Checklist` - Assigned and completed tasks
- `LSW_Volume` - Task volume metrics
- `ManagerAnalytics` - Analytics data

### Dependencies
- `Microsoft.EntityFrameworkCore` (core EF library)
- `Microsoft.Data.SqlClient` (SQL Server data provider)

### Files in Deployment
- `Microsoft.EntityFrameworkCore.dll`
- `Microsoft.EntityFrameworkCore.Abstractions.dll`
- `Microsoft.EntityFrameworkCore.Relational.dll`
- `Microsoft.EntityFrameworkCore.SqlServer.dll`
- `Microsoft.Data.SqlClient.dll`
- `Microsoft.Data.SqlClient.SNI.dll` (native)
- `sni.dll` (native)

### Documentation
- Website: https://learn.microsoft.com/ef/core/
- NuGet: https://www.nuget.org/packages/Microsoft.EntityFrameworkCore.SqlServer

---

## 3. ??? Microsoft.EntityFrameworkCore.Tools

**Version:** 8.0.11  
**Category:** Development Tools  
**License:** MIT

### Purpose
Design-time tools for Entity Framework Core (used during development).

### Used For
- Database migrations generation
- DbContext scaffolding
- Design-time validation
- Package Manager Console commands

### Features
- `Add-Migration` - Create database migrations
- `Update-Database` - Apply migrations
- `Scaffold-DbContext` - Generate models from existing database
- `Drop-Database` - Remove database
- `Script-Migration` - Generate SQL scripts

### Build Settings
```xml
<IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
<PrivateAssets>all</PrivateAssets>
```
- **IncludeAssets:** Included during build and runtime
- **PrivateAssets:** Not included in published output (development-only)

### Note
This package is primarily used during development and is not deployed to production.

### Documentation
- Website: https://learn.microsoft.com/ef/core/cli/

---

## 4. ?? Microsoft.Extensions.Configuration.Json

**Version:** 10.0.2  
**Category:** Configuration Management  
**License:** MIT

### Purpose
Provides JSON file configuration provider for .NET applications.

### Used For
- Reading `appsettings.json` configuration file
- Managing database connection strings
- Application settings management
- Environment-specific configurations

### Configuration File
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=DBCompass;..."
  }
}
```

### Features Used
- JSON file parsing
- Configuration binding
- Hierarchical configuration
- Reload on file change

### Related Classes
- `ConfigurationHelper.cs` - Configuration management helper
- `CompassDbContext.cs` - Uses connection string from configuration

### Dependencies
- `Microsoft.Extensions.Configuration`
- `Microsoft.Extensions.Configuration.Abstractions`
- `Microsoft.Extensions.Configuration.FileExtensions`

### Files in Deployment
- `Microsoft.Extensions.Configuration.dll`
- `Microsoft.Extensions.Configuration.Abstractions.dll`
- `Microsoft.Extensions.Configuration.Json.dll`
- `Microsoft.Extensions.Configuration.FileExtensions.dll`

### Documentation
- Website: https://learn.microsoft.com/dotnet/core/extensions/configuration

---

## 5. ?? Microsoft.Extensions.DependencyInjection

**Version:** 10.0.2  
**Category:** Dependency Injection / IoC Container  
**License:** MIT

### Purpose
Built-in dependency injection container for .NET applications.

### Used For
- Service registration and resolution
- Dependency injection throughout the application
- Service lifetime management (Singleton, Scoped, Transient)
- Loose coupling between components

### Services Registered
- `TaskService` - Task management operations
- `DashboardService` - Dashboard data operations
- `SupervisorService` - Supervisor management operations
- `CompassDbContext` - Database context

### Lifetimes Used
- **Singleton:** Services that live for the application lifetime
- **Transient:** New instance created each time

### Features Used
- Constructor injection
- Service provider pattern
- Automatic disposal of disposable services

### Files in Deployment
- `Microsoft.Extensions.DependencyInjection.dll`
- `Microsoft.Extensions.DependencyInjection.Abstractions.dll`

### Documentation
- Website: https://learn.microsoft.com/dotnet/core/extensions/dependency-injection

---

## 6. ?? Microsoft.Extensions.Logging

**Version:** 10.0.2  
**Category:** Logging Framework  
**License:** MIT

### Purpose
Provides logging abstractions and implementations for .NET applications.

### Used For
- Application logging
- Error tracking
- Debugging information
- Performance monitoring

### Features Available
- Structured logging
- Multiple log levels (Trace, Debug, Info, Warning, Error, Critical)
- Multiple logging providers support
- Scoped logging

### Usage in Application
- Error handling in services
- Database operation logging
- User action tracking
- Exception logging

### Log Levels
```csharp
LogLevel.Trace     // Detailed diagnostic information
LogLevel.Debug     // Development debugging
LogLevel.Information // General application flow
LogLevel.Warning   // Abnormal or unexpected events
LogLevel.Error     // Errors and exceptions
LogLevel.Critical  // Critical failures
```

### Files in Deployment
- `Microsoft.Extensions.Logging.dll`
- `Microsoft.Extensions.Logging.Abstractions.dll`

### Documentation
- Website: https://learn.microsoft.com/dotnet/core/extensions/logging

---

## 7. ?? System.Data.SqlClient

**Version:** 4.9.0  
**Category:** Database Connectivity (Legacy)  
**License:** MIT

### Purpose
Legacy SQL Server data provider (older ADO.NET provider).

### Used For
- Direct SQL queries (if any)
- Compatibility with older code
- Low-level database operations

### Note
This is the older SQL Server provider. Modern applications should use `Microsoft.Data.SqlClient` instead, which is included as a dependency of Entity Framework Core.

### Comparison
| Feature | System.Data.SqlClient | Microsoft.Data.SqlClient |
|---------|----------------------|--------------------------|
| Status | Maintenance mode | Active development |
| Features | Limited | Latest SQL Server features |
| Performance | Good | Better |
| Security | Updates only | Active security patches |

### Recommendation
Consider removing this package if not explicitly used, as `Microsoft.Data.SqlClient` (included with EF Core) is the modern replacement.

### Files in Deployment
- `System.Data.SqlClient.dll`

### Documentation
- Website: https://learn.microsoft.com/dotnet/api/system.data.sqlclient

---

## 8. ?? System.DirectoryServices.AccountManagement

**Version:** 10.0.2  
**Category:** Active Directory / User Management  
**License:** MIT

### Purpose
Provides access to Active Directory and Windows user account information.

### Used For
- **Automatic Windows Authentication** - Detecting current Windows user
- **Email Detection** - Getting user email from Active Directory
- **User Information** - Retrieving display name, department, etc.

### Features Used
- `UserPrincipal.Current` - Get current logged-in Windows user
- Email address retrieval from AD
- Display name retrieval
- User property access

### Implementation
```csharp
// CurrentUserHelper.cs
using (var context = new PrincipalContext(ContextType.Domain))
{
    UserPrincipal user = UserPrincipal.Current;
    string email = user.EmailAddress;
    string displayName = user.DisplayName;
}
```

### Security
- Uses Windows Integrated Authentication
- No credentials stored in code
- Leverages existing Windows session
- Domain authentication

### Files in Deployment
- `System.DirectoryServices.AccountManagement.dll`
- `System.DirectoryServices.dll`

### Documentation
- Website: https://learn.microsoft.com/dotnet/api/system.directoryservices.accountmanagement

---

## ?? Package Dependencies Tree

```
CompassTaskManager (Main Application)
?
??? LiveChartsCore.SkiaSharpView.WPF (2.0.0-rc2)
?   ??? LiveChartsCore
?   ??? LiveChartsCore.SkiaSharpView
?   ??? SkiaSharp (2D graphics)
?   ??? HarfBuzzSharp (text rendering)
?
??? Microsoft.EntityFrameworkCore.SqlServer (8.0.11)
?   ??? Microsoft.EntityFrameworkCore (8.0.11)
?   ??? Microsoft.EntityFrameworkCore.Relational (8.0.11)
?   ??? Microsoft.Data.SqlClient (5.x)
?
??? Microsoft.EntityFrameworkCore.Tools (8.0.11)
?   ??? (Development-only, not deployed)
?
??? Microsoft.Extensions.Configuration.Json (10.0.2)
?   ??? Microsoft.Extensions.Configuration (10.0.2)
?   ??? Microsoft.Extensions.Configuration.FileExtensions (10.0.2)
?
??? Microsoft.Extensions.DependencyInjection (10.0.2)
?   ??? Microsoft.Extensions.DependencyInjection.Abstractions (10.0.2)
?
??? Microsoft.Extensions.Logging (10.0.2)
?   ??? Microsoft.Extensions.Logging.Abstractions (10.0.2)
?
??? System.Data.SqlClient (4.9.0)
?   ??? (Legacy SQL Server provider)
?
??? System.DirectoryServices.AccountManagement (10.0.2)
    ??? System.DirectoryServices
```

---

## ?? Package Statistics

### By Category
| Category | Count | Packages |
|----------|-------|----------|
| Database/ORM | 2 | Entity Framework Core (2 packages) |
| Data Visualization | 1 | LiveCharts |
| Configuration | 1 | Configuration.Json |
| Dependency Injection | 1 | DependencyInjection |
| Logging | 1 | Logging |
| Active Directory | 1 | DirectoryServices |
| Legacy Database | 1 | System.Data.SqlClient |

### By Publisher
| Publisher | Count | Packages |
|-----------|-------|----------|
| Microsoft | 6 | EF Core, Configuration, DI, Logging, AD, SqlClient |
| Third-Party | 1 | LiveCharts |

### Version Distribution
| Version Pattern | Count | Packages |
|----------------|-------|----------|
| 10.0.2 | 4 | Configuration, DI, Logging, AD |
| 8.0.11 | 2 | EF Core packages |
| 4.9.0 | 1 | System.Data.SqlClient |
| 2.0.0-rc2 | 1 | LiveCharts |

---

## ?? Native DLLs Included

These native (unmanaged) DLLs are required and included in the deployment:

### Graphics & Rendering
1. **libSkiaSharp.dll** (9.14 MB)
   - 2D graphics rendering engine
   - Used by LiveCharts for chart rendering

2. **libHarfBuzzSharp.dll** (1.53 MB)
   - Text shaping and rendering
   - Font rendering support

### WPF Native Components
3. **D3DCompiler_47_cor3.dll** (4.69 MB)
   - DirectX HLSL compiler
   - GPU-accelerated graphics

4. **PresentationNative_cor3.dll** (1.18 MB)
   - WPF presentation layer
   - UI rendering support

5. **wpfgfx_cor3.dll** (1.86 MB)
   - WPF graphics framework
   - Visual rendering

6. **PenImc_cor3.dll** (0.15 MB)
   - Pen and ink support
   - Touch input handling

7. **vcruntime140_cor3.dll** (0.12 MB)
   - Visual C++ runtime
   - Required for native components

### SQL Server Connectivity
8. **Microsoft.Data.SqlClient.SNI.dll** (0.48 MB)
   - SQL Server Native Interface
   - Network protocols for SQL Server

9. **sni.dll** (0.15 MB)
   - SQL Server Network Interface
   - Connection management

**Total Native DLLs:** 9 files (~17.2 MB)

---

## ?? Package Update Strategy

### Current Status
? All packages are on recent stable versions  
? Using .NET 8.0 (latest LTS)  
? EF Core 8.0.11 (latest stable)  
? Microsoft.Extensions 10.0.2 (latest)  
?? LiveCharts 2.0.0-rc2 (release candidate)

### Update Recommendations

#### High Priority
- **System.Data.SqlClient (4.9.0)**
  - Status: Legacy/Maintenance mode
  - Action: Remove if not explicitly used
  - Replacement: Already included via EF Core (Microsoft.Data.SqlClient)

#### Monitor
- **LiveChartsCore.SkiaSharpView.WPF (2.0.0-rc2)**
  - Status: Release Candidate
  - Action: Watch for stable 2.0.0 release
  - Note: RC versions are generally stable but monitor for breaking changes

#### Keep Updated
- **Entity Framework Core (8.0.11)**
  - Update to latest 8.0.x patches for security fixes
  - Check monthly for updates

- **Microsoft.Extensions.* (10.0.2)**
  - Update to latest 10.0.x for bug fixes
  - Check quarterly for updates

### Update Commands
```bash
# Check for updates
dotnet list package --outdated

# Update specific package
dotnet add package Microsoft.EntityFrameworkCore.SqlServer

# Update all packages (use with caution)
dotnet outdated --upgrade
```

---

## ?? Security Considerations

### Package Security
1. **Use Trusted Sources**
   - All packages are from official Microsoft or reputable sources
   - NuGet.org package validation

2. **Keep Updated**
   - Regular security patches via package updates
   - Monitor CVE announcements

3. **Vulnerability Scanning**
   ```bash
   # Scan for known vulnerabilities
   dotnet list package --vulnerable
   ```

### Current Security Status
? All packages from trusted sources  
? No known critical vulnerabilities  
? Active maintenance and updates  

---

## ?? Installation & Management

### Install All Packages
```bash
dotnet restore
```

### Add New Package
```bash
dotnet add package <PackageName>
```

### Update Package
```bash
dotnet add package <PackageName> --version <Version>
```

### Remove Package
```bash
dotnet remove package <PackageName>
```

### List All Packages
```bash
dotnet list package
```

### List Transitive Dependencies
```bash
dotnet list package --include-transitive
```

---

## ?? Build Impact

### Package Sizes in Output
| Package Category | Approximate Size |
|-----------------|------------------|
| LiveCharts + Dependencies | ~15 MB |
| Entity Framework Core | ~8 MB |
| Microsoft.Extensions | ~2 MB |
| SQL Server Providers | ~2 MB |
| Directory Services | ~1 MB |
| Native DLLs | ~17 MB |
| **Total Dependencies** | **~45 MB** |

### Self-Contained Build
- .NET 8 Runtime: ~113 MB
- Application Code: ~2 MB
- Dependencies: ~45 MB
- **Total:** ~160 MB (compressed to 73 MB in zip)

---

## ?? Optimization Opportunities

### Potential Removals
1. **System.Data.SqlClient**
   - Not needed if using EF Core exclusively
   - Savings: ~0.5 MB

### Potential Alternatives
1. **LiveCharts** (if size is critical)
   - Alternative: OxyPlot (smaller footprint)
   - Alternative: ScottPlot (faster rendering)
   - Trade-off: Less features, different API

### Trimming (Future Consideration)
```xml
<PropertyGroup>
  <PublishTrimmed>true</PublishTrimmed>
</PropertyGroup>
```
- Can reduce .NET runtime size by ~30-40%
- Requires careful testing (WPF has limitations)
- Not recommended for initial release

---

## ?? Package Support

### Official Support
- **Microsoft Packages:** Supported by Microsoft
- **LiveCharts:** Community support, active development

### Getting Help
- NuGet Package Pages: Documentation links
- GitHub Issues: For bug reports
- Stack Overflow: For usage questions
- Official Documentation: See links in each section

---

## ?? Additional Resources

### Package Managers
- NuGet.org: https://www.nuget.org/
- Package Explorer: https://github.com/NuGetPackageExplorer/NuGetPackageExplorer

### Tools
- **NuGet Package Explorer** - Examine package contents
- **dotnet-outdated** - Find outdated packages
- **Snyk** - Security vulnerability scanning

### Documentation
- .NET Package Management: https://learn.microsoft.com/nuget/
- Package Versioning: https://learn.microsoft.com/nuget/concepts/package-versioning

---

## ?? Quick Reference

### Package List (Copy-Paste Ready)
```xml
<PackageReference Include="LiveChartsCore.SkiaSharpView.WPF" Version="2.0.0-rc2" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.11" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="8.0.11" />
<PackageReference Include="Microsoft.Extensions.Configuration.Json" Version="10.0.2" />
<PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="10.0.2" />
<PackageReference Include="Microsoft.Extensions.Logging" Version="10.0.2" />
<PackageReference Include="System.Data.SqlClient" Version="4.9.0" />
<PackageReference Include="System.DirectoryServices.AccountManagement" Version="10.0.2" />
```

---

**Last Updated:** December 2024  
**Application Version:** 1.0.2 FINAL  
**Target Framework:** .NET 8.0 (net8.0-windows)  
**Total Packages:** 8 direct dependencies + transitive dependencies
