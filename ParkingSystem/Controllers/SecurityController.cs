using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using ParkingSystem.Data;
using ParkingSystem.Models;

namespace ParkingSystem.Controllers
{
    public class SecurityController : Controller
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public SecurityController(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        private IActionResult? CheckViewAccess()
        {
            if (HttpContext.Session.GetInt32("UserID") == null)
                return RedirectToAction("Login", "Account");

            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin" && role != "Manager" && role != "Security")
                return StatusCode(403, "Access denied.");

            return null;
        }

        private IActionResult? CheckEditAccess()
        {
            if (HttpContext.Session.GetInt32("UserID") == null)
                return RedirectToAction("Login", "Account");

            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin" && role != "Manager")
                return StatusCode(403, "Access denied. Only Admin or Manager can modify shifts.");

            return null;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var auth = CheckViewAccess();
            if (auth != null) return auth;

            var role = HttpContext.Session.GetString("Role");
            var vm = new SecurityViewModel
            {
                CanEdit = role == "Admin" || role == "Manager"
            };

            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            using (var cmd = new SqlCommand(
                "SELECT Security_ID, Security_Name, Security_sec, [Time], [Day] FROM SECURITY ORDER BY Security_ID;", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    vm.Officers.Add(new Security
                    {
                        Security_ID = reader.GetInt32(0),
                        Security_Name = reader.GetString(1),
                        Security_sec = reader.IsDBNull(2) ? "" : reader.GetString(2),
                        Time = reader.IsDBNull(3) ? TimeSpan.Zero : reader.GetTimeSpan(3),
                        Day = reader.IsDBNull(4) ? "" : reader.GetString(4)
                    });
                }
            }

            using (var cmd = new SqlCommand(@"
                SELECT s.Security_Name, g.NUM, g.[Char], d.Device_Kind
                FROM GUARD g
                INNER JOIN SECURITY s ON g.Security_ID = s.Security_ID
                INNER JOIN DEVICE d ON g.DeviceID = d.DeviceID
                ORDER BY s.Security_Name;", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    vm.Assignments.Add(new GuardAssignmentView
                    {
                        Security_Name = reader.GetString(0),
                        NUM = reader.GetInt32(1),
                        Char = reader.GetString(2),
                        Device_Kind = reader.GetString(3)
                    });
                }
            }

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateShift(int securityId, string section, string day, string time)
        {
            var auth = CheckEditAccess();
            if (auth != null) return auth;

            if (securityId <= 0 || string.IsNullOrWhiteSpace(section) || string.IsNullOrWhiteSpace(day) || !TimeSpan.TryParse(time, out var parsedTime))
            {
                TempData["Error"] = "Please enter valid officer, section, day, and shift time.";
                return RedirectToAction(nameof(Index));
            }

            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            using var cmd = new SqlCommand(@"
                UPDATE SECURITY
                SET Security_sec = @sec, [Day] = @day, [Time] = @time
                WHERE Security_ID = @id;", conn);
            cmd.Parameters.AddWithValue("@sec", section.Trim());
            cmd.Parameters.AddWithValue("@day", day.Trim());
            cmd.Parameters.AddWithValue("@time", parsedTime);
            cmd.Parameters.AddWithValue("@id", securityId);

            int rows = cmd.ExecuteNonQuery();
            TempData[rows > 0 ? "Success" : "Error"] = rows > 0
                ? "Security shift updated successfully."
                : "Security officer not found.";

            return RedirectToAction(nameof(Index));
        }
    }
}