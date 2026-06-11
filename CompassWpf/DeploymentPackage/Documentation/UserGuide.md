# Compass Task Manager - User Guide

## Getting Started

### Automatic Login
1. Launch the Compass Task Manager application
2. The system automatically detects your Windows user account
3. If you're registered in the system, you'll be logged in automatically
4. If you're not registered, you'll see a message with your detected email address
   - Contact your administrator to be added to the system
   - Your email will be shown in the error message for reference

**Note:** The application uses your Windows credentials and Active Directory information to determine your email address. Make sure your email in the LSW_Supervisor table matches your organizational email.

## Main Features

### Navigation
The application has four main views accessible from the left sidebar:
- **Dashboard**: View performance metrics and statistics
- **My Tasks**: View and manage your assigned tasks
- **Analytics**: (Managers only) View team performance analytics and trends
- **Management**: (Managers only) Manage tasks and supervisors

### My Tasks View

#### View Your Tasks
- All your assigned tasks are displayed in a table format
- Information shown:
  - Task Name
  - Description
  - Category
  - Date assigned
  - Status (Pending, Yes, No)
  - Priority

#### Complete a Task
1. Find the task in your task list
2. Click the "Complete" button next to the task
3. (Optional) Add comments about the completion
4. Click "Complete" in the dialog
5. The task status will update to "Yes"

#### Mark Task as Incomplete
1. Find the task in your task list
2. Click the "Incomplete" button next to the task
3. Enter a reason (required)
4. Add additional comments if needed
5. Click "Save"
6. The task status will update to "No"

#### Add Loadable Tasks
Loadable tasks are optional tasks you can add to your list:
1. Scroll to the "Available Loadable Tasks" section at the bottom
2. Browse available tasks
3. Click "Add to My Tasks" for any task you want to add
4. The task will immediately appear in your task list

### Dashboard View

The dashboard provides a comprehensive overview of your performance:

#### Metric Cards
- **Total Tasks**: Number of tasks assigned to you
- **Completed**: Number of tasks you've completed
- **Pending**: Number of tasks still pending
- **Incomplete**: Number of tasks marked as incomplete

#### Completion Rate
- Shows your overall completion percentage
- Calculated as: (Completed Tasks / Total Tasks) × 100

#### Tasks by Category
- Breakdown of your tasks by category
- Helps identify which areas need attention

#### Top Incomplete Reasons
- Lists the most common reasons for incomplete tasks
- Helps identify recurring issues

### Analytics View (Managers Only)

The Analytics view provides comprehensive team performance insights with visual charts and advanced filtering options.

#### Overview Cards
- **Active Supervisors**: Number of supervisors with active tasks
- **Incomplete Tasks**: Total number of incomplete tasks in the selected period
- **Completion Rate**: Percentage of tasks completed successfully
- **Incomplete Rate**: Percentage of tasks marked incomplete

#### Time Period Filters
Select from various time ranges:
- **Today**: View current day's data
- **Last 7 Days**: Weekly performance
- **Last 30 Days**: Monthly trends
- **Last Quarter**: 90-day analysis
- **Last Year**: Annual performance
- **All Time**: Complete historical data

#### Advanced Filters
- **Filter by Manager**: Focus on a specific manager's team
- **Filter by Supervisor**: View individual supervisor performance

#### Incomplete Tasks Trend Chart
- Interactive line chart showing daily incomplete task patterns
- Hover over any data point to see exact date and count
- Visual indicators:
  - Average line showing typical performance
  - Peak value highlighting worst day
  - Lowest value showing best day
- Helps identify trends, spikes, and improvement opportunities

#### Category Breakdown
- Horizontal bar chart showing incomplete tasks by category
- Percentages and counts for each category
- Identifies which task categories need attention

#### Top Blockers
- List of most common reasons for task incompletion
- Percentages showing frequency of each blocker
- Helps address systemic issues

#### Supervisor Performance Rankings
- Table ranking supervisors by completion rate
- Shows total tasks, completed, incomplete, and completion percentage
- Performance badges (Excellent, Good, Fair, Needs Improvement)
- Sortable columns for detailed analysis

**Tips for Using Analytics:**
1. Start with broader time ranges to identify trends
2. Use filters to drill down into specific teams or individuals
3. Look for patterns in the trend chart (spikes, improvements, consistency)
4. Address top blockers to improve overall team performance
5. Celebrate high performers and support those who need help

### Management View (Managers Only)

If you are a manager, you'll have access to additional features:

#### Task Templates Tab

**Add New Task Template**
1. Click "Add Task Template"
2. Fill in the form:
   - Task Name (required)
   - Task Type: Select "Daily" or "Loadable"
     - **Daily**: Automatically assigned to all active supervisors each day
     - **Loadable**: Available for supervisors to add manually
   - Category: Group similar tasks together
   - Description: Detailed instructions
3. Click "Save"

**Edit Task Template**
1. Find the task template in the list
2. Click "Edit"
3. Modify the fields
4. Click "Save"

**Delete Task Template**
1. Find the task template in the list
2. Click "Delete"
3. Confirm the deletion
4. Note: This doesn't remove already assigned tasks

**Assign Task to Supervisor**
1. Click "Assign Task to Supervisor"
2. Select a task from the list
3. Select a supervisor from the list
4. Click "Assign"
5. The task will immediately appear in the supervisor's task list

#### Supervisors Tab

**Add New Supervisor**
1. Click "Add Supervisor"
2. Fill in the form:
   - Email (Title): Supervisor's email address (used for login)
   - Name: Full name
   - Role: Job role
   - Department: Department name
   - Position: Position title
   - Manager Email: Email of their manager
   - Director Email: Email of their director
   - Is Active: Yes/No/Active/Inactive
3. Click "Save"

**Edit Supervisor**
1. Find the supervisor in the list
2. Click "Edit"
3. Modify the fields
4. Click "Save"

**Delete Supervisor**
1. Find the supervisor in the list
2. Click "Delete"
3. Confirm the deletion
4. Warning: This may affect task assignments

#### Load Daily Tasks
- Click "Load Daily Tasks" button to manually trigger daily task loading
- This will create tasks for all "Daily" type templates
- Tasks are assigned to all active supervisors
- Duplicate tasks for the same day are prevented

## Tips and Best Practices

### For Supervisors
1. **Check tasks daily**: Review your task list each morning
2. **Complete on time**: Try to complete all daily tasks before end of day
3. **Provide comments**: Add helpful comments when completing tasks
4. **Be specific with reasons**: When marking incomplete, be clear about the reason
5. **Use loadable tasks**: Add relevant loadable tasks as needed

### For Managers
1. **Review dashboard regularly**: Monitor team performance
2. **Daily task loading**: Consider setting up automatic daily task loading (runs at midnight)
3. **Template management**: Keep task templates updated and relevant
4. **Assign strategically**: Assign loadable tasks based on supervisor workload
5. **Monitor incomplete reasons**: Address recurring issues identified in incomplete reasons

## Troubleshooting

### Cannot Access Application
- **Error: User not found in system**
  - The application shows your detected email in the error message
  - Contact your administrator and provide them with this email
  - They need to add you to the LSW_Supervisor table with this exact email
- **Wrong email detected**
  - The app tries to get your email from Active Directory
  - If that fails, it constructs an email from your Windows username
  - Contact IT if the detected email doesn't match your actual email

### Tasks Not Showing
- Click the "Refresh" button in the top menu
- Verify tasks are assigned in the database
- Check that you're logged in with the correct email

### Daily Tasks Not Loading
- Managers can manually load daily tasks using the "Load Daily Tasks" button
- Verify task templates are marked as "Daily" type
- Check that supervisors are marked as "Active"

### Performance Issues
- Close and restart the application
- Contact your administrator if issues persist

## Keyboard Shortcuts
- **Enter**: Confirm dialog actions
- **Escape**: Cancel dialog actions
- **Tab**: Navigate between fields

## Getting Help
If you encounter any issues or have questions:
1. Contact your supervisor or manager
2. Contact IT support
3. Email: support@company.com

## Version Information
- Application Version: 1.0.2 FINAL
- Database: DBCompass
- .NET Version: 8.0
- Release Date: December 2024

---

*Last Updated: December 2024*
