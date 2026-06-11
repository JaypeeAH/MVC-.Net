using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ASPTrainingAttendance.Models;

public partial class RefDepartment
{
    public int DepartmentId { get; set; }

    [Required(ErrorMessage = "Department Name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Department Name should be within 2-100 characters")]

    
    public string DepartmentName { get; set; } = null!;
}
