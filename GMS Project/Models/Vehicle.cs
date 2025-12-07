using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GMS_Project.Models
{
    // Represents a vehicle owned by a customer.
    public class Vehicle
    {
        
        [Key]
        public int ID { get; set; }

        
        [Required]
        [ForeignKey("Customer")] 
        public int CustomerId { get; set; }

        
        [Required]
        public string? Make { get; set; }

        
        [Required]
        public string? Model { get; set; }

        
        public string? Year { get; set; }

        
        [Required]
        public string? PlateNo { get; set; }

        
        public string? Color { get; set; }

        
        public string? ChassisNo { get; set; }

        public DateTime? CreatedAt { get; set; } = DateTime.Now;

        

        
        public Customer? Customer { get; set; }

        // Collection of all jobs/bookings associated with this vehicle (Added inverse property)
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}