using System.ComponentModel.DataAnnotations;

namespace ParkingSystem.Models
{
    public class ParkingSession
    {
        public int SessionID { get; set; }
        public DateTime Check_in { get; set; }
        public DateTime? Check_out { get; set; }
        public decimal? Duration { get; set; }

        [Range(1, 10000, ErrorMessage = "Rate must be between 1 and 10,000.")]
        public decimal Rate { get; set; }

        [Required]
        public int NUM { get; set; }

        [Required]
        [StringLength(10)]
        public string Char { get; set; } = string.Empty;

        public string PlateNumber => $"{NUM} {Char}";
        public string? Driver_Name { get; set; }
        public string? Spot_Num { get; set; }
        public string? Spot_Location { get; set; }
        public decimal? TotalFee { get; set; }
    }

    public class UnparkedVehicleItem
    {
        public int NUM { get; set; }
        public string Char { get; set; } = string.Empty;
        public string Driver_Name { get; set; } = string.Empty;
        public string Value => $"{NUM}|{Char}";
        public string Display => $"{NUM} {Char} - {Driver_Name}";
    }

    public class SessionsViewModel
    {
        public List<UnparkedVehicleItem> UnparkedVehicles { get; set; } = new();
        public List<ParkingSpot> AvailableSpots { get; set; } = new();
        public List<ParkingSession> ActiveSessions { get; set; } = new();
        public List<ParkingSession> CompletedSessions { get; set; } = new();
    }
}