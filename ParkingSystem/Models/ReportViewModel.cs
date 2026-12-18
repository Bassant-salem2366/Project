namespace ParkingSystem.Models;

public class ReportViewModel
{
    public List<ZoneOccupancyReport> OccupancyByZone { get; set; }
        = new();

    public List<CompletedSessionReport> Sessions { get; set; }
        = new();

    // Managerial Reports

    public int RegisteredDrivers { get; set; }

    public int RegisteredVehicles { get; set; }

    public int SecurityOfficers { get; set; }

    public int ITSupportEmployees { get; set; }

    public int RegisteredDevices { get; set; }

    public int ParkingManagers { get; set; }

    public int TotalSpots =>
        OccupancyByZone.Sum(z => z.TotalSpots);

    public int AvailableSpots =>
        OccupancyByZone.Sum(z => z.AvailableSpots);

    public int OccupiedSpots =>
        OccupancyByZone.Sum(z => z.OccupiedSpots);

    public int OtherSpots =>
        TotalSpots - AvailableSpots - OccupiedSpots;

    public decimal OverallOccupancyRate =>
        TotalSpots == 0
            ? 0
            : 100m * OccupiedSpots / TotalSpots;

    // Financial Reports

    public int CompletedSessionCount =>
        Sessions.Count;

    public decimal? AverageDuration =>
        Sessions.Average(s => s.DurationHours);

    public decimal TotalRevenue =>
        Sessions.Sum(s => s.TotalFee ?? 0m);

    public int UnpricedSessions =>
        Sessions.Count(s => s.TotalFee == null);
}

public class ZoneOccupancyReport
{
    public string Zone { get; set; } = string.Empty;

    public int TotalSpots { get; set; }

    public int AvailableSpots { get; set; }

    public int OccupiedSpots { get; set; }

    public int OtherSpots =>
        TotalSpots - AvailableSpots - OccupiedSpots;

    public decimal OccupancyRate =>
        TotalSpots == 0
            ? 0
            : 100m * OccupiedSpots / TotalSpots;
}

public class CompletedSessionReport
{
    public int SessionID { get; set; }

    public string PlateNumber { get; set; } = string.Empty;

    public string? DriverName { get; set; }

    public decimal? DurationHours { get; set; }

    public decimal? HourlyRate { get; set; }

    public decimal? TotalFee =>
        DurationHours.HasValue && HourlyRate.HasValue
            ? Math.Round(
                DurationHours.Value * HourlyRate.Value,
                2,
                MidpointRounding.AwayFromZero)
            : null;
}