using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using ParkingSystem.Data;
using ParkingSystem.Models;

namespace ParkingSystem.Controllers
{
    public class ManagerController : Controller
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public ManagerController(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        private IActionResult? CheckManagerAccess()
        {
            if (HttpContext.Session.GetInt32("UserID") == null)
                return RedirectToAction("Login", "Account");

            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin" && role != "Manager")
                return StatusCode(403, "Access denied. Manager or Admin role required.");

            return null;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var auth = CheckManagerAccess();
            if (auth != null) return auth;

            var vm = new ManagerViewModel();
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            using (var cmd = new SqlCommand("SELECT ManagerID, Manager_Name, MangZone FROM MANAGER ORDER BY ManagerID;", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    vm.Managers.Add(new Manager
                    {
                        ManagerID = reader.GetInt32(0),
                        Manager_Name = reader.GetString(1),
                        MangZone = reader.GetString(2)
                    });
                }
            }

            using (var cmd = new SqlCommand("SELECT IT_ID, IT_Name FROM IT_SUPPORT ORDER BY IT_Name;", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    vm.Employees.Add(new ItSupportOption
                    {
                        IT_ID = reader.GetInt32(0),
                        IT_Name = reader.GetString(1)
                    });
                }
            }

            using (var cmd = new SqlCommand("SELECT SessionID, NUM, [Char], Check_in FROM PARKING_SESSION ORDER BY Check_in DESC;", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    vm.ParkingSessions.Add(new SessionOption
                    {
                        SessionID = reader.GetInt32(0),
                        NUM = reader.GetInt32(1),
                        Char = reader.GetString(2),
                        Check_in = reader.GetDateTime(3)
                    });
                }
            }

            using (var cmd = new SqlCommand(@"
                SELECT mg.ManagerID, mg.IT_ID, mg.SessionID,
                       m.Manager_Name, it.IT_Name, ps.NUM, ps.[Char], ps.Check_in
                FROM MANAGE mg
                INNER JOIN MANAGER m ON mg.ManagerID = m.ManagerID
                INNER JOIN IT_SUPPORT it ON mg.IT_ID = it.IT_ID
                INNER JOIN PARKING_SESSION ps ON mg.SessionID = ps.SessionID
                ORDER BY ps.Check_in DESC;", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    vm.Assignments.Add(new ManageAssignmentView
                    {
                        ManagerID = reader.GetInt32(0),
                        IT_ID = reader.GetInt32(1),
                        SessionID = reader.GetInt32(2),
                        Manager_Name = reader.GetString(3),
                        IT_Name = reader.GetString(4),
                        NUM = reader.GetInt32(5),
                        Char = reader.GetString(6),
                        Check_in = reader.GetDateTime(7)
                    });
                }
            }

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Assign(int managerId, int itId, int sessionId)
        {
            var auth = CheckManagerAccess();
            if (auth != null) return auth;

            if (managerId <= 0 || itId <= 0 || sessionId <= 0)
            {
                TempData["Error"] = "Please select a valid manager, IT support employee, and session.";
                return RedirectToAction(nameof(Index));
            }

            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            try
            {
                using var cmd = new SqlCommand(
                    "INSERT INTO MANAGE (ManagerID, IT_ID, SessionID) VALUES (@mId, @itId, @sId);", conn);
                cmd.Parameters.AddWithValue("@mId", managerId);
                cmd.Parameters.AddWithValue("@itId", itId);
                cmd.Parameters.AddWithValue("@sId", sessionId);
                cmd.ExecuteNonQuery();
                TempData["Success"] = "Assignment added successfully.";
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                TempData["Error"] = "This assignment already exists.";
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                TempData["Error"] = "Invalid manager, IT support employee, or parking session selected.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteAssignment(int managerId, int itId, int sessionId)
        {
            var auth = CheckManagerAccess();
            if (auth != null) return auth;

            using var conn = _connectionFactory.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "DELETE FROM MANAGE WHERE ManagerID = @mId AND IT_ID = @itId AND SessionID = @sId;", conn);
            cmd.Parameters.AddWithValue("@mId", managerId);
            cmd.Parameters.AddWithValue("@itId", itId);
            cmd.Parameters.AddWithValue("@sId", sessionId);
            cmd.ExecuteNonQuery();

            TempData["Success"] = "Assignment removed.";
            return RedirectToAction(nameof(Index));
        }
    }
}