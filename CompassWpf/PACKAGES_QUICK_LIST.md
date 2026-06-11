# Compass Task Manager - Quick Package List

## ?? Direct NuGet Package Dependencies

### 1. LiveChartsCore.SkiaSharpView.WPF (2.0.0-rc2)
**Purpose:** Interactive charts and data visualizations  
**Used For:** Analytics dashboard, trend charts, bar charts  
**Size Impact:** ~15 MB (with native graphics libraries)

### 2. Microsoft.EntityFrameworkCore.SqlServer (8.0.11)
**Purpose:** SQL Server database access via Entity Framework Core  
**Used For:** All database operations, LINQ queries, data management  
**Size Impact:** ~8 MB

### 3. Microsoft.EntityFrameworkCore.Tools (8.0.11)
**Purpose:** EF Core development tools (design-time only)  
**Used For:** Database migrations, scaffolding (not deployed)  
**Size Impact:** 0 MB (development only)

### 4. Microsoft.Extensions.Configuration.Json (10.0.2)
**Purpose:** JSON configuration file support  
**Used For:** Reading appsettings.json, managing connection strings  
**Size Impact:** ~0.5 MB

### 5. Microsoft.Extensions.DependencyInjection (10.0.2)
**Purpose:** Dependency injection container  
**Used For:** Service registration, IoC pattern implementation  
**Size Impact:** ~0.5 MB

### 6. Microsoft.Extensions.Logging (10.0.2)
**Purpose:** Logging framework  
**Used For:** Error logging, debugging, application monitoring  
**Size Impact:** ~0.5 MB

### 7. System.Data.SqlClient (4.9.0)
**Purpose:** Legacy SQL Server data provider  
**Used For:** (Legacy compatibility - consider removing)  
**Size Impact:** ~0.5 MB  
**Note:** ?? Redundant - Microsoft.Data.SqlClient included via EF Core

### 8. System.DirectoryServices.AccountManagement (10.0.2)
**Purpose:** Active Directory and Windows authentication  
**Used For:** Auto-detecting Windows user, getting email from AD  
**Size Impact:** ~1 MB

---

## ?? Summary Table

| # | Package Name | Version | Category | Critical? |
|---|-------------|---------|----------|-----------|
| 1 | LiveChartsCore.SkiaSharpView.WPF | 2.0.0-rc2 | Charts/UI | ? Yes |
| 2 | Microsoft.EntityFrameworkCore.SqlServer | 8.0.11 | Database | ? Yes |
| 3 | Microsoft.EntityFrameworkCore.Tools | 8.0.11 | Development | ? Dev Only |
| 4 | Microsoft.Extensions.Configuration.Json | 10.0.2 | Config | ? Yes |
| 5 | Microsoft.Extensions.DependencyInjection | 10.0.2 | DI | ? Yes |
| 6 | Microsoft.Extensions.Logging | 10.0.2 | Logging | ? Yes |
| 7 | System.Data.SqlClient | 4.9.0 | Database | ?? Legacy |
| 8 | System.DirectoryServices.AccountManagement | 10.0.2 | Auth | ? Yes |

---

## ??? Native DLLs (9 files, ~17 MB total)

### Graphics & Charts
- `libSkiaSharp.dll` (9.14 MB) - 2D graphics engine
- `libHarfBuzzSharp.dll` (1.53 MB) - Text rendering
- `D3DCompiler_47_cor3.dll` (4.69 MB) - DirectX compiler
- `wpfgfx_cor3.dll` (1.86 MB) - WPF graphics
- `PresentationNative_cor3.dll` (1.18 MB) - WPF presentation
- `PenImc_cor3.dll` (0.15 MB) - Touch/Pen input

### SQL Server
- `Microsoft.Data.SqlClient.SNI.dll` (0.48 MB) - SQL Native Interface
- `sni.dll` (0.15 MB) - SQL Network Interface

### Runtime
- `vcruntime140_cor3.dll` (0.12 MB) - Visual C++ runtime

---

## ?? Quick Commands

### Restore All Packages
```bash
dotnet restore
```

### List Packages
```bash
dotnet list package
```

### Check for Updates
```bash
dotnet list package --outdated
```

### Check for Vulnerabilities
```bash
dotnet list package --vulnerable
```

---

## ?? Recommendations

1. **Remove System.Data.SqlClient** - Not needed, redundant with EF Core
2. **Monitor LiveCharts** - Currently using RC version, watch for stable 2.0.0
3. **Keep Updated** - Check monthly for security patches
4. **Consider Alternatives** - If size matters, explore lighter charting libraries

---

## ?? Total Size Breakdown

```
.NET 8 Runtime (self-contained)  ~113 MB
Application Code                  ~2 MB
NuGet Packages (managed)         ~28 MB
Native DLLs                      ~17 MB
????????????????????????????????????????
Total Application Size           ~160 MB
Compressed (in ZIP)              ~73 MB
```

---

**For detailed information, see PLUGINS_AND_PACKAGES.md**
