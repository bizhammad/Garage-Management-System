using GMS_Project.Models;
using System.ComponentModel.DataAnnotations;

namespace GMS_Project.ViewModels
{
    public class BookingListVM
    {
        
        public int ID { get; set; } 

        public int CustomerID { get; set; }
        public int? VehicleCustomerID { get; set; }
        public int VehicleID { get; set; }


        public string? CustomerName { get; set; }
        public string? CustomerPhone { get; set; }
        public string? CustomerAddress { get; set; }

        public string? VehicleMake { get; set; }   
        public string? VehicleModel { get; set; }
        public string? VehiclePlateNo { get; set; }
        public string? VehicleYear { get; set; }

        public int? EmployeeID { get; set; }
        public string? EmployeeName { get; set; }

        public DateTime BookingDate { get; set; }
        public DateTime DeliveryDate { get; set; }

        public string? Status { get; set; } = "Pending";

        public string? Remarks { get; set; } = "";

        public DateTime? CreatedAt { get; set; } = DateTime.Now;
        public List<BookingServiceVM> Services { get; set; } = new List<BookingServiceVM>();


    }


    public class BookingServiceVM
    {
       

        public string? ServiceName { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public List<BookingService>? Services { get; set; } = new List<BookingService>();
        public List<VehicleDetailsVM> Vehicles { get; set; } = new List<VehicleDetailsVM>();


    }

}
