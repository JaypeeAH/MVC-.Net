# CHII Project Management System

## ?? Overview

A comprehensive ASP.NET Core MVC project management application with integrated Scrum functionality, featuring a modern Fluent UI design inspired by Microsoft Loop. This application provides full project management capabilities including user stories, sprint planning, holiday management, and role-based access control.

## ? Key Features

### 1. Project Management
- **CRUD Operations**: Create, read, update, and delete projects
- **User Stories**: Add and manage user stories as subtasks within projects
- **MoSCoW Prioritization**: 
  - Must Have
  - Should Have
  - Could Have
  - Won't Have
- **Custom Columns**: Admins can dynamically add custom columns to projects and subtasks
- **Comments System**: Add comments and updates to projects and user stories with full history tracking
- **Status Tracking**: Monitor project status (On Track, At Risk, Delayed, Completed)

### 2. Scrum Integration
- **Sprint Planning**: Create and manage sprints with automatic working day calculation
- **User Story Management**:
  - Story points estimation
  - Priority levels (1-5)
  - Status tracking (To Do, In Progress, Done)
  - Team member assignment
- **Timeline Visualization**: Automatic timeline calculation based on Scrum inputs
- **Capacity Planning**: Sprint capacity calculation factoring in holidays and weekends

### 3. Holiday & Weekend Management
- **Philippine Holidays**: Pre-populated with all national holidays
  - New Year's Day, Maundy Thursday, Good Friday, Araw ng Kagitingan
  - Labor Day, Independence Day, Ninoy Aquino Day, National Heroes Day
  - Bonifacio Day, Christmas Day, Rizal Day
- **US Federal Holidays**: Pre-populated with all federal holidays
  - MLK Day, Presidents Day, Memorial Day, Juneteenth
  - Independence Day, Labor Day, Columbus Day, Veterans Day
  - Thanksgiving, Christmas Day
- **Weekend Exclusion**: Automatically exclude Saturdays and Sundays from calculations
- **Custom Holidays**: Admins can add/edit/remove company-specific holidays
- **Working Days Calculator**: Automatically calculate actual working days for sprints
- **Holiday Calendar View**: Visual calendar with color-coded holidays

### 4. User Management & Role Administration
- **Two-Tier Role System**:
  - **Admin**: Full system access, user management, holiday configuration
  - **User**: Limited to assigned projects and personal tasks
- **User Operations** (Admin only):
  - Create new users with secure password requirements
  - Edit user profiles and role assignments
  - Activate/deactivate user accounts
  - Reset passwords
  - View role change audit trail
- **Security Features**:
  - Password complexity validation (8+ chars, uppercase, lowercase, number, special char)
  - Account lockout after 5 failed attempts
  - Session timeout after 30 minutes
  - CSRF protection on all forms
  - Cannot delete or demote last admin

### 5. Dashboard & Reporting
- **Overview Dashboard**:
  - Project statistics (Total, On Track, At Risk, Delayed)
  - User story statistics (To Do, In Progress, Done)
  - Recent projects listing
  - Active sprints overview
  - Upcoming holidays display
- **Visual Indicators**: Color-coded status badges and progress indicators
- **Quick Actions**: Direct links to create projects and manage tasks

### 6. Modern UI Design
- **Fluent UI**: Microsoft Fluent design system components
- **Animated Hero Banner**: Engaging home page with gradient backgrounds
- **Responsive Layout**: Mobile-friendly design with Bootstrap 5
- **Card-Based Layouts**: Clean, modern card layouts for data display
- **Purple Accent Theme**: Professional purple color scheme throughout

## ??? Technical Stack

### Backend
- **Framework**: ASP.NET Core MVC 8.0
- **Database**: SQL Server Express with Entity Framework Core 8.0
- **Authentication**: ASP.NET Core Identity
- **ORM**: Entity Framework Core with Code-First approach

### Frontend
- **UI Framework**: Bootstrap 5
- **Icons**: Fluent UI Icons
- **JavaScript**: jQuery for client-side interactions
- **Validation**: jQuery Validation with unobtrusive validation

### Security
- **Password Hashing**: ASP.NET Core Identity (PBKDF2)
- **CSRF Protection**: Anti-forgery tokens
- **SQL Injection Prevention**: Parameterized queries via EF Core
- **XSS Prevention**: Automatic HTML encoding
- **Role-Based Authorization**: Controller/action level security

## ?? Database Schema

### Core Entities
- **ApplicationUser**: Extended Identity user with custom properties
- **Project**: Project information and metadata
- **UserStory**: User stories with MoSCoW prioritization
- **Sprint**: Sprint details with working day calculations
- **Comment**: Polymorphic comments for projects/user stories
- **Holiday**: Holiday definitions with recurrence support
- **CustomColumn**: Dynamic column definitions
- **UserRoleAudit**: Audit trail for role changes
- **WorkingDayConfiguration**: Organization-level settings

### Relationships
- Projects ? UserStories (One-to-Many)
- Projects ? Sprints (One-to-Many)
- Projects ? Comments (One-to-Many)
- UserStories ? Comments (One-to-Many)
- Users ? UserStories (One-to-Many, Assigned)
- Sprints ? UserStories (One-to-Many)

## ?? Getting Started

### Prerequisites
- .NET 8.0 SDK or later
- SQL Server Express (or SQL Server)
- Visual Studio 2022 or VS Code

### Installation

1. **Clone the repository** (if applicable)
```bash
   git clone <repository-url>
   cd CHIIProjectManagement
   ```

2. **Update Connection String**
   - Open `appsettings.json`
   - Update the connection string to match your SQL Server instance:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Data Source=localhost\\SQLEXPRESS;Initial Catalog=ProjectManagementDB;User Id=sa;Password=YourPassword;TrustServerCertificate=True"
   }
   ```

3. **Restore NuGet Packages**
   ```bash
   cd CHIIProjectManagement.NET
   dotnet restore
   ```

4. **Apply Database Migrations**
   ```bash
   dotnet ef database update
   ```
   This will:
   - Create the database
   - Create all tables and relationships
   - Seed default working day configuration
   - Create default admin user

5. **Run the Application**
   ```bash
   dotnet run
   ```
   or press F5 in Visual Studio

6. **Access the Application**
   - Open browser to `https://localhost:5001` or `http://localhost:5000`
   - Login with default admin credentials:
     - **Email**: admin@chiipms.com
     - **Password**: Admin@123

### First Steps After Installation

1. **Change Default Admin Password**
   - Login with default credentials
   - Go to Profile ? Change Password
   - Set a secure password

2. **Create Additional Users** (Admin only)
   - Navigate to User Management
   - Click "+ Add User"
 - Fill in user details and assign role

3. **Configure Holiday Preferences**
   - Holidays for 2024 and 2025 are pre-seeded
   - Admins can add custom company holidays as needed

4. **Create Your First Project**
   - Go to Projects
   - Click "+ Create Project"
   - Fill in project details
   - Start adding user stories

## ?? Project Structure

```
CHIIProjectManagement.NET/
??? Controllers/
?   ??? AccountController.cs  # Authentication & user account
?   ??? DashboardController.cs  # Main dashboard
?   ??? ProjectsController.cs # Project management
?   ??? UserManagementController.cs   # User administration (Admin)
??? Data/
?   ??? ApplicationDbContext.cs       # EF Core DbContext
??? Models/
?   ??? ApplicationUser.cs      # Extended Identity user
?   ??? Project.cs                    # Project entity
?   ??? UserStory.cs          # User story entity
?   ??? Sprint.cs         # Sprint entity
?   ??? Comment.cs       # Comment entity
?   ??? Holiday.cs     # Holiday entity
?   ??? CustomColumn.cs               # Custom column definition
?   ??? UserRoleAudit.cs          # Role change audit
?   ??? WorkingDayConfiguration.cs    # Organization settings
??? Services/
?   ??? HolidayService.cs            # Holiday management service
?   ??? UserService.cs           # User management service
??? ViewModels/
?   ??? AccountViewModels.cs          # Login, Register, etc.
?   ??? UserViewModels.cs        # User management VMs
?   ??? ProjectViewModels.cs          # Project VMs
?   ??? UserStoryViewModels.cs        # User story VMs
??? Views/
?   ??? Account/           # Login, Register, Profile
?   ??? Dashboard/      # Dashboard view
?   ??? Projects/     # Project views
?   ??? UserManagement/             # User management views
?   ??? Shared/   # Layout and shared views
??? wwwroot/          # Static files (CSS, JS, images)
??? Migrations/   # EF Core migrations
??? Program.cs   # Application entry point
??? appsettings.json        # Configuration settings
```

## ?? Default Credentials

**Admin Account** (created automatically on first run):
- Email: `admin@chiipms.com`
- Password: `Admin@123`

**?? Important**: Change this password immediately after first login!

## ?? UI Features

### Color Scheme
- Primary: `#8661C5` (Purple)
- Secondary: `#6A4C93` (Dark Purple)
- Background: `#F5F5F5` (Light Gray)
- Card Background: `#FFFFFF` (White)

### Components
- **Cards**: Shadow-sm borders with rounded corners
- **Badges**: Color-coded status indicators
- **Buttons**: Primary purple with hover effects
- **Forms**: Clean, labeled inputs with validation
- **Navigation**: Top navbar with role-based menu items

## ?? Usage Examples

### Creating a Project
1. Navigate to Projects ? Create Project
2. Enter project name and description
3. Set start and end dates
4. Select initial status
5. Click "Create Project"

### Adding User Stories
1. Open project details
2. Click "+ Add User Story"
3. Enter story details
4. Set MoSCoW priority
5. Assign story points
6. Assign to team member
7. Save

### Planning a Sprint
1. Go to project details
2. Click "+ Create Sprint"
3. Set sprint dates
4. System automatically calculates working days
5. Add user stories to sprint
6. Start sprint

### Managing Users (Admin)
1. Navigate to User Management
2. Click "+ Add User"
3. Fill in user details
4. Assign role (Admin/User)
5. Set initial password
6. Activate/Deactivate as needed

## ?? Configuration

### Database Configuration
Edit `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Your-Connection-String-Here"
  }
}
```

### Working Days Configuration
Configured in database via `WorkingDayConfiguration` table:
- Saturday/Sunday as working days
- Default work hours per day
- Holiday calendar preferences

### Session Timeout
Default: 30 minutes (configurable in `Program.cs`)

### Password Requirements
- Minimum 8 characters
- At least one uppercase letter
- At least one lowercase letter
- At least one number
- At least one special character

## ?? Troubleshooting

### Database Connection Issues
- Verify SQL Server is running
- Check connection string in `appsettings.json`
- Ensure SQL Server authentication is enabled
- Verify firewall settings

### Migration Issues
```bash
# Remove last migration
dotnet ef migrations remove

# Add new migration
dotnet ef migrations add MigrationName

# Update database
dotnet ef database update
```

### Cannot Login
- Verify database is created and seeded
- Check that default admin user exists
- Reset admin password via database if needed

## ?? Future Enhancements

- [ ] Gantt chart visualization
- [ ] Burndown charts for sprints
- [ ] Real-time updates with SignalR
- [ ] Export reports to PDF/Excel
- [ ] Email notifications
- [ ] Multi-language support
- [ ] Mobile app integration
- [ ] Advanced analytics dashboard
- [ ] Project templates
- [ ] Time tracking integration

## ?? License

This project is provided as-is for educational and commercial use.

## ?? Contributors

Developed as a comprehensive project management solution with Scrum integration.

## ?? Support

For issues and questions:
- Check the documentation
- Review troubleshooting section
- Contact your system administrator

---

**Version**: 1.0.0  
**Last Updated**: December 2024  
**Framework**: ASP.NET Core MVC 8.0  
**Database**: SQL Server Express
