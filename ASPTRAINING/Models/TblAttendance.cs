using System;
using System.Collections.Generic;

namespace ASPTRAINING.Models;

public partial class TblAttendance
{
    public long AttendanceId { get; set; }

    public long? UserId { get; set; }

    public DateOnly? AttendanceDate { get; set; }

    public DateTime? CheckInTime { get; set; }

    public DateTime? CheckOutTime { get; set; }

    public string? Status { get; set; }

    public string? Notes { get; set; }

    public virtual RefUser? User { get; set; }
}
