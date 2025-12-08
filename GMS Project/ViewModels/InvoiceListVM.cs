using System;

namespace GMS_Project.ViewModels 
{
    public class InvoiceListVM
    {
        public int ID { get; set; }
        public int BookingID { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal GrandTotal { get; set; }
        public string? PaymentMethod { get; set; }
        public string? PaymentStatus { get; set; }
        public DateTime CreatedAt { get; set; }

        // Customer information
        public string? CustomerName { get; set; }
        public string? CustomerPhone { get; set; }

        // Vehicle information
        public string? VehicleMake { get; set; }
        public string? VehicleModel { get; set; }
        public string? VehiclePlateNo { get; set; }

        // Optional: Add formatted properties for display
        public string? FormattedGrandTotal => GrandTotal.ToString("C");
        public string? FormattedInvoiceDate => InvoiceDate.ToString("MM/dd/yyyy");
        public string? FormattedCreatedAt => CreatedAt.ToString("MM/dd/yyyy hh:mm tt");
    }
}