using GMS_Project.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GMS_Project.ViewModels
{
    public class EmployeeListVM
    {
        public int EmployeeId { get; set; }
        public string? Name { get; set; }

        public string? Role { get; set; }

        public string? SalaryType { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Salary { get; set; }
        public string? Status { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
