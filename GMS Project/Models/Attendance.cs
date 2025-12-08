using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GMS_Project.Models
{
    public class Attendance
    {
        [Key]
        public int AttendanceId { get; set; } // Add primary key

        public int SessionID { get; set; }
        public int EmployeeId { get; set; }

        [Required]
        public string? Status { get; set; }

        public Employee? Employee { get; set; }

        [ForeignKey("SessionID")]
        public AttendanceSession? AttendanceSession { get; set; }
    }
}
