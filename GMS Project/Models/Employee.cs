using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GMS_Project.Models
{

    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }

        [Required]
        public string? Name { get; set; }

        [Required]
        public string? Role { get; set; }

        [Required]
        public SalaryTypeEnum SalaryType { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")] 
        public decimal? Salary { get; set; }

        [Required]
        public string? Status { get; set; }

        public DateTime? CreatedAt { get; set; } = DateTime.Now;

        // 1. Bookings assigned to this employee (from Booking model)
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

        // 2. Expenses created by this employee (from Expense model)
        public ICollection<Expense> Expenses { get; set; } = new List<Expense>();

        // 3. Attendance records for this employee (from Attendance model)
        public ICollection<Attendance> AttendanceRecords { get; set; } = new List<Attendance>();

        // 4. Salary records generated for this employee (from Salary model)
        public ICollection<Salary> SalaryRecords { get; set; } = new List<Salary>();


    }
}