# Compass Task Manager - Deployment Guide

## ?? Complete Deployment Instructions

### Prerequisites
- .NET 8 Runtime installed on target machines
- Access to production SQL Server (WPEC5009SDSQL01)
- Windows 10/11 with domain credentials

---

## ?? Step 1: Building the Release Version

### Option A: Visual Studio (Recommended)

1. **Open Solution**
   ```
   Open CompassWpf.sln in Visual Studio 2022
   ```

2. **Change Configuration**
   - Top toolbar: Change "Debug" ? "Release"
   - Platform: "Any CPU"

3. **Clean Solution**
   ```
   Build ? Clean Solution
   ```

4. **Build Release**
   ```
   Build ? Build Solution
   ```

5. **Find Output**
   ```
   Location: CompassWpf\bin\Release\net8.0-windows\
   ```

### Option B: Command Line (dotnet CLI)

```powershell
# Navigate to project folder
cd C:\Path\To\CompassWpf

# Clean previous builds
dotnet clean --configuration Release

# Build release version
dotnet build --configuration Release

# Output location
# CompassWpf\bin\Release\net8.0-windows\
```

---

## ?? Step 2: Publish for Distribution

### Create Self-Contained Deployment

This creates a package with all dependencies included:

```powershell
# Framework-dependent (requires .NET 8 installed on target)
dotnet publish -c Release -r win-x64 --self-contained false

# Self-contained (includes .NET 8 runtime - larger file)
dotnet publish -c Release -r win-x64 --self-contained true

# Single file executable (all-in-one)
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

**Output Location:**
```
CompassWpf\bin\Release\net8.0-windows\win-x64\publish\
```

---

## ?? Step 3: Add Logo Files

### Required Files:

1. **Compass.png** (Already added)
   - Location: Project root folder
   - Size: 512x512px recommended
   - Format: PNG with transparency

2. **Compass.ico** (Create from PNG)
   
   **How to Create .ico file:**
   
   **Option A: Online Converter**
   - Visit: https://convertio.co/png-ico/
   - Upload Compass.png
   - Download Compass.ico
   - Place in project root folder

   **Option B: Using PowerShell**
   ```powershell
   # Install module (one-time)
   Install-Module -Name Convert-Image
   
   # Convert PNG to ICO
   Convert-Image -Path "Compass.png" -Destination "Compass.ico" -Size 256
   ```

3. **Verify Files in Project**
   ```
   CompassWpf/
   ??? Compass.png  ?
   ??? Compass.ico  ?
   ??? CompassWpf.csproj
   ??? ...
   ```

---

## ?? Step 4: Create Installer (Recommended)

### Option A: Using Inno Setup (Free, Professional)

1. **Download Inno Setup**
   - https://jrsoftware.org/isdl.php
   - Install on your machine

2. **Create Setup Script**
   
   Create file: `CompassInstaller.iss`

```pascal
[Setup]
AppName=Compass Task Manager
AppVersion=1.0.0
AppPublisher=Cardinal Health
AppPublisherURL=https://www.cardinalhealth.com
DefaultDirName={autopf}\CompassTaskManager
DefaultGroupName=Compass Task Manager
OutputDir=Installer
OutputBaseFilename=CompassTaskManager_Setup_v1.0.0
Compression=lzma2
SolidCompression=yes
SetupIconFile=Compass.ico
UninstallDisplayIcon={app}\CompassTaskManager.exe
WizardStyle=modern
PrivilegesRequired=admin

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional icons:"
Name: "startmenu"; Description: "Create a start menu shortcut"; GroupDescription: "Additional icons:"; Flags: unchecked

[Files]
Source: "bin\Release\net8.0-windows\win-x64\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs

[Icons]
Name: "{group}\Compass Task Manager"; Filename: "{app}\CompassTaskManager.exe"; IconFilename: "{app}\Compass.ico"
Name: "{userdesktop}\Compass Task Manager"; Filename: "{app}\CompassTaskManager.exe"; IconFilename: "{app}\Compass.ico"; Tasks: desktopicon
Name: "{userstartmenu}\Compass Task Manager"; Filename: "{app}\CompassTaskManager.exe"; IconFilename: "{app}\Compass.ico"; Tasks: startmenu

[Run]
Filename: "{app}\CompassTaskManager.exe"; Description: "Launch Compass Task Manager"; Flags: postinstall nowait skipifsilent
```

3. **Compile Installer**
   - Right-click `CompassInstaller.iss`
   - Select "Compile"
   - Output: `Installer\CompassTaskManager_Setup_v1.0.0.exe`

### Option B: Using ClickOnce (Simple, Auto-Updates)

In Visual Studio:
1. Right-click project ? Publish
2. Choose "ClickOnce"
3. Select publish location
4. Configure update settings
5. Publish

### Option C: ZIP File Distribution (Quick & Simple)

```powershell
# Create deployment package
$publishPath = "bin\Release\net8.0-windows\win-x64\publish"
$outputPath = "Deployment\CompassTaskManager_v1.0.0.zip"

# Compress files
Compress-Archive -Path "$publishPath\*" -DestinationPath $outputPath -Force
```

---

## ?? Step 5: Deployment Package Contents

### Essential Files:

```
CompassTaskManager/
??? CompassTaskManager.exe       ? Main application
??? CompassTaskManager.dll       ? Application logic
??? Compass.png                  ? Logo
??? Compass.ico                  ? Icon
??? appsettings.json             ? Configuration
??? *.dll                        ? Dependencies
??? runtimes/                    ? Native libraries
```

### Configuration File (appsettings.json)

**Important**: Update for production!

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=WPEC5009SDSQL01;Initial Catalog=DBCompassWpf;Persist Security Info=True;User ID=SA-CHIPCSSRp.WPSQL01;Password=KYM@fDm6BxAUWnWC;Pooling=True;Min Pool Size=5;Max Pool Size=100;MultipleActiveResultSets=True;Encrypt=False;TrustServerCertificate=True;Application Name=CompassWpf;Command Timeout=30;Connection Timeout=15"
  }
}
```

---

## ?? Step 6: Network Share Distribution

### Create Shared Folder

1. **Create folder on network**
   ```
   \\WPEC5009SDSQL01\Software\CompassTaskManager
   ```

2. **Set Permissions**
   - Read & Execute for all users
   - Modify for IT admins only

3. **Copy Files**
   ```powershell
   # Copy published files
   Copy-Item -Path "bin\Release\net8.0-windows\win-x64\publish\*" `
             -Destination "\\WPEC5009SDSQL01\Software\CompassTaskManager\" `
             -Recurse -Force
   ```

4. **Create Shortcut**
   
   Create on users' desktops:
   - Target: `\\WPEC5009SDSQL01\Software\CompassTaskManager\CompassTaskManager.exe`
   - Icon: Use Compass.ico
   - Start in: `\\WPEC5009SDSQL01\Software\CompassTaskManager\`

---

## ??? Step 7: Local Installation

### Installation Instructions for Users:

1. **Extract Files** (if using ZIP)
   ```
   Extract to: C:\Program Files\CompassTaskManager\
   ```

2. **Create Shortcut**
   - Right-click `CompassTaskManager.exe`
   - Send to ? Desktop (create shortcut)

3. **Pin to Start/Taskbar**
   - Right-click shortcut
   - Pin to Start / Pin to Taskbar

---

## ?? Step 8: Security & Permissions

### Required Permissions:

1. **Database Access**
   - Users need SELECT, INSERT, UPDATE permissions
   - Connection uses SA account (already configured)

2. **File System**
   - Read/Execute: Application folder
   - Write: User's AppData (for logs, if needed)

3. **Network**
   - Access to WPEC5009SDSQL01 (port 1433)
   - Corporate domain authentication

---

## ?? Step 9: Deployment Checklist

### Pre-Deployment:

- [ ] Database `DBCompassWpf` exists on WPEC5009SDSQL01
- [ ] All users added to `LSW_Supervisor` table
- [ ] Task templates populated
- [ ] Connection string verified
- [ ] Logo files (Compass.png, Compass.ico) present
- [ ] Release build successful
- [ ] Splash screen tested

### Deployment:

- [ ] Files copied to distribution location
- [ ] appsettings.json has production connection string
- [ ] Shortcuts created for users
- [ ] Icon appears correctly
- [ ] Splash screen loads with logo

### Post-Deployment:

- [ ] Test on at least 3 different user machines
- [ ] Verify database connectivity
- [ ] Confirm user authentication works
- [ ] Check task loading functionality
- [ ] Monitor for errors (first week)

---

## ?? Step 10: User Instructions

### Quick Start Guide for Users:

1. **Launch Application**
   - Double-click "Compass Task Manager" shortcut
   - Splash screen appears with logo
   - Automatic login with your credentials

2. **First Use**
   - Dashboard loads your tasks
   - Click "Load Daily Tasks" for today's assignments
   - Complete tasks as you work

3. **Daily Workflow**
   - Open app ? View today's tasks
   - Complete or mark incomplete
   - Add loadable tasks as needed

---

## ?? Step 11: Updates & Maintenance

### Deploying Updates:

1. **Version Number**
   ```xml
   <!-- In CompassWpf.csproj -->
   <Version>1.1.0</Version>
   ```

2. **Build New Release**
   ```powershell
   dotnet publish -c Release -r win-x64 --self-contained true
   ```

3. **Notify Users**
   - Send email with update instructions
   - Or: Replace files in network share

4. **Backup Strategy**
   ```powershell
   # Before updating
   Copy-Item -Path "\\Server\App\*" `
             -Destination "\\Server\Backups\CompassV1.0.0\" `
             -Recurse
   ```

---

## ?? Troubleshooting

### Common Issues:

#### 1. "Database Connection Error"
**Solution:**
- Verify user is on corporate network
- Check VPN connection
- Confirm SQL Server is accessible
- Test connection with SSMS

#### 2. "User Not Found"
**Solution:**
```sql
-- Add user to database
INSERT INTO LSW_Supervisor (Title, LSW_SupervisorName, LSW_IsActive)
VALUES ('user.email@cardinalhealth.com', 'User Name', 'Yes');
```

#### 3. ".NET Runtime Not Found"
**Solution:**
- Install .NET 8 Desktop Runtime
- Download: https://dotnet.microsoft.com/download/dotnet/8.0
- Or: Use self-contained deployment

#### 4. "Logo Not Showing"
**Solution:**
- Ensure Compass.png is in same folder as .exe
- Rebuild project with logo included
- Check Build Action = "Resource" in project file

---

## ?? Distribution Methods Comparison

| Method | Pros | Cons | Best For |
|--------|------|------|----------|
| **Inno Setup** | Professional, customizable, uninstaller | Requires admin rights | Production deployment |
| **ClickOnce** | Auto-updates, easy | Requires IIS/web server | Frequent updates |
| **Network Share** | Centralized, easy updates | Requires network access | Internal corporate |
| **ZIP File** | Simple, no installer | Manual updates | Quick distribution |
| **MSI Installer** | Group Policy deployment | Complex setup | Enterprise-wide |

---

## ?? Final Steps

### Ready to Deploy!

1. **Test Package**
   ```
   - Test on 2-3 machines
   - Verify all features work
   - Check performance
   ```

2. **Create Documentation**
   ```
   - User guide
   - FAQ document
   - Support contact info
   ```

3. **Plan Rollout**
   ```
   Phase 1: IT team (1 week)
   Phase 2: Pilot group (1 week)
   Phase 3: All users
   ```

4. **Support Plan**
   ```
   - Helpdesk ticket system
   - Email support
   - Quick reference guide
   ```

---

## ?? Support Information

**For Deployment Issues:**
- Contact: IT Support
- Email: support@cardinalhealth.com
- Documentation: See README.md

**For Database Issues:**
- Contact: Database Administrator
- Server: WPEC5009SDSQL01
- Database: DBCompassWpf

---

## ? Production Deployment Complete!

Your Compass Task Manager is now ready for enterprise deployment with:
- ? Professional logo and branding
- ? Modern splash screen
- ? Optimized performance
- ? Secure database connection
- ? Easy installation
- ? User-friendly interface

**Congratulations! ??**
