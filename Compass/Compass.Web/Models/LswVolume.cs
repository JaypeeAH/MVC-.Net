using System;
using System.Collections.Generic;

namespace Compass.Web.Models;

public partial class LswVolume
{
    public int LswVolumeId { get; set; }

    public int LswTaskId { get; set; }

    public int LswSupervisorId { get; set; }

    public int? LswBacklog { get; set; }

    public int? LswCompleted { get; set; }

    public int? LswNew { get; set; }

    public int? LswOnDeck { get; set; }

    public int? LswOnLeave { get; set; }

    public DateTime? LswDate { get; set; }

    public virtual LswSupervisorDim LswSupervisor { get; set; } = null!;

    public virtual LswTaskTemplatesDim LswTask { get; set; } = null!;
}
