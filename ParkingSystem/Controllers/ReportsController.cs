using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using ParkingSystem.Models;
using ParkingSystem.AccessControl;

namespace ParkingSystem.Controllers;

public class ReportsController : Controller
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<ReportsController> _logger;
    private readonly IWebHostEnvironment _environment;

    public ReportsController(
        IConfiguration configuration,
        ILogger<ReportsController> logger,
        IWebHostEnvironment environment)
    {
        _configuration = configuration;
        _logger = logger;
        _environment = environment;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        bool standalonePreview =
            _environment.IsDevelopment() &&
            string.IsNullOrWhiteSpace(
                _configuration.GetConnectionString("DefaultConnection"));

        if (!standalonePreview)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return Unauthorized();
            }

            if (!ParkingPermissions.CanViewReports(User))
            {
                return StatusCode(403);
            }
        }

        var model = new ReportViewModel();

        var connectionString =
            _configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            ViewBag.DatabaseError =
                "Database connection is not configured.";

            return View(model);
        }



        try
        {
            using var connection =
                new SqlConnection(connectionString);

            await connection.OpenAsync();

            const string query = @"

                -- Parking Occupancy Report

                WITH SpotData AS
                (
                    SELECT
                        COALESCE(
                            NULLIF(LTRIM(RTRIM(Spot_Location)), ''),
                            'Unspecified'
                        ) AS Location,

                        Status

                    FROM PARKING_SPOT
                )

                SELECT
                    Location,
                    COUNT(*) AS TotalSpots,

                    SUM(CASE WHEN Status = 'Available'
                        THEN 1 ELSE 0 END) AS AvailableSpots,

                    SUM(CASE WHEN Status = 'Occupied'
                        THEN 1 ELSE 0 END) AS OccupiedSpots

                FROM SpotData
                GROUP BY Location
                ORDER BY Location;

                -- Completed Parking Sessions

                SELECT
                    s.SessionID,
                    CONCAT(s.NUM, ' ', s.[Char]) AS PlateNumber,
                    d.Driver_Name,
                    s.Duration,
                    s.rate

                FROM PARKING_SESSION s

                JOIN VEHICLE v
                    ON s.NUM = v.NUM
                    AND s.[Char] = v.[Char]

                JOIN DRIVER d
                    ON v.Driver_ID = d.Driver_ID

                WHERE s.Check_out IS NOT NULL

                ORDER BY s.Check_out DESC, s.SessionID DESC;

                -- Managerial Report

                SELECT
                    (SELECT COUNT(*) FROM DRIVER),
                    (SELECT COUNT(*) FROM VEHICLE),
                    (SELECT COUNT(*) FROM SECURITY),
                    (SELECT COUNT(*) FROM IT_SUPPORT),
                    (SELECT COUNT(*) FROM DEVICE),
                    (SELECT COUNT(*) FROM MANAGER);";

            using var command =
                new SqlCommand(query, connection);

            using var reader =
                await command.ExecuteReaderAsync();

            // Statistical Reports

            while (await reader.ReadAsync())
            {
                model.OccupancyByZone.Add(new ZoneOccupancyReport
                {
                    Zone = reader.GetString(0),

                    TotalSpots = reader.GetInt32(1),

                    AvailableSpots = reader.GetInt32(2),

                    OccupiedSpots = reader.GetInt32(3)
                });
            }

            // Completed Sessions

            await reader.NextResultAsync();

            while (await reader.ReadAsync())
            {
                model.Sessions.Add(new CompletedSessionReport
                {
                    SessionID = reader.GetInt32(0),

                    PlateNumber = reader.GetString(1),

                    DriverName = reader.IsDBNull(2)
                        ? null : reader.GetString(2),

                    DurationHours = reader.IsDBNull(3)
                        ? null : reader.GetDecimal(3),

                    HourlyRate = reader.IsDBNull(4)
                        ? null : reader.GetDecimal(4)
                });
            }

            // Managerial Reports

            await reader.NextResultAsync();

            if (await reader.ReadAsync())
            {
                model.RegisteredDrivers = reader.GetInt32(0);

                model.RegisteredVehicles = reader.GetInt32(1);

                model.SecurityOfficers = reader.GetInt32(2);

                model.ITSupportEmployees = reader.GetInt32(3);

                model.RegisteredDevices = reader.GetInt32(4);

                model.ParkingManagers = reader.GetInt32(5);
            }

            return View(model);
        }
        catch (SqlException ex)
        {
            _logger.LogError(ex, "Failed to generate reports.");

            ViewBag.DatabaseError =
                "Unable to generate reports.";

            return View(new ReportViewModel());
        }
    }
}
