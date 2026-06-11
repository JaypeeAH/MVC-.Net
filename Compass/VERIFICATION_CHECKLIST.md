# Application Verification Checklist

## ? Layout Rendering Fix Applied

The layout rendering issue has been resolved. The `_ViewStart.cshtml` file now correctly references the layout file.

## File Structure Verification

### Core Layout Files
- ? `Pages/Shared/_Layout.cshtml` - Main layout file
- ? `Pages/_ViewStart.cshtml` - Fixed with full path reference
- ? `Pages/_ViewImports.cshtml` - Contains necessary using statements

### CSS Files (All Present)
- ? `wwwroot/css/colors.css` - Brand color variables
- ? `wwwroot/css/globals.css` - Base styles and components
- ? `wwwroot/css/animations.css` - Background animations
- ? `wwwroot/css/sidebar.css` - Navigation sidebar
- ? `wwwroot/css/task-checklist.css` - Task card styles
- ? `wwwroot/css/dashboard.css` - Dashboard page styles

### JavaScript Files (All Present)
- ? `wwwroot/js/particles.js` - Particle animations and navigation
- ? `wwwroot/js/task-checklist.js` - Task functionality
- ? `wwwroot/js/dashboard.js` - Dashboard charts

## Quick Test Steps

### 1. Start the Application
```bash
dotnet run --project Compass.Web
```

### 2. Open Browser
Navigate to: `https://localhost:5001` (or the port shown in console)

### 3. Visual Checks
You should see:
- [ ] **Sidebar** on the left with Cardinal Health branding
- [ ] **Animated background** (subtle gradient and particles)
- [ ] **Task cards** in a 3-column grid layout
- [ ] **Navigation menu** with Home, Dashboard, etc.
- [ ] **Proper styling** (Cardinal Red accents)

### 4. Functionality Checks
Test these features:
- [ ] Click navigation menu items (should highlight active page)
- [ ] Hover over task cards (should lift up slightly)
- [ ] Click checkbox on tasks (should toggle completion)
- [ ] Click incomplete icon (??) beside checkbox
- [ ] Modal should open with dropdown and comments field
- [ ] Submit incomplete task with reason and comments
- [ ] Navigate to Dashboard (`/Dashboard`)
- [ ] Check charts are rendering
- [ ] Click "Add Task" floating button
- [ ] Load task modal should open

### 5. Console Checks (F12 Developer Tools)
- [ ] No red errors in Console tab
- [ ] All CSS files loaded (Network tab)
- [ ] All JS files loaded (Network tab)
- [ ] No 404 errors for resources

## Expected Visual Appearance

### Home Page (Task Checklist)
```
???????????????????????????????????????????????????
? Sidebar       ? Main Content Area              ?
?               ?                                 ?
? [Compass]     ? ?? Daily Supervisor Checklist   ?
? Task Tracker  ? Friday, January 30, 2026       ?
?               ? ?????????????????????????????   ?
? ?? Home       ? Today's Progress: 75%          ?
? ?? Dashboard  ? [????????????????????] 34/46   ?
? ?? Calendar   ?                                 ?
? ?? Summary    ? ???? CATEGORY SECTION ?????   ?
?               ? ? Attendance                ?   ?
? Admin         ? ? ????? ????? ?????       ?   ?
? ?? Tasks      ? ? ? 1 ? ? 2 ? ? 3 ?       ?   ?
? ?? Users      ? ? ????? ????? ?????       ?   ?
?               ? ?????????????????????????????   ?
???????????????????????????????????????????????????
```

### Task Card Layout (3 Columns)
```
????????????? ????????????? ?????????????
? ??        ? ? ??        ? ? ??        ?
? ?? ??     ? ? ?? ??     ? ? ?? ??     ?
?           ? ?           ? ?           ?
? Task Name ? ? Task Name ? ? Task Name ?
? Desc...   ? ? Desc...   ? ? Desc...   ?
?           ? ?           ? ?           ?
? ? Done ?? ? ? ?? Inc. ?? ? ? ?? Pend ?? ?
????????????? ????????????? ?????????????
```

## Troubleshooting

### Issue: White/Blank Page
**Cause**: Layout not loading
**Fix**: ? Already applied - _ViewStart.cshtml path fixed

### Issue: No Styling
**Cause**: CSS files not loading
**Check**: 
1. View page source (Ctrl+U)
2. Look for `<link rel="stylesheet"...` tags
3. Click each CSS link to verify it loads
4. Check browser console for 404 errors

**Fix**: Ensure `app.UseStaticFiles();` is in Program.cs (? Already present)

### Issue: No Sidebar
**Cause**: sidebar.css not loading or JavaScript error
**Check**:
1. Browser console for errors
2. Network tab for sidebar.css (should be 200 OK)
3. Check if `.sidebar` class exists in DOM

### Issue: Tasks Not Loading
**Cause**: Database connection or data issue
**Check**:
1. Verify connection string in appsettings.json
2. Check if database has templates in LSW_TaskTemplatesDIM table
3. Check browser console and application logs

**Test Query**:
```sql
SELECT * FROM LSW_TaskTemplatesDIM
SELECT * FROM LSW_SupervisorDIM WHERE LSW_SupervisorID = 1
```

### Issue: Incomplete Modal Not Opening
**Cause**: JavaScript not loading or error
**Check**:
1. Browser console for errors
2. Verify task-checklist.js is loaded
3. Check if `openIncompleteModal` function exists

**Test in Console**:
```javascript
console.log(typeof openIncompleteModal); // should print "function"
```

## Performance Metrics

Expected load times:
- **First Load**: < 2 seconds
- **Page Navigation**: < 500ms
- **Modal Open**: Instant
- **Form Submit**: < 1 second

## Browser DevTools Tips

### Check if Layout is Loading
```javascript
// Run in browser console
document.querySelector('.app-container') !== null  // Should be true
document.querySelector('.sidebar') !== null       // Should be true
document.querySelector('.main-content') !== null  // Should be true
```

### Check if CSS Variables are Working
```javascript
// Run in browser console
getComputedStyle(document.documentElement).getPropertyValue('--cardinal-red')
// Should return: "#ea2035" or similar
```

### Check if JavaScript is Running
```javascript
// Run in browser console
typeof toggleTaskCompletion  // Should return "function"
typeof openIncompleteModal    // Should return "function"
typeof closeModal             // Should return "function"
```

## Success Indicators

? **Layout is working correctly when you see:**
1. Sidebar with "Compass Task Tracker" logo
2. Navigation menu with icons
3. Main content area with tasks
4. Proper colors (Cardinal Red #ea2035)
5. Smooth hover effects
6. Background animations (subtle)
7. No console errors
8. Responsive behavior (try resizing browser)

## Contact/Support

If issues persist after verification:
1. **Check Application Logs**: Look for ASP.NET Core startup errors
2. **Database Connection**: Verify SQL Server is running and connection string is correct
3. **File Permissions**: Ensure wwwroot files are accessible
4. **Browser Compatibility**: Test in Chrome/Edge (latest version)
5. **Clear Cache**: Try hard refresh (Ctrl+Shift+R) or incognito mode

## Build Information

- **Last Build**: Successful
- **Target Framework**: .NET 8
- **Project Type**: Razor Pages
- **Key Fix Applied**: _ViewStart.cshtml layout path corrected

---

**Status**: ? Ready for Testing
**Date**: January 30, 2026
**Next Steps**: Run application and follow visual checks above
