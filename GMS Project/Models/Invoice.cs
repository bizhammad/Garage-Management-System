using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GMS_Project.Models
{
    public class Invoice
    {
        [Key]
        public int ID { get; set; }

        [ForeignKey("Booking")]
        public int BookingID { get; set; }

        [Required]
        public DateTime InvoiceDate { get; set; } = DateTime.Now;

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal ServiceTotal { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Discount { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal VatAmount { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal GrandTotal { get; set; }

        [Required]
        public string? PaymentMethod { get; set; }

        [Required]
        public string? PaymentStatus { get; set; }

        public DateTime? CreatedAt { get; set; }


        public Booking? Booking { get; set; }
    }
}