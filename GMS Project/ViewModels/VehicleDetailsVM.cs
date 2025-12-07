using System;
using System.Collections.Generic;

namespace GMS_Project.ViewModels
{
    public class VehicleDetailsVM
    {
        // Vehicle info
        public int ID { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public string Year { get; set; }
        public string PlateNo { get; set; }
        public string Color { get; set; }
        public string ChassisNo { get; set; }
        public DateTime? CreatedAt { get; set; }

        // Customer info
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerAddress { get; set; }

        // Bookings
        public List<BookingVM> Bookings { get; set; } = new();
    }

    public class BookingVM
    {
        public int ID { get; set; }
        public DateTime BookingDate { get; set; }
        public string Service { get; set; }
        public string Status { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
