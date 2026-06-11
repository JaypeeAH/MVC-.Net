using System;
using System.Collections.Generic;

namespace ASPTRAINING.Models;

public partial class RefDepartment
{
    public int DepartmentId { get; set; }

    public string? DepartmentName { get; set; }

    public virtual ICollection<RefUser> RefUsers { get; set; } = new List<RefUser>();
}
