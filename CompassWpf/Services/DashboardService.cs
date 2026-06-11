using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CompassWpf.Data;
using CompassWpf.Models;
using Microsoft.EntityFrameworkCore;

namespace CompassWpf.Services
{
    public class DashboardMetrics
    {
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int PendingTasks { get; set; }
        public int IncompleteTasks { get; set; }
        public double CompletionRate { get; set; }
        public Dictionary<string, int> TasksByCategory { get; set; } = new();
        public Dictionary<string, int> TasksBySupervisor { get; set; } = new();
        public Dictionary<DateTime, int> CompletionTrend { get; set; } = new();
        public List<string> TopIncompleteReasons { get; set; } = new();
    }

    public interface IDashboardService
    {
        Task<DashboardMetrics> GetDashboardMetricsAsync(DateTime? startDate = null, DateTime? endDate = null);
        Task<DashboardMetrics> GetSupervisorMetricsAsync(string supervisorEmail, DateTime? startDate = null, DateTime? endDate = null);
        Task<ManagerAnalytics> GetManagerAnalyticsAsync(DateTime? startDate = null, DateTime? endDate = null, string? managerEmail = null, string? supervisorName = null);
    }

    public class DashboardService : IDashboardService
    {
        private readonly IDbContextFactory<CompassDbContext> _contextFactory;

        public DashboardService(IDbContextFactory<CompassDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<DashboardMetrics> GetDashboardMetricsAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            await using var _context = await _contextFactory.CreateDbContextAsync();
            var query = _context.Checklists.AsNoTracking().AsQueryable();

            if (startDate.HasValue) query = query.Where(c => c.LSW_Date >= startDate.Value);
            if (endDate.HasValue)   query = query.Where(c => c.LSW_Date <= endDate.Value);

            // Push counts to SQL — never materialise the full table
            var totals = await query
                .GroupBy(_ => 1)
                .Select(g => new
                {
                    Total      = g.Count(),
                    Completed  = g.Count(t => t.LSW_IsCompleted == "Yes"),
                    Pending    = g.Count(t => t.LSW_IsCompleted == "Pending"),
                    Incomplete = g.Count(t => t.LSW_IsCompleted == "No")
                })
                .FirstOrDefaultAsync();

            var metrics = new DashboardMetrics
            {
                TotalTasks      = totals?.Total      ?? 0,
                CompletedTasks  = totals?.Completed  ?? 0,
                PendingTasks    = totals?.Pending    ?? 0,
                IncompleteTasks = totals?.Incomplete ?? 0
            };
            metrics.CompletionRate = metrics.TotalTasks > 0
                ? (double)metrics.CompletedTasks / metrics.TotalTasks * 100 : 0;

            metrics.TasksByCategory = await query
                .Where(t => !string.IsNullOrEmpty(t.LSW_Category))
                .GroupBy(t => t.LSW_Category!)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count);

            metrics.TasksBySupervisor = await query
                .Where(t => !string.IsNullOrEmpty(t.AssignedTo))
                .GroupBy(t => t.AssignedTo!)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count);

            metrics.CompletionTrend = (await query
                .Where(t => t.LSW_CompletedAt.HasValue)
                .GroupBy(t => t.LSW_CompletedAt!.Value.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .OrderBy(x => x.Date).Take(7).ToListAsync())
                .ToDictionary(x => x.Date, x => x.Count);

            metrics.TopIncompleteReasons = (await query
                .Where(t => !string.IsNullOrEmpty(t.LSW_IncReason))
                .GroupBy(t => t.LSW_IncReason!)
                .Select(g => new { g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count).Take(5).ToListAsync())
                .Select(x => $"{x.Key} ({x.Count})").ToList();

            return metrics;
        }

        public async Task<DashboardMetrics> GetSupervisorMetricsAsync(string supervisorEmail, DateTime? startDate = null, DateTime? endDate = null)
        {
            await using var _context = await _contextFactory.CreateDbContextAsync();
            var supervisor = await _context.Supervisors
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Title == supervisorEmail);

            if (supervisor == null) return new DashboardMetrics();

            var query = _context.Checklists
                .AsNoTracking()
                .Where(c => c.LSW_SupervisorID == supervisor.LSW_SupervisorID);

            if (startDate.HasValue) query = query.Where(c => c.LSW_Date >= startDate.Value);
            if (endDate.HasValue)   query = query.Where(c => c.LSW_Date <= endDate.Value);

            var totals = await query
                .GroupBy(_ => 1)
                .Select(g => new
                {
                    Total      = g.Count(),
                    Completed  = g.Count(t => t.LSW_IsCompleted == "Yes"),
                    Pending    = g.Count(t => t.LSW_IsCompleted == "Pending"),
                    Incomplete = g.Count(t => t.LSW_IsCompleted == "No")
                })
                .FirstOrDefaultAsync();

            var metrics = new DashboardMetrics
            {
                TotalTasks      = totals?.Total      ?? 0,
                CompletedTasks  = totals?.Completed  ?? 0,
                PendingTasks    = totals?.Pending    ?? 0,
                IncompleteTasks = totals?.Incomplete ?? 0
            };
            metrics.CompletionRate = metrics.TotalTasks > 0
                ? (double)metrics.CompletedTasks / metrics.TotalTasks * 100 : 0;

            metrics.TasksByCategory = await query
                .Where(t => !string.IsNullOrEmpty(t.LSW_Category))
                .GroupBy(t => t.LSW_Category!)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count);

            metrics.CompletionTrend = (await query
                .Where(t => t.LSW_CompletedAt.HasValue)
                .GroupBy(t => t.LSW_CompletedAt!.Value.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .OrderBy(x => x.Date).Take(7).ToListAsync())
                .ToDictionary(x => x.Date, x => x.Count);

            metrics.TopIncompleteReasons = (await query
                .Where(t => !string.IsNullOrEmpty(t.LSW_IncReason))
                .GroupBy(t => t.LSW_IncReason!)
                .Select(g => new { g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count).Take(5).ToListAsync())
                .Select(x => $"{x.Key} ({x.Count})").ToList();

            return metrics;
        }
        
        public async Task<ManagerAnalytics> GetManagerAnalyticsAsync(DateTime? startDate = null, DateTime? endDate = null, string? managerEmail = null, string? supervisorName = null)
        {
            await using var _context = await _contextFactory.CreateDbContextAsync();
            var effectiveStart = startDate ?? DateTime.Now.AddDays(-30);
            var effectiveEnd   = endDate   ?? DateTime.Now;

            // ── Base filtered task query (never materialised in full) ────────────
            var tasksBase = _context.Checklists
                .AsNoTracking()
                .Where(c => c.LSW_Date >= effectiveStart && c.LSW_Date <= effectiveEnd);

            if (!string.IsNullOrEmpty(supervisorName))
                tasksBase = tasksBase.Where(c => c.Supervisor != null && c.Supervisor.LSW_SupervisorName == supervisorName);
            else if (!string.IsNullOrEmpty(managerEmail))
                tasksBase = tasksBase.Where(c => c.Supervisor != null && c.Supervisor.LSW_ManagerEmail == managerEmail);

            // ── Active supervisors query ─────────────────────────────────────────
            var supervisorsBase = _context.Supervisors
                .AsNoTracking()
                .Where(s => s.LSW_IsActive == "True"  || s.LSW_IsActive == "TRUE"  ||
                            s.LSW_IsActive == "Yes"   || s.LSW_IsActive == "YES"   ||
                            s.LSW_IsActive == "Active"|| s.LSW_IsActive == "ACTIVE"||
                            s.LSW_IsActive == "true"  || string.IsNullOrEmpty(s.LSW_IsActive));

            if (!string.IsNullOrEmpty(supervisorName))
                supervisorsBase = supervisorsBase.Where(s => s.LSW_SupervisorName == supervisorName);
            else if (!string.IsNullOrEmpty(managerEmail))
                supervisorsBase = supervisorsBase.Where(s => s.LSW_ManagerEmail == managerEmail);

            // ── SQL aggregate: totals ────────────────────────────────────────────
            // Group everything in one DB round-trip instead of pulling all rows
            var totals = await tasksBase
                .GroupBy(_ => 1)
                .Select(g => new
                {
                    Total      = g.Count(),
                    Completed  = g.Count(t => t.LSW_IsCompleted == "Yes"),
                    Incomplete = g.Count(t => t.LSW_IsCompleted == "No")
                })
                .FirstOrDefaultAsync();

            int totalTasks     = totals?.Total      ?? 0;
            int totalCompleted = totals?.Completed  ?? 0;
            int totalIncomplete= totals?.Incomplete ?? 0;

            // ── SQL aggregate: active supervisor count ───────────────────────────
            int activeSupervisors = await supervisorsBase.CountAsync();

            var analytics = new ManagerAnalytics
            {
                TotalSupervisors   = activeSupervisors,
                ActiveSupervisors  = activeSupervisors,
                TotalTasksAssigned = totalTasks,
                TotalIncomplete    = totalIncomplete,
                OverallCompletionRate = totalTasks > 0 ? (double)totalCompleted  / totalTasks * 100 : 0,
                IncompleteRate        = totalTasks > 0 ? (double)totalIncomplete / totalTasks * 100 : 0
            };

            // ── SQL aggregate: incompletion trend (one row per day) ──────────────
            var trendSql = await tasksBase
                .Where(t => t.LSW_IsCompleted == "No" && t.LSW_Date.HasValue)
                .GroupBy(t => t.LSW_Date!.Value.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .OrderBy(x => x.Date)
                .ToListAsync();

            // Build complete date range, filling zero-count days
            var trendDict = trendSql.ToDictionary(x => x.Date, x => x.Count);
            var allDates  = Enumerable.Range(0, (effectiveEnd.Date - effectiveStart.Date).Days + 1)
                                      .Select(i => effectiveStart.Date.AddDays(i))
                                      .ToList();

            analytics.IncompletionTrend = allDates.Select(d => new DateMetric
            {
                Date       = d,
                Count      = trendDict.TryGetValue(d, out var c) ? c : 0,
                Percentage = totalIncomplete > 0 && trendDict.TryGetValue(d, out var c2)
                             ? (double)c2 / totalIncomplete * 100 : 0
            }).ToList();

            if (analytics.IncompletionTrend.Any())
            {
                analytics.AverageIncompletePerDay = analytics.IncompletionTrend.Average(t => t.Count);
                analytics.PeakIncompleteCount     = analytics.IncompletionTrend.Max(t => t.Count);
                analytics.LowestIncompleteCount   = analytics.IncompletionTrend.Min(t => t.Count);
            }

            // ── SQL aggregate: completion trend ──────────────────────────────────
            analytics.CompletionTrend = (await tasksBase
                .Where(t => t.LSW_IsCompleted == "Yes" && t.LSW_CompletedAt.HasValue)
                .GroupBy(t => t.LSW_CompletedAt!.Value.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .OrderBy(x => x.Date)
                .ToListAsync())
                .Select(x => new DateMetric
                {
                    Date       = x.Date,
                    Count      = x.Count,
                    Percentage = totalCompleted > 0 ? (double)x.Count / totalCompleted * 100 : 0
                }).ToList();

            // ── SQL aggregate: incomplete by category ────────────────────────────
            var catSql = await tasksBase
                .Where(t => !string.IsNullOrEmpty(t.LSW_Category))
                .GroupBy(t => t.LSW_Category!)
                .Select(g => new
                {
                    Category   = g.Key,
                    Total      = g.Count(),
                    Incomplete = g.Count(t => t.LSW_IsCompleted == "No")
                })
                .OrderByDescending(x => x.Incomplete)
                .ToListAsync();

            int maxCatIncomplete = catSql.Any() ? catSql.Max(x => x.Incomplete) : 1;
            analytics.IncompleteByCategory = catSql.Select(x => new CategoryMetric
            {
                Category       = x.Category,
                TotalTasks     = x.Total,
                IncompleteTasks= x.Incomplete,
                IncompleteRate = totalIncomplete > 0 ? (double)x.Incomplete / totalIncomplete * 100 : 0,
                BarWidth       = maxCatIncomplete > 0 ? (double)x.Incomplete / maxCatIncomplete * 300 : 0
            }).ToList();

            // ── SQL aggregate: top incomplete reasons ────────────────────────────
            var reasonSql = await tasksBase
                .Where(t => t.LSW_IsCompleted == "No" && !string.IsNullOrEmpty(t.LSW_IncReason))
                .GroupBy(t => t.LSW_IncReason!)
                .Select(g => new { Reason = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(10)
                .ToListAsync();

            int maxReason = reasonSql.Any() ? reasonSql.Max(x => x.Count) : 1;
            analytics.TopIncompleteReasons = reasonSql.Select(x => new ReasonMetric
            {
                Reason     = x.Reason,
                Count      = x.Count,
                Percentage = totalIncomplete > 0 ? (double)x.Count / totalIncomplete * 100 : 0,
                BarWidth   = maxReason > 0 ? (double)x.Count / maxReason * 100 : 0
            }).ToList();

            // ── SQL aggregate: supervisor rankings ───────────────────────────────
            var supIds = await supervisorsBase
                .Select(s => new { s.LSW_SupervisorID, s.LSW_SupervisorName, Email = s.Title })
                .ToListAsync();

            var supTaskSql = await tasksBase
                .Where(t => t.LSW_SupervisorID != null)
                .GroupBy(t => t.LSW_SupervisorID!)
                .Select(g => new
                {
                    SupervisorID = g.Key,
                    Total        = g.Count(),
                    Completed    = g.Count(t => t.LSW_IsCompleted == "Yes"),
                    Incomplete   = g.Count(t => t.LSW_IsCompleted == "No")
                })
                .ToListAsync();

            var supTaskDict = supTaskSql.ToDictionary(x => x.SupervisorID);
            analytics.SupervisorRankings = supIds
                .Where(s => supTaskDict.ContainsKey(s.LSW_SupervisorID))
                .Select(s =>
                {
                    var d = supTaskDict[s.LSW_SupervisorID];
                    var rate = d.Total > 0 ? (double)d.Completed / d.Total * 100 : 0;
                    return new SupervisorPerformance
                    {
                        SupervisorName  = s.LSW_SupervisorName ?? "Unknown",
                        SupervisorEmail = s.Email ?? "",
                        TotalTasks      = d.Total,
                        CompletedTasks  = d.Completed,
                        IncompleteTasks = d.Incomplete,
                        CompletionRate  = rate,
                        IncompleteRate  = d.Total > 0 ? (double)d.Incomplete / d.Total * 100 : 0,
                        PerformanceLevel = rate >= 90 ? "Excellent" : rate >= 75 ? "Good" : rate >= 60 ? "Fair" : "Needs Attention",
                        PerformanceColor = rate >= 90 ? "#66BB6A" : rate >= 75 ? "#5C6BC0" : rate >= 60 ? "#FFA726" : "#EF5350"
                    };
                })
                .OrderByDescending(p => p.CompletionRate)
                .ToList();

            // ── SQL aggregate: incomplete by day of week ─────────────────────────
            analytics.IncompleteByDayOfWeek = (await tasksBase
                .Where(t => t.LSW_IsCompleted == "No" && t.LSW_Date.HasValue)
                .Select(t => new { t.LSW_Date })
                .ToListAsync())
                .GroupBy(t => t.LSW_Date!.Value.DayOfWeek.ToString())
                .ToDictionary(g => g.Key, g => g.Count());

            // ── Recent incompletes — limit to 50 rows in SQL ─────────────────────
            analytics.RecentIncompletes = (await tasksBase
                .Where(t => t.LSW_IsCompleted == "No")
                .Include(t => t.Supervisor)
                .OrderByDescending(t => t.LSW_Date)
                .Take(50)
                .ToListAsync())
                .Select(t => new IncompleteTaskRecord
                {
                    TaskName       = t.TaskName ?? "Unnamed Task",
                    Category       = t.LSW_Category ?? "Uncategorized",
                    SupervisorName = t.Supervisor?.LSW_SupervisorName ?? "Unknown",
                    DateAssigned   = t.LSW_Date,
                    Reason         = t.LSW_IncReason ?? "No reason provided",
                    Comments       = t.LSW_Comments ?? ""
                }).ToList();

            // ── Raw export data — limit to 5 000 rows in SQL ─────────────────────
            analytics.RawTasksData = (await tasksBase
                .Include(t => t.Supervisor)
                .OrderByDescending(t => t.LSW_Date)
                .Take(5000)
                .ToListAsync())
                .Select(t => new RawTaskRecord
                {
                    ChecklistId      = t.LSW_ChecklistID,
                    TaskName         = t.TaskName ?? string.Empty,
                    Category         = t.LSW_Category ?? string.Empty,
                    TaskType         = t.LSW_TaskType ?? string.Empty,
                    SupervisorName   = t.Supervisor?.LSW_SupervisorName ?? string.Empty,
                    SupervisorEmail  = t.AssignedTo ?? string.Empty,
                    DateAssigned     = t.LSW_Date,
                    Status           = t.LSW_IsCompleted ?? string.Empty,
                    CompletedAt      = t.LSW_CompletedAt,
                    Priority         = t.LSW_Priority ?? string.Empty,
                    IncompleteReason = t.LSW_IncReason ?? string.Empty,
                    Comments         = t.LSW_Comments ?? string.Empty
                }).ToList();

            return analytics;
        }
    }
}
