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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // -----------------------
            // Customer → Vehicle
            // -----------------------
            modelBuilder.Entity<Vehicle>()
                .HasOne(v => v.Customer)
                .WithMany(c => c.Vehicles)
                .HasForeignKey(v => v.CustomerId)
                .OnDelete(DeleteBehavior.Restrict); // avoid multiple cascade paths

            // -----------------------
            // Booking → Customer
            // -----------------------
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Customer)
                .WithMany(c => c.Bookings)
                .HasForeignKey(b => b.CustomerId)
                .OnDelete(DeleteBehavior.Restrict); // manually handle deletes

            // -----------------------
            // Booking → Vehicle
            // -----------------------
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Vehicle)
                .WithMany(v => v.Bookings)
                .HasForeignKey(b => b.VehicleId)
                .OnDelete(DeleteBehavior.Restrict); // manually handle deletes

            // -----------------------
            // Booking → Employee
            // -----------------------
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Employee)
                .WithMany()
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
            // Salaries → Employee
            // -----------------------
            modelBuilder.Entity<Salary>()
                .HasOne(s => s.Employee)
                .WithMany()
                .HasForeignKey(s => s.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // -----------------------
            // Expenses → Employee
            // -----------------------
            modelBuilder.Entity<Expense>()
                .HasOne(e => e.CreatedByEmployee)
                .WithMany()
                .HasForeignKey(e => e.CreatedByEmployeeID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
