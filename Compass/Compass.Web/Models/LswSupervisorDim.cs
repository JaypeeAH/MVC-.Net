using System;
using System.Collections.Generic;

namespace Compass.Web.Models;

public partial class LswSupervisorDim
{
    public int LswSupervisorId { get; set; }

    public string Title { get; set; } = null!;

    public string? LswSupervisorName { get; set; }

    public string? LswRole { get; set; }

    public string? LswDepartment { get; set; }

    public string? LswIsActive { get; set; }

    public string? LswManagerEmail { get; set; }

    public string? LswPosition { get; set; }

    public string? LswDirectorEmail { get; set; }

    public string? LswSupervisorEmail { get; set; }

    public virtual ICollection<LswChecklist> LswChecklists { get; set; } = new List<LswChecklist>();

    public virtual ICollection<LswVolume> LswVolumes { get; set; } = new List<LswVolume>();
}
