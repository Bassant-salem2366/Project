using System.ComponentModel.DataAnnotations;

namespace ParkingSystem.Models
{
    public class Driver
    {
        public int Driver_ID { get; set; }
        public string Driver_Name { get; set; } = string.Empty;
    }

    public class DriverListItem
    {
        public int Driver_ID { get; set; }
        public string Driver_Name { get; set; } = string.Empty;
        public string PhoneNumbers { get; set; } = "No phone";
    }

    public class CreateDriverViewModel
    {
        [Required(ErrorMessage = "Driver name is required.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Driver name must be between 3 and 100 characters.")]
        [Display(Name = "Driver Name")]
        public string Driver_Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [RegularExpression("^[0-9]{11}$", ErrorMessage = "Phone number must be exactly 11 digits (e.g. 01012345678).")]
        [Display(Name = "Phone Number")]
        public string Phone_Num { get; set; } = string.Empty;
    }

    public class DriversPageViewModel
    {
        public CreateDriverViewModel NewDriver { get; set; } = new();
        public List<DriverListItem> Drivers { get; set; } = new();
    }
}
