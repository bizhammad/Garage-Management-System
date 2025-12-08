using System.ComponentModel.DataAnnotations;

namespace GMS_Project.ViewModels
{
    public class ViewAttendanceViewModel
    {
        [Required(ErrorMessage = "Please select a date")]
        [DataType(DataType.Date)]
        [Display(Name = "Select Date")]
        public DateTime SelectedDate { get; set; }

        public List<AttendanceRecord>? AttendanceRecords { get; set; }
        public int? SessionId { get; set; }
        public DateTime? SessionDate { get; set; }
    }

    public class AttendanceRecord
    {
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string? Role { get; set; }
        public string? Status { get; set; }
    }
}