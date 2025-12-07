using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GMS_Project.ViewModels
{
    public class VehicleListVM
    {
        public int ID { get; set; }
        [Required]
        public int CustomerId { get; set; }
        public string? CustomerName { get; set; }

        public string? Make { get; set; }

        public string? Model { get; set; }


        public string? Year { get; set; }

        public string? PlateNo { get; set; }

        public string? Color { get; set; }

        public string? ChassisNo { get; set; }

        public DateTime? CreatedAt { get; set; }

    }

}

