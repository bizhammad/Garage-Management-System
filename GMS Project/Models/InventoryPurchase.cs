using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GMS_Project.Models
{
    public class InventoryPurchase
    {
        [Key]
        public int ID { get; set; }

        [ForeignKey("Booking")]
        public int? BookingID { get; set; }

        [Required]
        public string? Name { get; set; }

        public string? SupplierName { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")] 
        public decimal CostPrice { get; set; }

        [Required]
        public decimal Quantity { get; set; }

        public string? MeasureUnit { get; set; }

        public DateTime? CreatedAt { get; set; }

        public Booking? Booking { get; set; }
    }
}
