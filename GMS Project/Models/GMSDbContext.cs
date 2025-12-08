using Microsoft.EntityFrameworkCore;
using GMS_Project.Models;

namespace GMS_Project.Data
{
    public class GMSDbContext : DbContext
    {
        public GMSDbContext(DbContextOptions<GMSDbContext> options)
            : base(options)
        {
        }

        // Core Models
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<InventoryPurchase> InventoryPurchases { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Attendance> Attendance { get; set; }

        public DbSet<Salary> Salaries { get; set; }

        // Junction Table
        public DbSet<BookingService> BookingServices { get; set; }
        public DbSet<AttendanceSession> AttendanceSessions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // -----------------------
            // Customer → Vehicle (1:M)
            // -----------------------
            modelBuilder.Entity<Vehicle>()
                .HasOne(v => v.Customer)
                .WithMany(c => c.Vehicles)
                .HasForeignKey(v => v.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // -----------------------
            // Booking → Customer (1:M)
            // -----------------------
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Customer)
                .WithMany(c => c.Bookings)
                .HasForeignKey(b => b.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // -----------------------
            // Booking → Vehicle (1:M)
            // -----------------------
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Vehicle)
                .WithMany(v => v.Bookings)
                .HasForeignKey(b => b.VehicleId)
                .OnDelete(DeleteBehavior.Restrict);

            // -----------------------
            // Booking → Employee (1:M)
            // -----------------------
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Employee)
                .WithMany(e => e.Bookings)
                .HasForeignKey(b => b.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict); // manually handle deletes

            // -----------------------
            // Attendance → Employee
            // -----------------------
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Employee)
                .WithMany()
                .HasForeignKey(a => a.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // -----------------------
            // Salary → Employee (1:M)
            // -----------------------
            modelBuilder.Entity<Salary>()
                .HasOne(s => s.Employee)
                .WithMany(e => e.SalaryRecords)
                .HasForeignKey(s => s.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // -----------------------
            // Expense → Employee (OPTIONAL)
            // -----------------------
            // Removed CreatedByEmployee relationship completely  
            // to avoid EmployeeId1 shadow keys

            // -----------------------
            // Attendance Composite Key
            // -----------------------
            modelBuilder.Entity<Attendance>()
                .HasKey(a => new { a.SessionID, a.EmployeeId });

            // -----------------------
            // Attendance → Employee (1:M)
            // -----------------------
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Employee)
                .WithMany(e => e.AttendanceRecords)
                .HasForeignKey(a => a.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // -----------------------
            // Attendance → AttendanceSession (1:M)
            // -----------------------
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.AttendanceSession)
                .WithMany(s => s.Attendances)
                .HasForeignKey(a => a.SessionID)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
