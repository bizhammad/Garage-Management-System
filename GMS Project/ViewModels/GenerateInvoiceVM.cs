using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GMS_Project.ViewModels
{
    public class GenerateInvoiceVM
    {
        // Primary fields for Invoice model
        [Required(ErrorMessage = "Booking ID is required")]
        [Display(Name = "Booking ID")]
        public int BookingID { get; set; }

        [Required(ErrorMessage = "Invoice date is required")]
        [Display(Name = "Invoice Date")]
        [DataType(DataType.DateTime)]
        public DateTime InvoiceDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Service total is required")]
        [Display(Name = "Service Total")]
        [Range(0, double.MaxValue, ErrorMessage = "Service total must be a positive value")]
        [DataType(DataType.Currency)]
        public decimal ServiceTotal { get; set; }

        [Required(ErrorMessage = "Discount is required")]
        [Display(Name = "Discount")]
        [Range(0, double.MaxValue, ErrorMessage = "Discount must be a positive value")]
        [DataType(DataType.Currency)]
        public decimal Discount { get; set; }

        [Required(ErrorMessage = "VAT amount is required")]
        [Display(Name = "VAT Amount")]
        [Range(0, double.MaxValue, ErrorMessage = "VAT amount must be a positive value")]
        [DataType(DataType.Currency)]
        public decimal VatAmount { get; set; } = 0; // Always 0 as requested

        [Required(ErrorMessage = "Grand total is required")]
        [Display(Name = "Grand Total")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Grand total must be greater than 0")]
        [DataType(DataType.Currency)]
        public decimal GrandTotal { get; set; }

        [Required(ErrorMessage = "Payment method is required")]
        [Display(Name = "Payment Method")]
        [StringLength(50, ErrorMessage = "Payment method cannot exceed 50 characters")]
        public string PaymentMethod { get; set; }

        [Required(ErrorMessage = "Payment status is required")]
        [Display(Name = "Payment Status")]
        [StringLength(20, ErrorMessage = "Payment status cannot exceed 20 characters")]
        public string PaymentStatus { get; set; }

        [Display(Name = "Remarks")]
        [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters")]
        public string Remarks { get; set; }

        // Display only fields (readonly in view)
        [Display(Name = "Customer Name")]
        public string CustomerName { get; set; }

        [Display(Name = "Customer Phone")]
        public string CustomerPhone { get; set; }

        [Display(Name = "Customer Email")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string CustomerEmail { get; set; }

        [Display(Name = "Customer Address")]
        public string CustomerAddress { get; set; }

        [Display(Name = "Vehicle Make")]
        public string VehicleMake { get; set; }

        [Display(Name = "Vehicle Model")]
        public string VehicleModel { get; set; }

        [Display(Name = "Vehicle Year")]
        public string VehicleYear { get; set; }

        [Display(Name = "Vehicle Plate No")]
        public string VehiclePlateNo { get; set; }

        [Display(Name = "Booking Status")]
        public string Status { get; set; }

        [Display(Name = "Booking Date")]
        [DataType(DataType.DateTime)]
        public DateTime BookingDate { get; set; }

        [Display(Name = "Delivery Date")]
        [DataType(DataType.DateTime)]
        public DateTime DeliveryDate { get; set; }

        // Services list
        public List<BookingServiceVM> Services { get; set; } = new List<BookingServiceVM>();

        // Helper properties
        public decimal Subtotal => ServiceTotal - Discount;

        // Payment method options for dropdown
        public List<string> PaymentMethodOptions => new List<string>
        {
            "Credit/Debit Card",
            "Bank Transfer",
            "QR Code",
            "Cash"
        };

        // Payment status options for dropdown
        public List<string> PaymentStatusOptions => new List<string>
        {
            "Paid",
            "Not Paid"
        };
    }
}