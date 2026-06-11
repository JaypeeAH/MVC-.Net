# ?? Quick Start Guide

## ? Get Running in 5 Minutes

### Step 1: Verify Prerequisites
```bash
# Check .NET version (should be 8.0)
dotnet --version

# Check SQL Server connectivity
# Make sure you can connect to: WPEC5009SDSQL01
```

### Step 2: Build the Project
```bash
cd "C:\Users\jaypee.hernandez\OneDrive - Cardinal Health\Documents\Desktop\VSCODE-ASP.Net\Compass"
dotnet build
```

### Step 3: Run the Application
```bash
dotnet run --project Compass.Web
```

Or press **F5** in Visual Studio to debug.

### Step 4: Open in Browser
Navigate to: `https://localhost:5001` or `http://localhost:5000`

---

## ?? What to Try First

### 1. **Home Page** (Task Checklist)
- View your daily tasks
- Click checkbox to complete a task (watch the animation!)
- Use category tabs to filter
- Click eye icon to view details
- Click "+ Load Task" to add a loadable task

### 2. **Dashboard**
- Navigate using sidebar ? "Dashboard"
- Watch metrics animate on page load
- Scroll down to see:
  - Category breakdown
  - Supervisor performance
  - 7-day trends chart

### 3. **Test Interactions**
- **Hover** over buttons (see the glow!)
- **Hover** over task cards (they lift up)
- **Move cursor** near cards (proximity effect)
- **Click** sidebar menu items (icon animations)
- Watch particles drift in the background

---

## ?? Visual Features to Notice

### Background Animations
- ? Gradient slowly shifting colors
- ?? Light beams sweeping diagonally
- ?? Particles drifting upward
- ?? Abstract shapes floating

### Micro-interactions
- Buttons glow on hover
- Cards lift and show red border
- Icons bounce when you hover
- Progress bars smoothly fill
- Checkmarks pop in with animation

---

## ?? Sample Data

The application connects to your existing database:
- **Database**: DBCompass
- **Server**: WPEC5009SDSQL01
- **Auth**: Windows Authentication

Tables available:
- `LSW_Checklist` - Task instances
- `LSW_SupervisorDIM` - Supervisor info
- `LSW_TaskTemplatesDIM` - Task templates
- `LSW_Volume` - Volume tracking

---

## ?? Troubleshooting

### Build Errors
```bash
# Clean and rebuild
dotnet clean
dotnet build
```

### Database Connection Issues
1. Check VPN connection
2. Verify SQL Server is running
3. Test connection in SQL Server Management Studio
4. Check connection string in `appsettings.json`

### Port Already in Use
```bash
# Change port in Properties/launchSettings.json
# Or kill the process using the port
```

### CSS/JS Not Loading
```bash
# Clear browser cache (Ctrl + Shift + Delete)
# Hard refresh (Ctrl + F5)
# Check browser console for errors
```

---

## ?? File Locations

### Want to change colors?
? `wwwroot/css/colors.css`

### Want to modify animations?
? `wwwroot/css/animations.css`

### Want to edit the sidebar?
? `Pages/Shared/_Layout.cshtml`
? `wwwroot/css/sidebar.css`

### Want to change task logic?
? `Controllers/TasksController.cs`
? `Pages/Index.cshtml.cs`

### Want to add a new page?
1. Create `Pages/NewPage.cshtml`
2. Create `Pages/NewPage.cshtml.cs`
3. Add link to `_Layout.cshtml` sidebar

---

## ?? Next Learning Steps

### If you're new to Razor Pages:
1. Read `DEVELOPMENT.md` for detailed guide
2. Check out official docs: https://learn.microsoft.com/en-us/aspnet/core/razor-pages/

### If you want to customize:
1. Open `design-reference.html` in browser for color/style guide
2. Experiment with CSS variables in `colors.css`
3. Try modifying animations in `animations.css`

### If you want to add features:
1. Review the TODO items in `README.md` (Phase 2-5)
2. Check `DEVELOPMENT.md` for code examples
3. Follow the existing patterns in the codebase

---

## ?? Need Help?

### Resources Created for You:
- ?? `README.md` - Complete project overview
- ????? `DEVELOPMENT.md` - Developer guide with examples
- ?? `SETUP_COMPLETE.md` - What's been built
- ?? `design-reference.html` - Visual design system guide

### Common Questions:

**Q: How do I change the supervisor?**
A: Currently hardcoded to ID=1 in `Index.cshtml.cs`. Change line:
```csharp
int currentSupervisorId = 1; // Change this
```

**Q: How do I add a new category?**
A: Categories come from database. Add via SQL:
```sql
INSERT INTO LSW_TaskTemplatesDIM (LswCategory, ...) VALUES ('New Category', ...)
```

**Q: Can I change the red color?**
A: Yes! Edit `wwwroot/css/colors.css`:
```css
--cardinal-red: #ea2035; /* Change to your color */
```

**Q: How do I disable animations?**
A: Comment out the animation stylesheets in `_Layout.cshtml`:
```html
<!-- <link rel="stylesheet" href="~/css/animations.css" /> -->
```

---

## ?? You're Ready!

The application is fully functional and ready to use. Explore, customize, and enjoy! ??

**Pro Tip**: Open the browser DevTools (F12) to see the console logs and network requests while interacting with the app.

---

*Having issues? Check the console in browser (F12) and Output window in Visual Studio for error messages.*
