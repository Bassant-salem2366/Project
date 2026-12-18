using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ParkingSystem.Models;

public class Maintenance
{
    public int ITID { get; set; }

    public int DeviceID { get; set; }

    public string? ITName { get; set; }

    public string? Specialization { get; set; }

    public string? DeviceKind { get; set; }

    public string? DeviceSpot { get; set; }
}

public class ITSupportEmployee
{
    public int ITID { get; set; }

    public string? ITName { get; set; }

    public string? Specialization { get; set; }
}

public class MaintenanceAssignmentInput
{
    [Required(ErrorMessage = "Select an IT employee.")]
    public int? ITID { get; set; }

    [Required(ErrorMessage = "Select a device.")]
    public int? DeviceID { get; set; }
}

public class MaintenanceViewModel
{
    public List<ITSupportEmployee> Employees { get; set; } = new();

    public List<SelectListItem> EmployeeOptions { get; set; } = new();

    public List<SelectListItem> DeviceOptions { get; set; } = new();

    public List<Maintenance> Assignments { get; set; } = new();

    public MaintenanceAssignmentInput Assignment { get; set; } = new();
}