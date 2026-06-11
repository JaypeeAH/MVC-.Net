using System;
using System.Collections.Generic;

namespace ASPTRAINING.Models;

public partial class RefUser
{
    public long UserId { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? Email { get; set; }

    public string? EmployeeId { get; set; }

    public int? DepartmentId { get; set; }

    public DateOnly? HireDate { get; set; }

    public virtual RefDepartment? Department { get; set; }

    public virtual ICollection<TblAttendance> TblAttendances { get; set; } = new List<TblAttendance>();
}
