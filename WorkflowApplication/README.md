# Workflow Application - Group Mailbox Case Management System

A comprehensive WPF desktop application for managing group mailbox emails with intelligent case assignment, workflow tracking, and built-in email response capability.

## ?? Features

### Core Functionality
- ? **Group Mailbox Integration** - Connect to Office 365/Outlook group mailbox via Microsoft Graph API
- ? **Case Management** - Convert emails to cases with full tracking and history
- ? **Auto-Assignment Rules** - Intelligent email routing based on configurable rules
- ? **Email Response** - Reply directly from the application with attachments
- ? **Workflow Tracking** - Complete case lifecycle from New ? Closed
- ? **Audit Trail** - Full history of assignments, status changes, and communications
- ? **Attachment Support** - Handle email attachments for both incoming and outgoing emails

### Assignment Rules Engine
- Create complex rules with multiple conditions (AND logic)
- Support for field matching: Subject, Body, Sender, Recipients (TO/CC)
- Operators: Contains, StartsWith, EndsWith, Equals, NotContains
- Priority-based rule evaluation (first match wins)
- Enable/disable rules without deletion
- Case-sensitive matching option
- Audit logging for all auto-assignments

### User Roles
- **Admin** - Full system access including settings and user management
- **Manager** - Access to rules, reports, and team management
- **Agent** - Handle assigned cases and respond to emails
- **Viewer** - Read-only access to cases

## ?? Prerequisites

### Required Software
1. **Visual Studio 2022** (or later) with .NET 8.0 SDK
2. **SQL Server** (Express edition or higher)
3. **SQL Server Management Studio (SSMS)**
4. **Azure AD App Registration** for Microsoft Graph API access

### Azure AD Setup
You need to register an application in Azure AD to access Microsoft Graph API:

1. Go to [Azure Portal](https://portal.azure.com)
2. Navigate to **Azure Active Directory** ? **App registrations**
3. Click **New registration**
4. Enter application name: "Workflow Application"
5. Set redirect URI (optional): `http://localhost`
6. Click **Register**

7. **Configure API Permissions**:
   - Go to **API permissions**
   - Click **Add a permission** ? **Microsoft Graph** ? **Application permissions**
   - Add these permissions:
     - `Mail.Read` - Read mail in all mailboxes
     - `Mail.ReadWrite` - Read and write mail in all mailboxes
     - `Mail.Send` - Send mail as any user
     - `User.Read.All` - Read all users' basic profiles
   - Click **Grant admin consent** for your organization

8. **Create Client Secret**:
   - Go to **Certificates & secrets**
   - Click **New client secret**
   - Add description: "Workflow App Secret"
   - Set expiration (recommend 24 months)
   - Click **Add**
   - **Copy the secret value immediately** (you won't be able to see it again)

9. **Note down these values**:
   - **Tenant ID** (from Overview page)
   - **Application (client) ID** (from Overview page)
   - **Client Secret** (from step 8)

## ?? Installation & Setup

### Step 1: Clone the Repository
```bash
cd C:\Users\your-username\source\repos
git clone <your-repo-url>
cd WorkflowApplication
```

### Step 2: Configure Database

1. Open **SQL Server Management Studio (SSMS)**
2. Connect to your SQL Server instance: `localhost\SQLEXPRESS`
3. Open the script: `Database/CreateDatabase.sql`
4. Execute the script (this will create the database and all tables)

### Step 3: Update Configuration

Edit `appsettings.json` with your settings:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=localhost\\SQLEXPRESS;Initial Catalog=WorkflowApplicationDB;Persist Security Info=True;User ID=sa;Password=YOUR_PASSWORD;Pooling=True;MultipleActiveResultSets=True;Encrypt=False;TrustServerCertificate=True"
  },
  "AzureAd": {
    "TenantId": "YOUR_TENANT_ID",
    "ClientId": "YOUR_CLIENT_ID",
    "ClientSecret": "YOUR_CLIENT_SECRET"
  },
  "MailboxSettings": {
    "GroupMailboxEmail": "GMB-CHIP-SDS-CelebrateAndAppreciate@cardinalhealth.com",
    "SyncIntervalMinutes": 5,
    "MaxEmailsPerSync": 50
  },
  "FileStorage": {
    "AttachmentsPath": "C:\\WorkflowApp\\Attachments",
    "MaxFileSizeMB": 25
  }
}
```

### Step 4: Restore NuGet Packages

Open the solution in Visual Studio:
```bash
# Navigate to project directory
cd WorkflowApplication

# Restore packages
dotnet restore
```

### Step 5: Build and Run

```bash
# Build the project
dotnet build

# Run the application
dotnet run
```

Or simply press **F5** in Visual Studio.

## ?? Usage Guide

### First Login
- **Username**: `admin`
- **Password**: (leave blank)

The application will create a default administrator account on first run.

### Initial Configuration (Admin Only)

1. **Configure Group Mailbox Connection**
   - Click **Settings** in the left menu
   - Enter your Azure AD credentials (Tenant ID, Client ID, Client Secret)
   - Enter group mailbox email address
   - Click **Save & Test Connection**

2. **Create Users**
   - Click **User Management**
   - Click **Add New User**
   - Fill in user details and assign role
   - Click **Create**

3. **Setup Assignment Rules**
   - Click **Assignment Rules**
   - Click **Create New Rule**
   - Add conditions (e.g., Subject contains "urgent")
   - Select user to auto-assign
   - Set priority
   - Click **Save**

### Daily Workflow

#### For Managers/Admins:
1. **Monitor Dashboard** - View unassigned cases and team workload
2. **Manual Assignment** - Assign cases to users from unassigned queue
3. **Review Rules** - Check auto-assignment effectiveness
4. **Generate Reports** - View metrics and performance data

#### For Agents:
1. **View My Cases** - See all assigned cases
2. **Open Case** - Double-click to view full email thread
3. **Compose Response**:
   - Click **Reply** button
   - Type your response
   - Add attachments if needed
   - Click **Send**
4. **Update Status** - Mark cases as InProgress, Resolved, or Closed
5. **Add Internal Notes** - Document case progress for team

### Auto-Sync
The application automatically syncs emails every 5 minutes (configurable). You can also click **Sync Now** at any time.

## ??? Project Structure

```
WorkflowApplication/
??? Data/
?   ??? WorkflowDbContext.cs          # Entity Framework DbContext
??? Database/
?   ??? CreateDatabase.sql            # SQL schema creation script
??? Models/                            # Database entity models
?   ??? User.cs
?   ??? Case.cs
?   ??? AssignmentRule.cs
?   ??? RuleCondition.cs
?   ??? CaseCommunication.cs
?   ??? ... (other models)
??? Services/                          # Business logic services
?   ??? GraphService.cs               # Microsoft Graph API integration
?   ??? CaseService.cs                # Case management
?   ??? AssignmentRulesService.cs     # Rules engine
?   ??? EmailSyncService.cs           # Background email sync
?   ??? UserService.cs                # User management
?   ??? SettingsService.cs            # Application settings
??? ViewModels/                        # MVVM ViewModels
?   ??? MainViewModel.cs
?   ??? LoginViewModel.cs
?   ??? ViewModelBase.cs
??? Views/                             # XAML UI files
?   ??? MainWindow.xaml
?   ??? LoginWindow.xaml
??? appsettings.json                   # Application configuration
??? App.xaml.cs                        # Application startup & DI
```

## ?? Configuration Options

### Database Connection String
Update in `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "YOUR_CONNECTION_STRING"
}
```

### Group Mailbox Email
Can be configured in:
- `appsettings.json` (static)
- Settings UI (dynamic, stored in database)

### Sync Interval
Adjust email sync frequency (in minutes):
```json
"MailboxSettings": {
  "SyncIntervalMinutes": 5
}
```

### Attachment Storage
Change local storage path:
```json
"FileStorage": {
  "AttachmentsPath": "C:\\WorkflowApp\\Attachments"
}
```

## ?? Database Schema

### Key Tables
- **Users** - Application users with roles
- **Cases** - Email cases/tickets
- **AssignmentRules** - Auto-assignment rule definitions
- **RuleConditions** - Individual rule conditions
- **CaseCommunications** - Email threads and responses
- **CaseAssignmentHistory** - Assignment audit trail
- **CaseStatusHistory** - Status change audit trail
- **MailboxSyncLog** - Email sync activity log

See `Database/CreateDatabase.sql` for complete schema.

## ??? Troubleshooting

### Cannot Connect to Group Mailbox
**Error**: "Failed to initialize Graph Service"

**Solutions**:
1. Verify Azure AD app registration is correct
2. Check that admin consent was granted for API permissions
3. Ensure Client Secret hasn't expired
4. Verify group mailbox email address is correct
5. Test credentials using Microsoft Graph Explorer

### Database Connection Errors
**Error**: "Cannot open database" or "Login failed"

**Solutions**:
1. Verify SQL Server is running
2. Check connection string in `appsettings.json`
3. Ensure SQL Server authentication is enabled
4. Verify user has appropriate permissions
5. Test connection in SSMS first

### Emails Not Syncing
**Solutions**:
1. Click **Sync Now** to manually trigger sync
2. Check **MailboxSyncLog** table for error messages
3. Verify Graph API permissions are correct
4. Check application logs in `%AppData%\WorkflowApp\Logs`
5. Ensure group mailbox has unread emails

### Auto-Assignment Not Working
**Solutions**:
1. Verify rules are **Active** (IsActive = 1)
2. Check rule conditions match email content
3. Review rule priority order
4. Check **CaseAssignmentHistory** for assignment attempts
5. Test rule with sample email content

## ?? Additional Features to Implement

The following features are designed but not yet implemented in this initial version:

- [ ] **Case Detail View** - Full case viewer with email thread
- [ ] **Email Response Composer** - Rich text editor for responses
- [ ] **Search & Filter** - Advanced case search functionality
- [ ] **Reports & Analytics** - Performance metrics and dashboards
- [ ] **User Management UI** - Admin interface for user CRUD
- [ ] **Settings UI** - Admin configuration panel
- [ ] **Notifications** - Toast notifications for new assignments
- [ ] **Bulk Operations** - Mass assign/update multiple cases
- [ ] **Email Templates** - Pre-built response templates
- [ ] **SLA Tracking** - Response time monitoring

## ?? Contributing

This is an internal enterprise application. For contributions, please contact the development team.

## ?? License

Proprietary - Cardinal Health Internal Use Only

## ?? Support

For support or questions:
- Email: your-support@cardinalhealth.com
- Teams: Workflow Application Support Channel

---

**Version**: 1.0.0  
**Last Updated**: 2024  
**Developed by**: [Your Name/Team]
