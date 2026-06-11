# Compass Task Manager - Release Notes v1.0.3

## Production Release - January 2025

**Version:** 1.0.3  
**Release Date:** January 2025  
**Package:** `CompassTaskManager_v1.0.3.zip`  
**Status:** Production Ready ?

---

## What's New

### 1. Export to Excel from Analytics Tab
A green **?? Export to Excel** button has been added beside the Supervisor filter in the Analytics tab.

The exported workbook contains **6 sheets**, all respecting the active date / manager / supervisor filters:

| Sheet | Contents |
|-------|----------|
| **Overview** | Export metadata + 7 KPI metrics (active supervisors, completion rate, incomplete rate, avg/peak/lowest per day) |
| **Incomplete Trend** | Date, incomplete count, and percentage for every day in the selected period |
| **By Category** | Total tasks, incomplete count, and incomplete rate per category |
| **Top Reasons** | Incomplete reason text, count, and percentage |
| **Supervisor Rankings** | Name, email, total/completed/incomplete, completion rate, performance level |
| **Raw Data** | Every individual task with all 12 fields — including **Incomplete Reason** and **Comments** |

**Raw Data sheet highlights:**
- Incomplete rows (`Status = No`) are highlighted in light red for instant visibility
- The Status cell on incomplete rows shows bold red text
- The Comments column is fixed at 50 characters wide with word-wrap enabled so long notes are fully readable
- All other columns auto-size to content

---

### 2. Role-Based Access Control Using LSW_Role

Access is now driven entirely by the `LSW_Role` column in the `LSW_Supervisor` database table:

| LSW_Role | My Tasks | Dashboard | Analytics | Management |
|----------|----------|-----------|-----------|------------|
| `User`   | ? | ? | ? | ? |
| `Admin`  | ? | ? | ? | ? |

**Key changes:**
- The Management sidebar button is hidden from `User` role accounts
- Navigating to Management while not Admin redirects back to Tasks (server-side guard)
- Analytics is now accessible to all roles — previously restricted to managers only
- Role detection uses a single `LSW_Role` column check instead of the previous heuristic (subordinate count + role-contains-"manager")

**Database setup — no schema changes required.** Simply set the correct value in the existing `LSW_Role` column:

```sql
-- Grant Admin access (Management tab + Analytics)
UPDATE LSW_Supervisor SET LSW_Role = 'Admin' WHERE Title = 'admin.user@company.com'

-- Standard user access (Tasks + Dashboard + Analytics)
UPDATE LSW_Supervisor SET LSW_Role = 'User' WHERE Title = 'user@company.com'
```

---

## Bug Fixes

- Fixed: Non-admin users could see the Management sidebar button
- Fixed: Analytics tab was incorrectly hidden from `User` role accounts
- Fixed: `IsManagerAsync` was using a subordinate-count heuristic that could produce incorrect results when manager email references changed

---

## Upgrade Instructions

### From v1.0.2
1. Replace the existing `CompassTaskManager.exe` and supporting DLLs with the v1.0.3 files
2. Keep your existing `appsettings.json` — no changes needed
3. No database schema changes are required
4. Verify `LSW_Role` values in `LSW_Supervisor` table are set to `'User'` or `'Admin'`

### From v1.0.0 / v1.0.1
1. Follow the v1.0.2 upgrade path first (see CHANGELOG.md)
2. Then apply the v1.0.3 steps above

---

## Known Limitations

1. **Chart Data Points**: Limited to 90 days for trend charts (performance reasons)
2. **Concurrent Users**: No real-time sync between multiple users
3. **Offline Mode**: Requires constant database connection
4. **Mobile Support**: Desktop-only application

---

## Technical Details

| Property | Value |
|----------|-------|
| Target Framework | .NET 8.0 Windows |
| Assembly Version | 1.0.3 |
| Architecture | x64 Self-Contained |
| Deployment | Single-file executable |
| New Package | ClosedXML 0.104.2 (Excel export) |

---

## Support

For issues or questions:
- Review `UserGuide.md` for usage instructions
- Review `DEPLOYMENT_GUIDE.md` for IT setup
- Contact your system administrator

---

Copyright © 2025 Cardinal Health. Internal use only.
