using System;
using System.Collections.Generic;

namespace CompassWpf.Models
{
    /// <summary>
    /// Comprehensive analytics for manager dashboard
    /// </summary>
    public class ManagerAnalytics
    {
        // Overview Metrics
        public int TotalSupervisors { get; set; }
        public int ActiveSupervisors { get; set; }
        public int TotalTasksAssigned { get; set; }
        public int TotalIncomplete { get; set; }
        public double OverallCompletionRate { get; set; }
        public double IncompleteRate { get; set; }
        
        // Chart Statistics
        public double AverageIncompletePerDay { get; set; }
        public int PeakIncompleteCount { get; set; }
        public int LowestIncompleteCount { get; set; }
        
        // Trend Data (for line charts)
        public List<DateMetric> IncompletionTrend { get; set; } = new();
        public List<DateMetric> CompletionTrend { get; set; } = new();
        
        // Categorical Analysis (for bar charts)
        public List<CategoryMetric> IncompleteByCategory { get; set; } = new();
        public List<ReasonMetric> TopIncompleteReasons { get; set; } = new();
        public List<SupervisorPerformance> SupervisorRankings { get; set; } = new();
        
        // Time-based Analysis
        public Dictionary<string, int> IncompleteByDayOfWeek { get; set; } = new();
        public Dictionary<string, int> IncompleteByTimeOfDay { get; set; } = new();
        
        // Detailed Incomplete Records
        public List<IncompleteTaskRecord> RecentIncompletes { get; set; } = new();

        // Raw task data for export (all statuses, respects active filters)
        public List<RawTaskRecord> RawTasksData { get; set; } = new();
    }
    
    public class DateMetric
    {
        public DateTime Date { get; set; }
        public int Count { get; set; }
        public double Percentage { get; set; }
    }
    
    public class CategoryMetric
    {
        public string Category { get; set; } = string.Empty;
        public int TotalTasks { get; set; }
        public int IncompleteTasks { get; set; }
        public double IncompleteRate { get; set; }
        public double BarWidth { get; set; } // For visualization
    }
    
    public class ReasonMetric
    {
        public string Reason { get; set; } = string.Empty;
        public int Count { get; set; }
        public double Percentage { get; set; }
        public double BarWidth { get; set; } // For visualization
    }
    
    public class SupervisorPerformance
    {
        public string SupervisorName { get; set; } = string.Empty;
        public string SupervisorEmail { get; set; } = string.Empty;
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int IncompleteTasks { get; set; }
        public double CompletionRate { get; set; }
        public double IncompleteRate { get; set; }
        public string PerformanceLevel { get; set; } = string.Empty; // Excellent, Good, Needs Attention
        public string PerformanceColor { get; set; } = string.Empty;
    }
    
    public class IncompleteTaskRecord
    {
        public string TaskName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string SupervisorName { get; set; } = string.Empty;
        public DateTime? DateAssigned { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string Comments { get; set; } = string.Empty;
    }

    public class RawTaskRecord
    {
        public int ChecklistId { get; set; }
        public string TaskName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string TaskType { get; set; } = string.Empty;
        public string SupervisorName { get; set; } = string.Empty;
        public string SupervisorEmail { get; set; } = string.Empty;
        public DateTime? DateAssigned { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime? CompletedAt { get; set; }
        public string Priority { get; set; } = string.Empty;
        public string IncompleteReason { get; set; } = string.Empty;
        public string Comments { get; set; } = string.Empty;
    }
}
