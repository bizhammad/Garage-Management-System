using System.ComponentModel.DataAnnotations;

namespace GMS_Project.Models
{
    public class Customer
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string? Name { get; set; }
        public string? Address { get; set; }
        [Required]
        public string? Phone { get; set; }
        public string? Email { get; set; }

        public DateTime? CreatedAt { get; set; } 

        public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    }
}
