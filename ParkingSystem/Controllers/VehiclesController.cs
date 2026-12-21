using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using ParkingSystem.Models;

namespace ParkingSystem.Controllers
{
    [Authorize]
    public class VehiclesController : Controller
    {
        private readonly string _connectionString;

        public VehiclesController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var vm = new VehiclesPageViewModel
            {
                Drivers = await LoadDriversDropdownAsync(),
                Vehicles = await LoadVehiclesAsync()
            };

            return View(vm);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind(Prefix = "NewVehicle")] CreateVehicleViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var invalidVm = new VehiclesPageViewModel
                {
                    NewVehicle = model,
                    Drivers = await LoadDriversDropdownAsync(),
                    Vehicles = await LoadVehiclesAsync()
                };
                return View("Index", invalidVm);
            }

            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                const string sql = @"
                    INSERT INTO VEHICLE (NUM, Char, Type, color, modle, Driver_ID, Spot_Num)
                    VALUES (@NUM, @Char, @Type, @Color, @Modle, @DriverID, NULL)";

                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@NUM", model.NUM);
                cmd.Parameters.AddWithValue("@Char", model.Char.Trim().ToUpperInvariant());
                cmd.Parameters.AddWithValue("@Type", model.Type.Trim());
                cmd.Parameters.AddWithValue("@Color", model.Color.Trim());
                cmd.Parameters.AddWithValue("@Modle", model.Modle.Trim());
                cmd.Parameters.AddWithValue("@DriverID", model.Driver_ID);

                await cmd.ExecuteNonQueryAsync();
                TempData["Success"] = $"Vehicle '{model.NUM} {model.Char.Trim().ToUpperInvariant()}' added successfully!";
                return RedirectToAction("Index");
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ViewBag.Error = "A vehicle with that plate number already exists.";
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                ViewBag.Error = "Selected owner does not exist.";
            }

            var vm = new VehiclesPageViewModel
            {
                NewVehicle = model,
                Drivers = await LoadDriversDropdownAsync(),
                Vehicles = await LoadVehiclesAsync()
            };
            return View("Index", vm);
        }

        private async Task<List<Driver>> LoadDriversDropdownAsync()
        {
            var list = new List<Driver>();

            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            const string sql = "SELECT Driver_ID, Driver_Name FROM DRIVER ORDER BY Driver_Name";
            using var cmd = new SqlCommand(sql, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new Driver
                {
                    Driver_ID = reader.GetInt32(0),
                    Driver_Name = reader.GetString(1)
                });
            }

            return list;
        }

        private async Task<List<VehicleListItem>> LoadVehiclesAsync()
        {
            var list = new List<VehicleListItem>();

            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            const string sql = @"
                SELECT CONCAT(v.NUM, ' ', v.Char) AS PlateNumber,
                       v.Type, v.color, v.modle, d.Driver_Name, v.Spot_Num
                FROM VEHICLE v
                INNER JOIN DRIVER d ON v.Driver_ID = d.Driver_ID
                ORDER BY d.Driver_Name";

            using var cmd = new SqlCommand(sql, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new VehicleListItem
                {
                    PlateNumber = reader.GetString(0),
                    Type = reader.GetString(1),
                    Color = reader.GetString(2),
                    Modle = reader.GetString(3),
                    Driver_Name = reader.GetString(4),
                    Spot_Num = reader.IsDBNull(5) ? null : reader.GetValue(5).ToString()
                });
            }

            return list;
        }
    }
}