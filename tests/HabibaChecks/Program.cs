using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using ParkingSystem.Models;
using ParkingSystem.AccessControl;

int passed = 0;

void Check(string name, bool result)
{
    if (!result)
    {
        throw new Exception($"FAIL: {name}");
    }

    passed++;

    Console.WriteLine($"PASS: {name}");
}

bool IsValid(object model)
{
    return Validator.TryValidateObject(
        model,
        new ValidationContext(model),
        new List<ValidationResult>(),
        true
    );
}

ClaimsPrincipal CreateUser(string role)
{
    var identity = new ClaimsIdentity(
        new[] { new Claim(ClaimTypes.Role, role) },
        "TestAuthentication"
    );

    return new ClaimsPrincipal(identity);
}

// 1. Authorization Tests

foreach (var role in new[]
{
    "Admin", "Manager", "Security", "IT_Support", "Driver"
})
{
    var user = CreateUser(role);

    bool manager = role == "Admin" || role == "Manager";

    Check($"{role} - View Devices",
        ParkingPermissions.CanViewDevices(user) ==
        (manager || role == "Security" || role == "IT_Support"));

    Check($"{role} - Assign Device",
        ParkingPermissions.CanAssignDevice(user) == manager);

    Check($"{role} - View Maintenance",
        ParkingPermissions.CanViewMaintenance(user) ==
        (manager || role == "IT_Support"));

    Check($"{role} - Assign Maintenance",
        ParkingPermissions.CanAssignMaintenance(user) == manager);

    Check($"{role} - View Reports",
        ParkingPermissions.CanViewReports(user) == manager);
}

var anonymous = new ClaimsPrincipal(new ClaimsIdentity());

Check("Anonymous user cannot assign devices",
    !ParkingPermissions.CanAssignDevice(anonymous));

Check("Anonymous user cannot view reports",
    !ParkingPermissions.CanViewReports(anonymous));

// 2. Validation Tests

Check("Empty device assignment rejected",
    !IsValid(new DeviceAssignmentInput()));

Check("Valid device assignment accepted",
    IsValid(new DeviceAssignmentInput
    {
        DeviceID = 1,
        VehicleKey = "1234|ABC",
        SpotNum = "A-01"
    }));

Check("Numeric parking spot accepted",
    IsValid(new DeviceAssignmentInput
    {
        DeviceID = 1,
        VehicleKey = "1234|ABC",
        SpotNum = "101"
    }));

Check("Long parking spot rejected",
    !IsValid(new DeviceAssignmentInput
    {
        DeviceID = 1,
        VehicleKey = "1234|ABC",
        SpotNum = new string('A', 16)
    }));

Check("Empty maintenance assignment rejected",
    !IsValid(new MaintenanceAssignmentInput()));

Check("Valid maintenance assignment accepted",
    IsValid(new MaintenanceAssignmentInput
    {
        ITID = 1,
        DeviceID = 2
    }));

Check("Long device kind rejected",
    !IsValid(new Device
    {
        DeviceKind = new string('A', 51)
    }));

// 3. Report Calculation Tests

var report = new ReportViewModel
{
    OccupancyByZone = new()
    {
        new ZoneOccupancyReport
        {
            Zone = "Zone A",
            TotalSpots = 20,
            OccupiedSpots = 8,
            AvailableSpots = 12
        }
    },

    Sessions = new()
    {
        new CompletedSessionReport
        {
            DurationHours = 3m,
            HourlyRate = 20m
        },

        new CompletedSessionReport
        {
            DurationHours = 2m,
            HourlyRate = 20m
        }
    }
};

Check("Occupancy rate calculation",
    report.OverallOccupancyRate == 40m);

Check("Completed sessions count",
    report.CompletedSessionCount == 2);

Check("Average session duration",
    report.AverageDuration == 2.5m);

Check("Total calculated revenue",
    report.TotalRevenue == 100m);

Console.WriteLine($"\n{passed} checks passed successfully.");