using System.ComponentModel.DataAnnotations;

namespace GMS_Project.Models
{
    public class AttendanceSession
    {
        [Key]
        public int SessionID { get; set; }
        public DateTime? Date { get; set; }
        public int? Absents {get; set;}

        public ICollection<Attendance>? Attendances { get; set; }
    }
}
