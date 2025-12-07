using System;
using System.ComponentModel.DataAnnotations;

namespace GMS_Project.Models
{
    public class Booking
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public int? CustomerId { get; set; }

        [Required]
        public int? VehicleId { get; set; }

        [Required]
        public int? EmployeeId { get; set; }  // primary employee


        [Required]
        public DateTime BookingDate { get; set; }

        public DateTime? DeliveryDate { get; set; } // added column

        [Required]
        public string? Status { get; set; }

        [Required]
        public string? Remarks { get; set; }

        public DateTime? CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public Customer? Customer { get; set; }
        public Vehicle? Vehicle { get; set; }
        public Employee? Employee { get; set; }
        public ICollection<BookingService> BookingServices { get; set; } = new List<BookingService>();
    }
}
