using System.ComponentModel.DataAnnotations;

namespace GMS_Project.ViewModels
{
    public class AddAttendanceViewModel
    {
        [Required(ErrorMessage = "Please select a date")]
        [DataType(DataType.Date)]
        [Display(Name = "Attendance Date")]
        public DateTime AttendanceDate { get; set; } = DateTime.Today;

        public bool DateHasSession { get; set; }
        public List<EmployeeAttendance>? Employees { get; set; }

        [Display(Name = "Apply to all")]
        public string? BulkStatus { get; set; }
    }

    public class EmployeeAttendance
    {
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string? Role { get; set; }

        [Required(ErrorMessage = "Select status")]
        public string? Status { get; set; }
    }

    public class EditAttendanceViewModel
    {
        [Required]
        public DateTime AttendanceDate { get; set; }

        public int SessionId { get; set; }
        public List<EmployeeAttendance>? Employees { get; set; }

        [Display(Name = "Apply to all")]
        public string? BulkStatus { get; set; }
    }
}