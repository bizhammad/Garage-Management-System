using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GMS_Project.Models
{
    public class BookingService
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public int BookingID { get; set; }

        [Required]
        public string? ServiceName { get; set; } = " ";

        public string? Description { get; set; }
        

        [Required]
        [Column(TypeName = "decimal(18, 2)")]

        public decimal? ServicePrice { get; set; }

        [Required]
        public int? Quantity { get; set; }

        public DateTime? CreatedAt { get; set; }

        public Booking? Booking { get; set; }
        
    }
}
