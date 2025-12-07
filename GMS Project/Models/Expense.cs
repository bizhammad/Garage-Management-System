using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GMS_Project.Models
{
    public class Expense
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public string? Category { get; set; }

        public string? Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")] // Ensure precise decimal storage
        public decimal Amount { get; set; }

        [Required]
        public DateOnly Date { get; set; }

        [ForeignKey("CreatedBy")] 
        public int? CreatedByEmployeeID { get; set; }

        public DateTime? CreatedAt { get; set; }

        public Employee? CreatedByEmployee { get; set; }
    }
}