using System.ComponentModel.DataAnnotations;

namespace GMS_Project.Models
{
    public class AttendanceSession
    {
        [Key]
        public int SessionID { get; set; }

        [Required]
        public DateTime Date { get; set; } // Change to non-nullable

        public int? Absents { get; set; }

        public DateTime? CreatedAt { get; set; } = DateTime.Now;

        public ICollection<Attendance>? Attendances { get; set; }
    }
}
