using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using ParkingSystem.Models;

namespace ParkingSystem.Controllers
{
    [Authorize]
    public class DriversController : Controller
    {
        private readonly string _connectionString;

        public DriversController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var vm = new DriversPageViewModel
            {
                Drivers = await LoadDriversAsync()
            };

            return View(vm);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind(Prefix = "NewDriver")] CreateDriverViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var invalidVm = new DriversPageViewModel
                {
                    NewDriver = model,
                    Drivers = await LoadDriversAsync()
                };
                return View("Index", invalidVm);
            }

            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            using var tx = conn.BeginTransaction();

            try
            {
                const string nextIdSql = "SELECT ISNULL(MAX(Driver_ID), 100) + 1 FROM DRIVER";
                using var nextIdCmd = new SqlCommand(nextIdSql, conn, tx);
                var newId = Convert.ToInt32(await nextIdCmd.ExecuteScalarAsync());

                const string insertDriverSql = "INSERT INTO DRIVER (Driver_ID, Driver_Name) VALUES (@DriverID, @DriverName)";
                using var driverCmd = new SqlCommand(insertDriverSql, conn, tx);
                driverCmd.Parameters.AddWithValue("@DriverID", newId);
                driverCmd.Parameters.AddWithValue("@DriverName", model.Driver_Name.Trim());
                await driverCmd.ExecuteNonQueryAsync();

                const string insertPhoneSql = "INSERT INTO DRIVER_PHONE (Driver_ID, Phone_Num) VALUES (@DriverID, @PhoneNum)";
                using var phoneCmd = new SqlCommand(insertPhoneSql, conn, tx);
                phoneCmd.Parameters.AddWithValue("@DriverID", newId);
                phoneCmd.Parameters.AddWithValue("@PhoneNum", model.Phone_Num.Trim());
                await phoneCmd.ExecuteNonQueryAsync();

                await tx.CommitAsync();
                TempData["Success"] = $"Driver '{model.Driver_Name.Trim()}' added successfully!";
                return RedirectToAction("Index");
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                await tx.RollbackAsync();
                ViewBag.Error = "A driver record with that key or phone number already exists.";
            }

            var vm = new DriversPageViewModel
            {
                NewDriver = model,
                Drivers = await LoadDriversAsync()
            };
            return View("Index", vm);
        }

        private async Task<List<DriverListItem>> LoadDriversAsync()
        {
            var list = new List<DriverListItem>();

            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            const string sql = @"
                SELECT d.Driver_ID,
                       d.Driver_Name,
                       STRING_AGG(dp.Phone_Num, ', ') AS PhoneNumbers
                FROM DRIVER d
                LEFT JOIN DRIVER_PHONE dp ON d.Driver_ID = dp.Driver_ID
                GROUP BY d.Driver_ID, d.Driver_Name
                ORDER BY d.Driver_Name";

            using var cmd = new SqlCommand(sql, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new DriverListItem
                {
                    Driver_ID = reader.GetInt32(0),
                    Driver_Name = reader.GetString(1),
                    PhoneNumbers = reader.IsDBNull(2) ? "No phone" : reader.GetString(2)
                });
            }

            return list;
        }
    }
}