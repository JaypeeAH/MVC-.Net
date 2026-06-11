# Quick Reference: Task Management Updates

## What Changed?

### ? Daily Tasks Only (Auto-Load)
- **Before**: All 46+ tasks loaded automatically
- **After**: Only ~12 "Daily" tasks load automatically
- **Why**: Cleaner interface, faster load, focused daily work

### ? Load Additional Tasks
- **Access**: FAB button (red +) ? "Load Template"
- **Options**: Additional tasks marked as "Loadable"
- **Use**: Add occasional/situational tasks as needed

### ? Create Custom Tasks
- **Access**: FAB button (red +) ? "Create Custom"
- **Use**: One-time tasks not in templates
- **Fields**: Name, Description, Category

### ? Fixed Modal Scroll Bug
- **Issue**: Page wouldn't scroll after closing modals
- **Fix**: Scrolling now works properly

## How to Use

### View Today's Tasks
```
Home page shows only your daily checklist (~12 tasks)
Tasks grouped by category with progress indicators
```

### Add a Template Task
```
1. Click red + button (bottom-right)
2. Click "Load Template"
3. Select task from dropdown
4. Click "Load Task"
```

### Create a Custom Task
```
1. Click red + button (bottom-right)
2. Click "Create Custom"
3. Enter task name *
4. Add description (optional)
5. Select category
6. Click "Create Task"
```

### Mark Task Incomplete
```
1. Click ?? icon on task card
2. Select reason
3. Add comments
4. Click "Submit"
```

### Complete a Task
```
1. Click checkbox on task card
2. Task updates immediately
3. Progress bar updates
```

## Task Types in Database

| Type | Description | Auto-Load | In Modal |
|------|-------------|-----------|----------|
| **Daily** | Core daily tasks | ? Yes | ? Yes |
| **Loadable** | Optional tasks | ? No | ? Yes |
| **Custom** | User-created | ? No | ? No* |

*Custom tasks are one-time only, not saved as templates

## Key Features

### FAB Menu
- **Icon**: Red circle with + symbol
- **Location**: Bottom-right corner
- **Actions**:
  - Load Template
  - Create Custom

### Task Cards
- **Header**: Category icon, checkbox, incomplete button
- **Body**: Task name, description
- **Footer**: Status badge, details button

### Modals
- **Load Template**: Browse and add template tasks
- **Create Custom**: Build one-time tasks
- **Mark Incomplete**: Record why task wasn't done

## Keyboard Shortcuts

| Key | Action |
|-----|--------|
| **Esc** | Close open modal |
| **Ctrl+Shift+R** | Hard refresh (if issues) |

## Troubleshooting

| Issue | Solution |
|-------|----------|
| Too many tasks showing | Check database: Tasks should be "Daily" type |
| Can't scroll after modal | Hard refresh: Ctrl+Shift+R |
| Custom task not saving | Check browser console for errors |
| FAB menu not working | Clear cache and refresh |

## Browser Requirements

- **Modern browser** (Chrome, Edge, Firefox, Safari)
- **JavaScript enabled**
- **Cookies enabled**
- **Minimum resolution**: 1024x768

## Performance

- **Initial Load**: < 2 seconds (12 tasks)
- **Previous Load**: 3-4 seconds (46 tasks)
- **Task Toggle**: Instant
- **Modal Open**: < 100ms

## Data Retention

- **Daily Tasks**: Reset each day
- **Custom Tasks**: One day only
- **Task History**: 90 days (dashboard view)
- **Incomplete Reasons**: Permanently stored

## Support

### Common Questions

**Q: Where did my other tasks go?**
A: They're available via FAB ? "Load Template"

**Q: Will custom tasks appear tomorrow?**
A: No, they're one-time only for today

**Q: Can I make a custom task a template?**
A: Not yet - feature coming soon

**Q: Why only 12 daily tasks?**
A: Focus on core daily responsibilities

**Q: Can I change which tasks are daily?**
A: Yes, contact admin to update task types

## Tips & Best Practices

### ? Do This:
- Complete tasks as you go
- Mark incomplete tasks with clear reasons
- Use custom tasks for one-offs
- Load additional tasks as needed

### ? Avoid This:
- Loading all tasks at once
- Creating duplicate custom tasks
- Leaving tasks without status
- Skipping incomplete reasons

## What's Next?

### Coming Soon:
- Task scheduling
- Save custom as template
- Bulk task loading
- Task search/filter
- Mobile app version
- Task notifications
- Weekly summary email

## Need Help?

1. **Check**: Browser console (F12)
2. **Try**: Hard refresh (Ctrl+Shift+R)
3. **Clear**: Browser cache
4. **Test**: Incognito/Private mode
5. **Contact**: IT Support

## Version Info

- **Version**: 2.0
- **Updated**: January 2026
- **Framework**: ASP.NET Core 8 / Razor Pages
- **Database**: SQL Server
- **Browser**: Modern browsers (ES6+)
