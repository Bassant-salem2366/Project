using System.ComponentModel.DataAnnotations;

namespace ParkingSystem.Models
{
    public class Vehicle
    {
        public int NUM { get; set; }
        public string Char { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string Modle { get; set; } = string.Empty;
        public int Driver_ID { get; set; }
        public string? Spot_Num { get; set; }
    }

    public class VehicleListItem
    {
        public string PlateNumber { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string Modle { get; set; } = string.Empty;
        public string Driver_Name { get; set; } = string.Empty;
        public string? Spot_Num { get; set; }
    }

    public class CreateVehicleViewModel
    {
        [Required(ErrorMessage = "Plate number is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Plate number must be a positive number.")]
        [Display(Name = "Plate Numbers")]
        public int NUM { get; set; }

        [Required(ErrorMessage = "Plate letters are required.")]
        [StringLength(10, MinimumLength = 1, ErrorMessage = "Plate letters must be 1 to 10 characters.")]
        [Display(Name = "Plate Letters")]
        public string Char { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vehicle type is required.")]
        [StringLength(30, ErrorMessage = "Vehicle type cannot exceed 30 characters.")]
        [Display(Name = "Vehicle Type")]
        public string Type { get; set; } = string.Empty;

        [Required(ErrorMessage = "Color is required.")]
        [StringLength(30, ErrorMessage = "Color cannot exceed 30 characters.")]
        [Display(Name = "Color")]
        public string Color { get; set; } = string.Empty;

        [Required(ErrorMessage = "Model is required.")]
        [StringLength(50, ErrorMessage = "Model cannot exceed 50 characters.")]
        [Display(Name = "Model")]
        public string Modle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select an owner.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid owner.")]
        [Display(Name = "Owner")]
        public int Driver_ID { get; set; }
    }

    public class VehiclesPageViewModel
    {
        public CreateVehicleViewModel NewVehicle { get; set; } = new();
        public List<Driver> Drivers { get; set; } = new();
        public List<VehicleListItem> Vehicles { get; set; } = new();
    }
}