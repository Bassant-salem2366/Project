using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using ParkingSystem.Models;

namespace ParkingSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly string _connectionString;

        public AccountController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        private static string HashPassword(string password)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Drivers");
            }

            return View(new AuthPageViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login([Bind(Prefix = "Login")] LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(new AuthPageViewModel { Login = model });
            }

            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            const string sql = @"
                SELECT UserID, Username, FullName, Role
                FROM Users
                WHERE Username = @Username AND PasswordHash = @PasswordHash";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Username", model.Username.Trim());
            cmd.Parameters.AddWithValue("@PasswordHash", HashPassword(model.Password));

            using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
            {
                ViewBag.Error = "Invalid username or password.";
                return View(new AuthPageViewModel { Login = model });
            }

            var userId = reader.GetInt32(0);
            var username = reader.GetString(1);
            var fullName = reader.GetString(2);
            var role = reader.GetString(3);

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, userId.ToString()),
                new(ClaimTypes.Name, username),
                new("FullName", fullName),
                new(ClaimTypes.Role, role)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));

            HttpContext.Session.SetInt32("UserID", userId);
            HttpContext.Session.SetString("Username", username);
            HttpContext.Session.SetString("FullName", fullName);
            HttpContext.Session.SetString("Role", role);

            return RedirectToAction("Index", "Drivers");
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Signup([Bind(Prefix = "Signup")] SignupViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Please fix the errors in the Sign Up form.";
                return View("Login", new AuthPageViewModel { Signup = model });
            }

            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                const string sql = @"
                    INSERT INTO Users (Username, PasswordHash, FullName, Role)
                    VALUES (@Username, @PasswordHash, @FullName, @Role)";

                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Username", model.Username.Trim());
                cmd.Parameters.AddWithValue("@PasswordHash", HashPassword(model.Password));
                cmd.Parameters.AddWithValue("@FullName", model.FullName.Trim());
                cmd.Parameters.AddWithValue("@Role", model.Role);

                await cmd.ExecuteNonQueryAsync();
                ViewBag.Success = "Account created! Please log in.";
                return View("Login", new AuthPageViewModel());
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ViewBag.Error = "Username already exists. Please choose another.";
                return View("Login", new AuthPageViewModel { Signup = model });
            }
        }

        [HttpGet]
        [Authorize]
        public IActionResult Index()
        {
            var vm = new AccountPageViewModel
            {
                FullName = User.FindFirst("FullName")?.Value ?? string.Empty,
                Username = User.Identity?.Name ?? string.Empty,
                Role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty
            };

            return View(vm);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword([Bind(Prefix = "ChangePassword")] ChangePasswordViewModel model)
        {
            var vm = BuildCurrentAccountViewModel();
            vm.ChangePassword = model;

            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Please enter valid current and new passwords (min 6 characters).";
                return View("Index", vm);
            }

            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out var userId))
            {
                return RedirectToAction("Login");
            }

            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            const string sql = @"
                UPDATE Users
                SET PasswordHash = @NewPasswordHash
                WHERE UserID = @UserID AND PasswordHash = @CurrentPasswordHash";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@NewPasswordHash", HashPassword(model.NewPassword));
            cmd.Parameters.AddWithValue("@UserID", userId);
            cmd.Parameters.AddWithValue("@CurrentPasswordHash", HashPassword(model.CurrentPassword));

            var rows = await cmd.ExecuteNonQueryAsync();
            if (rows > 0)
            {
                ViewBag.Success = "Password updated successfully!";
                vm.ChangePassword = new ChangePasswordViewModel();
            }
            else
            {
                ViewBag.Error = "Current password is incorrect.";
            }

            return View("Index", vm);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAdmin([Bind(Prefix = "CreateAdmin")] CreateAdminViewModel model)
        {
            var vm = BuildCurrentAccountViewModel();
            vm.CreateAdmin = model;

            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Please fill out all fields for the new Admin account.";
                return View("Index", vm);
            }

            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                const string sql = @"
                    INSERT INTO Users (Username, PasswordHash, FullName, Role)
                    VALUES (@Username, @PasswordHash, @FullName, 'Admin')";

                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Username", model.Username.Trim());
                cmd.Parameters.AddWithValue("@PasswordHash", HashPassword(model.Password));
                cmd.Parameters.AddWithValue("@FullName", model.FullName.Trim());

                await cmd.ExecuteNonQueryAsync();
                ViewBag.Success = "New Admin account created!";
                vm.CreateAdmin = new CreateAdminViewModel();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ViewBag.Error = "That username already exists. Please choose another.";
            }

            return View("Index", vm);
        }

        [HttpGet]
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        private AccountPageViewModel BuildCurrentAccountViewModel()
        {
            return new AccountPageViewModel
            {
                FullName = User.FindFirst("FullName")?.Value ?? string.Empty,
                Username = User.Identity?.Name ?? string.Empty,
                Role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty
            };
        }
    }
}
