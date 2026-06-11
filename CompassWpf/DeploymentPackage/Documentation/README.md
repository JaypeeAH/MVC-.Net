# Compass Task Manager - WPF Application

## Overview
Compass Task Manager is a comprehensive daily task management application built with WPF (.NET 8) that helps supervisors and managers track and complete daily tasks efficiently. The application automatically detects the current Windows user and grants access based on their presence in the supervisor database.

## Features

### Authentication
- **Automatic Login**: No manual login required - the app automatically detects your Windows user account
- **Active Directory Integration**: Uses your Windows credentials to identify you
- **Secure Access**: Only users registered in the LSW_Supervisor table can access the application

### For Supervisors:
- **View My Tasks**: See all assigned tasks with status, priority, and dates
- **Complete Tasks**: Mark tasks as completed with comments
- **Mark Incomplete**: Tag tasks as incomplete with reason and comments
- **Add Loadable Tasks**: Choose from available loadable tasks to add to your task list
- **Dashboard**: View personal performance metrics and completion rates

### For Managers:
- **Assign Tasks**: Assign tasks to supervisors under their management
- **Task Template Management**: Add, edit, and delete task templates
- **Supervisor Management**: Add, edit, and delete supervisors
- **Team Dashboard**: View team-wide performance metrics
- **Daily Task Loading**: Automatically load daily tasks for all active supervisors

## Database Schema

### Tables:
1. **LSW_Supervisor**: Stores supervisor information
   - Email (Title field) is used as the unique identifier
   - Manager email field for hierarchy

2. **LSW_TaskTemplates**: Stores task templates
   - Task types: "Daily" (auto-loaded each day) or "Loadable" (manually added)

3. **LSW_Checklist**: Stores assigned and completed tasks
   - Links to supervisors and task templates
   - Tracks completion status, dates, and comments

4. **LSW_Volume**: Stores task volume metrics (for future analytics)

## Setup Instructions

### Prerequisites:
- .NET 8 SDK
- SQL Server access to DBCompass database
- Visual Studio 2022 or later (or VS Code with C# extensions)

### Configuration:
1. Update the connection string in `App.xaml.cs` or `appsettings.json` if needed
2. Ensure the database exists and tables are created according to the ERD

### Running the Application:
1. Build the solution: `dotnet build`
2. Run the application: `dotnet run`
3. The app will automatically detect your Windows user and email
4. If you're not registered in the system, you'll see an error message with your detected email
5. Contact your administrator to add your email to the LSW_Supervisor table

## Key Workflows

### Daily Task Loading:
- Daily tasks are automatically loaded at midnight for all active supervisors
- Managers can manually trigger daily task loading using the "Load Daily Tasks" button
- Tasks are created based on templates marked as "Daily" type

### Task Completion:
1. View tasks in the "My Tasks" section
2. Click "Complete" to mark a task as done (add optional comments)
3. Click "Incomplete" to mark a task as not completed (reason required)

### Task Assignment (Managers):
1. Go to Management view
2. Click "Assign Task to Supervisor"
3. Select a task template and target supervisor
4. Task is immediately added to the supervisor's task list

### Template Management (Managers):
1. Navigate to Management ? Task Templates
2. Add new templates with name, description, type (Daily/Loadable), and category
3. Edit existing templates
4. Delete templates (be careful - this doesn't remove already assigned tasks)

## Architecture

### Design Pattern: MVVM (Model-View-ViewModel)
- **Models**: Entity classes matching database tables
- **ViewModels**: Business logic and data binding
- **Views**: XAML UI components

### Key Technologies:
- **WPF**: User interface framework
- **Entity Framework Core 8**: ORM for database access
- **Dependency Injection**: For service management
- **SQL Server**: Database backend

## Security Notes
- Connection string contains sensitive credentials
- In production, use Azure Key Vault or environment variables for secrets
- Consider implementing proper authentication (e.g., Windows Authentication, Azure AD)

## Future Enhancements
- Email notifications for incomplete tasks
- Export reports to Excel/PDF
- Mobile app companion
- Advanced analytics and charts
- Task scheduling with recurrence patterns
- Attachment support for tasks

## Support
For issues or questions, contact your system administrator.

## Version History

### Version 1.0.2 FINAL - December 2024
**Production Release - Clean & Optimized**
- ✅ Complete UI modernization with Material Design
- ✅ Advanced Manager Analytics with visual charts
- ✅ Supervisor performance rankings
- ✅ Incomplete tasks trend analysis
- ✅ Enhanced dashboard with interactive filters
- ✅ Dark/Light theme support
- ✅ Collapsible sidebar navigation
- ✅ Production-ready deployment package
- ✅ Comprehensive documentation
- ✅ Performance optimizations

### Version 1.0.1 - December 2024
- Enhanced UI components
- Bug fixes and stability improvements

### Version 1.0 - Initial Release
- Core task management functionality
- Basic supervisor and manager features
