using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using ParkingSystem.Models;
using ParkingSystem.AccessControl;

namespace ParkingSystem.Controllers;

public class DevicesController : Controller
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<DevicesController> _logger;
    private readonly IWebHostEnvironment _environment;

    public DevicesController(
        IConfiguration configuration,
        ILogger<DevicesController> logger,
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

            if (!ParkingPermissions.CanViewDevices(User))
            {
                return StatusCode(403);
            }
        }

        return View(await LoadPageAsync());
    }

    private async Task<DeviceMonitoringViewModel> LoadPageAsync(
        DeviceAssignmentInput? input = null)
    {
        var model = new DeviceMonitoringViewModel
        {
            Assignment = input ?? new DeviceAssignmentInput()
        };

        var connectionString =
            _configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            ViewBag.DatabaseError =
                "Database connection is not configured.";

            return model;
        }

        try
        {
            using var connection =
                new SqlConnection(connectionString);

            await connection.OpenAsync();

            const string query = @"
                SELECT DeviceID, Device_Kind, Device_Spot
                FROM DEVICE
                ORDER BY DeviceID;

                SELECT NUM, [Char]
                FROM VEHICLE
                ORDER BY NUM, [Char];

                SELECT CONVERT(VARCHAR(15), Spot_Num), Spot_Location
                FROM PARKING_SPOT
                ORDER BY Spot_Num;

                SELECT d.DeviceID, d.Device_Kind, d.Device_Spot,
                       mb.NUM, mb.[Char], CONVERT(VARCHAR(15), mb.Spot_Num),
                       ps.Spot_Location
                FROM MONITORED_BY mb
                JOIN DEVICE d
                    ON mb.DeviceID = d.DeviceID
                JOIN PARKING_SPOT ps
                    ON mb.Spot_Num = ps.Spot_Num
                ORDER BY mb.Spot_Num, d.DeviceID;";

            using var command =
                new SqlCommand(query, connection);

            using var reader =
                await command.ExecuteReaderAsync();

            // Registered devices
            while (await reader.ReadAsync())
            {
                var device = new Device
                {
                    DeviceID = reader.GetInt32(0),
                    DeviceKind = reader.IsDBNull(1)
                        ? null : reader.GetString(1),
                    DeviceSpot = reader.IsDBNull(2)
                        ? null : reader.GetString(2)
                };

                model.Devices.Add(device);

                model.DeviceOptions.Add(new SelectListItem
                {
                    Value = device.DeviceID.ToString(),
                    Text = $"{device.DeviceID} - {device.DeviceKind}"
                });
            }

            // Vehicle options
            await reader.NextResultAsync();

            while (await reader.ReadAsync())
            {
                int number = reader.GetInt32(0);
                string letters = reader.GetString(1);

                model.VehicleOptions.Add(new SelectListItem
                {
                    Value = $"{number}|{letters}",
                    Text = $"{number} {letters}"
                });
            }

            // Parking spot options
            await reader.NextResultAsync();

            while (await reader.ReadAsync())
            {
                string spot = reader.GetString(0);

                string location = reader.IsDBNull(1)
                    ? "" : reader.GetString(1);

                model.SpotOptions.Add(new SelectListItem
                {
                    Value = spot.ToString(),
                    Text = $"{spot} - {location}"
                });
            }

            // Existing monitoring assignments
            await reader.NextResultAsync();

            while (await reader.ReadAsync())
            {
                model.Assignments.Add(new MonitoredDeviceAssignment
                {
                    DeviceID = reader.GetInt32(0),

                    DeviceKind = reader.IsDBNull(1)
                        ? null : reader.GetString(1),

                    DeviceSpot = reader.IsDBNull(2)
                        ? null : reader.GetString(2),

                    PlateNum = reader.GetInt32(3),
                    PlateChar = reader.GetString(4),
                    SpotNum = reader.GetString(5),

                    SpotLocation = reader.IsDBNull(6)
                        ? null : reader.GetString(6)
                });
            }
        }
        catch (SqlException ex)
        {
            _logger.LogError(ex, "Failed to load monitoring data.");

            ViewBag.DatabaseError =
                "Unable to load monitoring data.";
        }

        return model;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Assign(
        [Bind(Prefix = "Assignment")] DeviceAssignmentInput input)
    {
        // Block unauthenticated database changes.
        if (User.Identity?.IsAuthenticated != true)
        {
            return Unauthorized();
        }

        if (!ParkingPermissions.CanAssignDevice(User))
        {
            return StatusCode(403);
        }

        int plateNum = 0;

        var vehicle = (input.VehicleKey ?? "").Split('|', 2);

        if (vehicle.Length != 2
            || !int.TryParse(vehicle[0], out plateNum)
            || string.IsNullOrWhiteSpace(vehicle[1])
            || vehicle[1].Length > 10)
        {
            ModelState.AddModelError(
                "Assignment.VehicleKey",
                "Invalid vehicle.");
        }

        if (!ModelState.IsValid)
        {
            return View("Index", await LoadPageAsync(input));
        }

        var connectionString =
            _configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return View("Index", await LoadPageAsync(input));
        }

        try
        {
            using var connection =
                new SqlConnection(connectionString);

            await connection.OpenAsync();

            const string query = @"
                INSERT INTO MONITORED_BY
                    (NUM, [Char], Spot_Num, DeviceID)
                SELECT @number, @letters, ps.Spot_Num, @device
                FROM PARKING_SPOT ps
                WHERE CONVERT(VARCHAR(15), ps.Spot_Num) = @spot;

                SELECT @@ROWCOUNT;";

            using var command =
                new SqlCommand(query, connection);

            command.Parameters.Add("@number", SqlDbType.Int)
                .Value = plateNum;

            command.Parameters.Add("@letters", SqlDbType.VarChar, 10)
                .Value = vehicle[1];

            command.Parameters.Add("@spot", SqlDbType.VarChar, 15)
                .Value = input.SpotNum!;

            command.Parameters.Add("@device", SqlDbType.Int)
                .Value = input.DeviceID!.Value;

            int inserted = Convert.ToInt32(
                await command.ExecuteScalarAsync());

            if (inserted != 1)
            {
                ModelState.AddModelError(
                    "Assignment.SpotNum", "Invalid parking spot.");

                return View("Index", await LoadPageAsync(input));
            }

            TempData["SuccessMessage"] =
                "Device assigned successfully.";

            return RedirectToAction(nameof(Index));
        }
        catch (SqlException ex) when (
            ex.Number == 2627 || ex.Number == 2601)
        {
            ModelState.AddModelError(
                "", "This assignment already exists.");
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            ModelState.AddModelError(
                "", "Invalid device, vehicle or parking spot.");
        }
        catch (SqlException ex)
        {
            _logger.LogError(ex, "Device assignment failed.");

            ModelState.AddModelError(
                "", "Unable to assign device.");
        }

        return View("Index", await LoadPageAsync(input));
    }
}