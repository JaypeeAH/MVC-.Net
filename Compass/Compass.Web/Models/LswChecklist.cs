using System;
using System.Collections.Generic;

namespace Compass.Web.Models;

public partial class LswChecklist
{
    public int LswChecklistId { get; set; }

    public int LswTaskId { get; set; }

    public int LswSupervisorId { get; set; }

    public string? TaskName { get; set; }

    public string? TaskDescription { get; set; }

    public string? AssignedTo { get; set; }

    public DateTime? LswDate { get; set; }

    public string? LswIsCompleted { get; set; }

    public DateTime? LswCompletedAt { get; set; }

    public string? LswPriority { get; set; }

    public string? LswIncReason { get; set; }

    public string? LswComments { get; set; }

    public string? LswTaskType { get; set; }

    public string? LswCategory { get; set; }

    public virtual LswSupervisorDim LswSupervisor { get; set; } = null!;

    public virtual LswTaskTemplatesDim LswTask { get; set; } = null!;
}
