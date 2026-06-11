using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ASPTrainingAttendance.Models;

public partial class RefUser
{
    public int UserId { get; set; }

    [Required(ErrorMessage = "First Name is required")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "First Name should be within 2-50 characters")]
    [Display(Name = "First Name")]
    public string FirstName { get; set; } = null!;

    [Required(ErrorMessage = "Last Name is required")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Last Name should be within 2-50 characters")]
    [Display(Name = "Last Name")]
    public string LastName { get; set; } = null!;

    [EmailAddress(ErrorMessage = "Invalid email address")]
    [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
    [Display(Name = "Email Address")]
    public string? Email { get; set; }

  [StringLength(20, ErrorMessage = "Employee ID cannot exceed 20 characters")]
    [Display(Name = "Employee ID")]
    public string? EmployeeId { get; set; }

    [Display(Name = "Department")]
    public int? DepartmentId { get; set; }

    [Display(Name = "Hire Date")]
    [DataType(DataType.Date)]
    public DateOnly? HiredDate { get; set; }

    public virtual ICollection<TblAttendance> TblAttendances { get; set; } = new List<TblAttendance>();
}
