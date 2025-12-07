using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GMS_Project.Models
{
    // Defines a single service type offered by the garage (e.g., "Oil Change", "Tire Rotation").
    public class Service
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public string? Name { get; set; }

        public string? Description { get; set; }

        
        [Required]
        [Column(TypeName = "decimal(18, 2)")] 
        public decimal? Price { get; set; }

        public DateTime? CreatedAt { get; set; } = DateTime.Now;


      
    }
}