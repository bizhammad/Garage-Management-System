using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GMS_Project.Models
{
    public class Salary
    {
        
        [Key]
        public int ID { get; set; }

        
        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }

        [Required]
        public int? Month { get; set; }
        [Required]
        public int? Year { get; set; }


        [Required]
        public int TotalPresent { get; set; }

        [Required]
        public int TotalHalfDay { get; set; }

        [Required]
        public int TotalAbsent { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")] 
        public decimal CalculatedSalary { get; set; }

        public DateTime? GeneratedAt { get; set; }


        public Employee? Employee { get; set; }
    }
}