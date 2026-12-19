using System.ComponentModel.DataAnnotations;

namespace ParkingSystem.Models
{
    public class ParkingSpot
    {
        [Required]
        [StringLength(15)]
        public string Spot_Num { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Available";

        [Required]
        [StringLength(50)]
        public string Spot_Location { get; set; } = string.Empty;
    }
}