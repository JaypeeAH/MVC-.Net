# Compass - Daily Supervisor Task Tracker

A modern, Vercel-inspired web application for tracking daily supervisor tasks with minimal UI, intentional animations, and developer-focused clarity.

## ?? Design System

### Cardinal Health Brand Colors
- **Cardinal Red**: `#ea2035` (Primary actions, CTAs)
- **Black**: `#404041` (Text)
- **White/Warm Grays**: Clean backgrounds
- High contrast for accessibility (WCAG AA compliant)

### Visual Features
- ? Animated gradient backgrounds
- ?? Particle drift effects
- ?? Cursor proximity interactions
- ?? Smooth micro-interactions on all elements
- ?? Real-time progress tracking

## ?? Features Implemented

### Phase 1 - Core Foundation ?

#### 1. **Task Checklist View** (`/`)
- Display daily tasks assigned to supervisor
- Category filtering (Attendance, Business Performance, People Performance, Operations, Administrative)
- Real-time progress tracking (X/Y tasks complete with percentage)
- Interactive task completion with animations
- Task cards with hover effects and smooth transitions

#### 2. **Task Completion**
- One-click task completion toggle
- Automatic timestamp recording
- Visual feedback with animations
- Progress bar updates in real-time
- Category badge updates

#### 3. **Loadable Tasks**
- Modal to browse available task templates
- Filter by TaskType = 'Loadable'
- Add tasks to current day's checklist
- Smooth modal animations

#### 4. **Dashboard** (`/Dashboard`)
- Key metrics cards (animated count-up)
- Total tasks, completed tasks, completion rate
- Active supervisors count
- Category completion breakdown with bar charts
- Supervisor performance cards with progress indicators
- 7-day completion trends (Chart.js)

#### 5. **Database Integration**
- Entity Framework Core 8.0
- SQL Server connection
- Complete CRUD operations via API
- Optimized queries with Include statements

## ?? Project Structure

```
Compass.Web/
??? Pages/
?   ??? Shared/
?   ?   ??? _Layout.cshtml          # Main layout with sidebar & animated backgrounds
?   ??? Index.cshtml                # Task checklist view
?   ??? Index.cshtml.cs             # Task data logic
?   ??? Dashboard.cshtml            # Completion dashboard
?   ??? Dashboard.cshtml.cs         # Dashboard analytics
??? Controllers/
?   ??? TasksController.cs          # API endpoints for task operations
??? Data/
?   ??? DbcompassContext.cs         # EF Core DbContext
??? Models/
?   ??? LswChecklist.cs             # Task checklist entity
?   ??? LswSupervisorDim.cs         # Supervisor entity
?   ??? LswTaskTemplatesDim.cs      # Task templates entity
?   ??? LswVolume.cs                # Volume tracking entity
??? wwwroot/
    ??? css/
    ?   ??? colors.css              # Brand color variables
    ?   ??? globals.css             # Global styles & components
    ?   ??? animations.css          # Background animations
    ?   ??? sidebar.css             # Navigation sidebar
    ?   ??? task-checklist.css      # Task list styles
    ?   ??? dashboard.css           # Dashboard styles
    ??? js/
        ??? particles.js            # Particle effects & cursor proximity
        ??? task-checklist.js       # Task interaction logic
        ??? dashboard.js            # Dashboard charts & animations
```

## ?? API Endpoints

### Tasks API (`/api/tasks`)

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/tasks/toggle-completion` | Toggle task completion status |
| GET | `/api/tasks/template/{id}` | Get task template details |
| POST | `/api/tasks/load-task` | Load a task from template |
| GET | `/api/tasks/{id}` | Get task details |
| GET | `/api/tasks/daily/{supervisorId}` | Get daily tasks for supervisor |

## ??? Database Schema

### Key Tables
- **LSW_Checklist**: Daily task instances with completion tracking
- **LSW_SupervisorDIM**: Supervisor information
- **LSW_TaskTemplatesDIM**: Task templates (Daily/Loadable)
- **LSW_Volume**: Additional volume tracking

### Key Relationships
- `LswChecklist.LswSupervisorId` ? `LswSupervisorDim.LswSupervisorId`
- `LswChecklist.LswTaskId` ? `LswTaskTemplatesDim.LswTaskId`

## ?? Next Steps (Future Phases)

### Phase 2 - Admin Panel
- [ ] Add task to specific supervisor
- [ ] Edit task templates (CRUD)
- [ ] Manage users/supervisors (CRUD)

### Phase 3 - Advanced Analytics
- [ ] Non-completion analysis dashboard
- [ ] Reason tracking for incomplete tasks
- [ ] Time-based pattern analysis
- [ ] Supervisor-specific trends

### Phase 4 - Automated Daily Loading
- [ ] Scheduled job to load daily tasks
- [ ] Task assignment logic
- [ ] Email notifications

### Phase 5 - Enhancements
- [ ] Outlook Calendar integration
- [ ] Daily summary reports
- [ ] Export functionality
- [ ] Authentication & authorization
- [ ] Role-based access control

## ??? Technology Stack

- **Framework**: ASP.NET Core 8.0 (Razor Pages)
- **Database**: SQL Server
- **ORM**: Entity Framework Core 8.0
- **Frontend**: HTML5, CSS3, Vanilla JavaScript
- **Charts**: Chart.js
- **Styling**: Custom CSS with CSS Variables
- **Animations**: CSS Animations + JavaScript

## ?? Getting Started

### Prerequisites
- .NET 8 SDK
- SQL Server
- Visual Studio 2022 or VS Code

### Setup
1. Update connection string in `appsettings.json`
2. Restore NuGet packages: `dotnet restore`
3. Build project: `dotnet build`
4. Run application: `dotnet run`
5. Navigate to `https://localhost:5001`

### Database
The database is already scaffolded. Connection string uses Windows Authentication:
```
Data Source=WPEC5009SDSQL01;Initial Catalog=DBCompass;Integrated Security=True;TrustServerCertificate=True
```

## ?? Design Highlights

### Animations & Interactions
- **Gradient Background**: Slow-moving animated gradient (15s cycle)
- **Light Beams**: Diagonal beams sweeping across background
- **Particle Drift**: 25 particles drifting upward with random paths
- **Abstract Shapes**: 3 floating shapes with parallax movement
- **Cursor Proximity**: Cards scale subtly when cursor nearby
- **Button Hover**: Border beam animation + glow effect
- **Card Hover**: Lift + shadow increase + red border
- **Icon Animations**: Bounce and rotate on interaction
- **Progress Bars**: Smooth width transitions with gradient fill

### Accessibility
- ? WCAG AA color contrast
- ? Keyboard navigation support
- ? Focus indicators (red outline)
- ? ARIA labels on interactive elements
- ? Screen reader friendly

## ?? Notes

- Default supervisor ID is hardcoded as `1` (TODO: implement authentication)
- Auto-refresh on dashboard every 30 seconds
- All animations use GPU-accelerated transforms for performance
- Responsive design for mobile/tablet viewports

## ?? Contributing

This is an internal Cardinal Health project. Follow the established coding conventions and design system when adding features.

---

**Version**: 1.0.0 (Phase 1 Complete)  
**Last Updated**: 2024
