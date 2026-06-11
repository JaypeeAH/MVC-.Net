using System;
using System.Collections.Generic;

namespace Compass.Web.Models;

public partial class LswTaskTemplatesDim
{
    public int LswTaskId { get; set; }

    public string? TaskName { get; set; }

    public string? LswDescription { get; set; }

    public string? LswTaskType { get; set; }

    public string? LswCategory { get; set; }

    public virtual ICollection<LswChecklist> LswChecklists { get; set; } = new List<LswChecklist>();

    public virtual ICollection<LswVolume> LswVolumes { get; set; } = new List<LswVolume>();
}
