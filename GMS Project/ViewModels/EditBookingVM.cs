using GMS_Project.Models;
using System.ComponentModel.DataAnnotations;

namespace GMS_Project.ViewModels
{
    public class EditBookingVM
    {
        public int ID { get; set; }

        // Customer & Vehicle
        [Display(Name = "Customer")]
        public int CustomerID { get; set; }
        public int? VehicleCustomerID { get; set; }
        [Display(Name = "Vehicle")]
        public int VehicleID { get; set; }

        public string? CustomerName { get; set; }
        public string? CustomerPhone { get; set; }
        public string? CustomerAddress { get; set; }

        public string? VehicleMake { get; set; }
        public string? VehicleModel { get; set; }
        public string? VehiclePlateNo { get; set; }
        public string? VehicleYear { get; set; }

        // Employee & Status
        [Display(Name = "Employee")]
        public int? EmployeeID { get; set; }
        public string? EmployeeName { get; set; }

        [Required]
        public string Status { get; set; } = "Pending";

        [Display(Name = "Booking Date")]
        public DateTime BookingDate { get; set; }

        [Display(Name = "Delivery Date")]
        public DateTime DeliveryDate { get; set; }

        public string? Remarks { get; set; } = "";

        public DateTime? CreatedAt { get; set; } = DateTime.Now;

        // Booking services
        public List<EditBookingServiceVM> Services { get; set; } = new List<EditBookingServiceVM>();

        // Invoice check
        public bool InvoiceExists { get; set; } = false;
        public int? InvoiceId { get; set; }
    }

    public class EditBookingServiceVM
    {
        public string? ServiceName { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
