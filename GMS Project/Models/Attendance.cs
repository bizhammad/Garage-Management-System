using System;
using System.ComponentModel.DataAnnotations;

namespace GMS_Project.Models
{
    public class Attendance
    {
        public int SessionID { get; set; }
        public int EmployeeId { get; set; }

        [Required]
        public DateOnly Date { get; set; }

        [Required]
        public string? Status { get; set; }

        public Employee? Employee { get; set; }
        public AttendanceSession? AttendanceSession { get; set; }
    }
}
