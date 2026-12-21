using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using ParkingSystem.Models;
using ParkingSystem.AccessControl;

namespace ParkingSystem.Controllers;

public class MaintenanceController : Controller
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<MaintenanceController> _logger;
    private readonly IWebHostEnvironment _environment;

    public MaintenanceController(
        IConfiguration configuration,
        ILogger<MaintenanceController> logger,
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

            if (!ParkingPermissions.CanViewMaintenance(User))
            {
                return StatusCode(403);
            }
        }

        return View(await LoadPageAsync());
    }

    private async Task<MaintenanceViewModel> LoadPageAsync(
        MaintenanceAssignmentInput? input = null)
    {
        var model = new MaintenanceViewModel
        {
            Assignment = input ?? new MaintenanceAssignmentInput()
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
                SELECT IT_ID, IT_Name, IT_special
                FROM IT_SUPPORT
                ORDER BY IT_Name;

                SELECT DeviceID, Device_Kind, Device_Spot
                FROM DEVICE
                ORDER BY DeviceID;

                SELECT it.IT_ID, d.DeviceID,
                       it.IT_Name, it.IT_special,
                       d.Device_Kind, d.Device_Spot
                FROM MAINTENANCE mt
                JOIN IT_SUPPORT it
                    ON mt.IT_ID = it.IT_ID
                JOIN DEVICE d
                    ON mt.DeviceID = d.DeviceID
                ORDER BY it.IT_Name, d.DeviceID;";

            using var command =
                new SqlCommand(query, connection);

            using var reader =
                await command.ExecuteReaderAsync();

            // IT Support Team
            while (await reader.ReadAsync())
            {
                var employee = new ITSupportEmployee
                {
                    ITID = reader.GetInt32(0),

                    ITName = reader.IsDBNull(1)
                        ? null : reader.GetString(1),

                    Specialization = reader.IsDBNull(2)
                        ? null : reader.GetString(2)
                };

                model.Employees.Add(employee);

                model.EmployeeOptions.Add(new SelectListItem
                {
                    Value = employee.ITID.ToString(),

                    Text = $"{employee.ITID} - {employee.ITName}"
                });
            }

            // Devices
            await reader.NextResultAsync();

            while (await reader.ReadAsync())
            {
                int deviceID = reader.GetInt32(0);

                string kind = reader.IsDBNull(1)
                    ? "" : reader.GetString(1);

                string spot = reader.IsDBNull(2)
                    ? "" : reader.GetString(2);

                model.DeviceOptions.Add(new SelectListItem
                {
                    Value = deviceID.ToString(),

                    Text = $"{deviceID} - {kind} - {spot}"
                });
            }

            // Maintenance Assignments
            await reader.NextResultAsync();

            while (await reader.ReadAsync())
            {
                model.Assignments.Add(new Maintenance
                {
                    ITID = reader.GetInt32(0),
                    DeviceID = reader.GetInt32(1),

                    ITName = reader.IsDBNull(2)
                        ? null : reader.GetString(2),

                    Specialization = reader.IsDBNull(3)
                        ? null : reader.GetString(3),

                    DeviceKind = reader.IsDBNull(4)
                        ? null : reader.GetString(4),

                    DeviceSpot = reader.IsDBNull(5)
                        ? null : reader.GetString(5)
                });
            }
        }
        catch (SqlException ex)
        {
            _logger.LogError(ex, "Failed to load maintenance data.");

            ViewBag.DatabaseError =
                "Unable to load maintenance data.";
        }

        return model;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Assign(
        [Bind(Prefix = "Assignment")] MaintenanceAssignmentInput input)
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return Unauthorized();
        }

        if (!ParkingPermissions.CanAssignMaintenance(User))
        {
            return StatusCode(403);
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
                INSERT INTO MAINTENANCE (IT_ID, DeviceID)
                VALUES (@employee, @device)";

            using var command =
                new SqlCommand(query, connection);

            command.Parameters.Add("@employee", SqlDbType.Int)
                .Value = input.ITID!.Value;

            command.Parameters.Add("@device", SqlDbType.Int)
                .Value = input.DeviceID!.Value;

            await command.ExecuteNonQueryAsync();

            TempData["SuccessMessage"] =
                "Maintenance assigned successfully.";

            return RedirectToAction(nameof(Index));
        }
        catch (SqlException ex) when (
            ex.Number == 2627 || ex.Number == 2601)
        {
            ModelState.AddModelError(
                "", "This maintenance assignment already exists.");
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            ModelState.AddModelError(
                "", "Invalid employee or device.");
        }
        catch (SqlException ex)
        {
            _logger.LogError(ex, "Maintenance assignment failed.");

            ModelState.AddModelError(
                "", "Unable to assign maintenance.");
        }

        return View("Index", await LoadPageAsync(input));
    }
}