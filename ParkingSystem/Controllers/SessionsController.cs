using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using ParkingSystem.Data;
using ParkingSystem.Models;

namespace ParkingSystem.Controllers
{
    [Authorize(Roles = "Admin,Manager,Security")]
    public class SessionsController : Controller
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public SessionsController(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var vm = new SessionsViewModel();

            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            // 1. Unparked vehicles
            using (var cmd = new SqlCommand(@"
                SELECT v.NUM, v.[Char], d.Driver_Name
                FROM VEHICLE v
                INNER JOIN DRIVER d ON v.Driver_ID = d.Driver_ID
                WHERE v.Spot_Num IS NULL
                ORDER BY d.Driver_Name;", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    vm.UnparkedVehicles.Add(new UnparkedVehicleItem
                    {
                        NUM = reader.GetInt32(0),
                        Char = reader.GetString(1),
                        Driver_Name = reader.GetString(2)
                    });
                }
            }

            // 2. Available spots
            using (var cmd = new SqlCommand(@"
                SELECT Spot_Num, Spot_Location, Status
                FROM PARKING_SPOT
                WHERE Status = 'Available'
                ORDER BY Spot_Num;", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    vm.AvailableSpots.Add(new ParkingSpot
                    {
                        Spot_Num = reader.GetString(0),
                        Spot_Location = reader.GetString(1),
                        Status = reader.GetString(2)
                    });
                }
            }

            // 3. Active sessions
            using (var cmd = new SqlCommand(@"
                SELECT s.SessionID, s.NUM, s.[Char], d.Driver_Name,
                       v.Spot_Num, ps.Spot_Location, s.Check_in, s.rate
                FROM PARKING_SESSION s
                INNER JOIN VEHICLE v ON s.NUM = v.NUM AND s.[Char] = v.[Char]
                INNER JOIN DRIVER d ON v.Driver_ID = d.Driver_ID
                LEFT JOIN PARKING_SPOT ps ON v.Spot_Num = ps.Spot_Num
                WHERE s.Check_out IS NULL
                ORDER BY s.Check_in DESC;", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    vm.ActiveSessions.Add(new ParkingSession
                    {
                        SessionID = reader.GetInt32(0),
                        NUM = reader.GetInt32(1),
                        Char = reader.GetString(2),
                        Driver_Name = reader.GetString(3),
                        Spot_Num = reader.IsDBNull(4) ? null : reader.GetString(4),
                        Spot_Location = reader.IsDBNull(5) ? null : reader.GetString(5),
                        Check_in = reader.GetDateTime(6),
                        Rate = reader.GetDecimal(7)
                    });
                }
            }

            // 4. Completed sessions
            using (var cmd = new SqlCommand(@"
                SELECT s.SessionID, s.NUM, s.[Char], d.Driver_Name,
                       s.Check_in, s.Check_out, s.Duration, s.rate,
                       CAST(ISNULL(s.Duration, 0) * s.rate AS DECIMAL(10, 2)) AS TotalFee
                FROM PARKING_SESSION s
                INNER JOIN VEHICLE v ON s.NUM = v.NUM AND s.[Char] = v.[Char]
                INNER JOIN DRIVER d ON v.Driver_ID = d.Driver_ID
                WHERE s.Check_out IS NOT NULL
                ORDER BY s.Check_out DESC;", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    vm.CompletedSessions.Add(new ParkingSession
                    {
                        SessionID = reader.GetInt32(0),
                        NUM = reader.GetInt32(1),
                        Char = reader.GetString(2),
                        Driver_Name = reader.GetString(3),
                        Check_in = reader.GetDateTime(4),
                        Check_out = reader.GetDateTime(5),
                        Duration = reader.IsDBNull(6) ? null : reader.GetDecimal(6),
                        Rate = reader.GetDecimal(7),
                        TotalFee = reader.IsDBNull(8) ? 0 : reader.GetDecimal(8)
                    });
                }
            }

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CheckIn(string plate, string spotNum, decimal rate)
        {
            if (string.IsNullOrWhiteSpace(plate) || !plate.Contains('|') || string.IsNullOrWhiteSpace(spotNum))
            {
                TempData["Error"] = "Please select a valid vehicle and parking spot.";
                return RedirectToAction(nameof(Index));
            }

            if (rate <= 0 || rate > 10000)
            {
                TempData["Error"] = "Hourly rate must be greater than 0 and at most 10,000.";
                return RedirectToAction(nameof(Index));
            }

            var parts = plate.Split('|', 2);
            if (!int.TryParse(parts[0], out int num) || string.IsNullOrWhiteSpace(parts[1]))
            {
                TempData["Error"] = "Invalid vehicle plate format.";
                return RedirectToAction(nameof(Index));
            }
            string charPart = parts[1].Trim();

            using var conn = _connectionFactory.CreateConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            try
            {
                using (var checkVeh = new SqlCommand(
                    "SELECT COUNT(1) FROM VEHICLE WHERE NUM = @num AND [Char] = @char AND Spot_Num IS NULL;", conn, tx))
                {
                    checkVeh.Parameters.AddWithValue("@num", num);
                    checkVeh.Parameters.AddWithValue("@char", charPart);
                    if ((int)checkVeh.ExecuteScalar()! == 0)
                    {
                        tx.Rollback();
                        TempData["Error"] = "Selected vehicle is already parked or does not exist.";
                        return RedirectToAction(nameof(Index));
                    }
                }

                using (var checkSpot = new SqlCommand(
                    "SELECT COUNT(1) FROM PARKING_SPOT WHERE Spot_Num = @spot AND Status = 'Available';", conn, tx))
                {
                    checkSpot.Parameters.AddWithValue("@spot", spotNum.Trim());
                    if ((int)checkSpot.ExecuteScalar()! == 0)
                    {
                        tx.Rollback();
                        TempData["Error"] = "Selected parking spot is no longer available.";
                        return RedirectToAction(nameof(Index));
                    }
                }

                int newSessionId;
                using (var idCmd = new SqlCommand("SELECT ISNULL(MAX(SessionID), 1000) + 1 FROM PARKING_SESSION;", conn, tx))
                {
                    newSessionId = Convert.ToInt32(idCmd.ExecuteScalar());
                }

                using (var insertCmd = new SqlCommand(@"
                    INSERT INTO PARKING_SESSION (SessionID, Check_in, Check_out, Duration, rate, NUM, [Char])
                    VALUES (@id, GETDATE(), NULL, NULL, @rate, @num, @char);", conn, tx))
                {
                    insertCmd.Parameters.AddWithValue("@id", newSessionId);
                    insertCmd.Parameters.AddWithValue("@rate", rate);
                    insertCmd.Parameters.AddWithValue("@num", num);
                    insertCmd.Parameters.AddWithValue("@char", charPart);
                    insertCmd.ExecuteNonQuery();
                }

                using (var updVeh = new SqlCommand(
                    "UPDATE VEHICLE SET Spot_Num = @spot WHERE NUM = @num AND [Char] = @char;", conn, tx))
                {
                    updVeh.Parameters.AddWithValue("@spot", spotNum.Trim());
                    updVeh.Parameters.AddWithValue("@num", num);
                    updVeh.Parameters.AddWithValue("@char", charPart);
                    updVeh.ExecuteNonQuery();
                }

                using (var updSpot = new SqlCommand(
                    "UPDATE PARKING_SPOT SET Status = 'Occupied' WHERE Spot_Num = @spot;", conn, tx))
                {
                    updSpot.Parameters.AddWithValue("@spot", spotNum.Trim());
                    updSpot.ExecuteNonQuery();
                }

                tx.Commit();
                TempData["Success"] = $"Vehicle {num} {charPart} checked in to spot {spotNum.Trim()}.";
            }
            catch (SqlException ex)
            {
                tx.Rollback();
                TempData["Error"] = $"Check-in failed: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CheckOut(int id)
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            try
            {
                int num;
                string charPart;
                string? spotNum;

                using (var getCmd = new SqlCommand(@"
                    SELECT s.NUM, s.[Char], v.Spot_Num
                    FROM PARKING_SESSION s
                    INNER JOIN VEHICLE v ON s.NUM = v.NUM AND s.[Char] = v.[Char]
                    WHERE s.SessionID = @id AND s.Check_out IS NULL;", conn, tx))
                {
                    getCmd.Parameters.AddWithValue("@id", id);
                    using var reader = getCmd.ExecuteReader();
                    if (!reader.Read())
                    {
                        tx.Rollback();
                        TempData["Error"] = "Active session not found or already checked out.";
                        return RedirectToAction(nameof(Index));
                    }
                    num = reader.GetInt32(0);
                    charPart = reader.GetString(1);
                    spotNum = reader.IsDBNull(2) ? null : reader.GetString(2);
                }

                using (var updSession = new SqlCommand(@"
                    UPDATE PARKING_SESSION
                    SET Check_out = GETDATE(),
                        Duration = CAST(
                            CASE WHEN DATEDIFF(MINUTE, Check_in, GETDATE()) < 0 THEN 0
                                 ELSE DATEDIFF(MINUTE, Check_in, GETDATE())
                            END / 60.0 AS DECIMAL(10, 2))
                    WHERE SessionID = @id AND Check_out IS NULL;", conn, tx))
                {
                    updSession.Parameters.AddWithValue("@id", id);
                    updSession.ExecuteNonQuery();
                }

                if (!string.IsNullOrEmpty(spotNum))
                {
                    using var updSpot = new SqlCommand(
                        "UPDATE PARKING_SPOT SET Status = 'Available' WHERE Spot_Num = @spot;", conn, tx);
                    updSpot.Parameters.AddWithValue("@spot", spotNum);
                    updSpot.ExecuteNonQuery();
                }

                using (var updVeh = new SqlCommand(
                    "UPDATE VEHICLE SET Spot_Num = NULL WHERE NUM = @num AND [Char] = @char;", conn, tx))
                {
                    updVeh.Parameters.AddWithValue("@num", num);
                    updVeh.Parameters.AddWithValue("@char", charPart);
                    updVeh.ExecuteNonQuery();
                }

                tx.Commit();
                TempData["Success"] = $"Vehicle {num} {charPart} checked out successfully.";
            }
            catch (SqlException ex)
            {
                tx.Rollback();
                TempData["Error"] = $"Check-out failed: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}