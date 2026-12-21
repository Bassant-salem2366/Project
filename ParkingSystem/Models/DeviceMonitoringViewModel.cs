using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ParkingSystem.Models;

public class DeviceMonitoringViewModel
{
    public List<Device> Devices { get; set; } = new();

    public List<SelectListItem> DeviceOptions { get; set; } = new();

    public List<SelectListItem> VehicleOptions { get; set; } = new();

    public List<SelectListItem> SpotOptions { get; set; } = new();

    public List<MonitoredDeviceAssignment> Assignments { get; set; } = new();

    public DeviceAssignmentInput Assignment { get; set; } = new();
}

public class DeviceAssignmentInput
{
    [Required(ErrorMessage = "Select a device.")]
    public int? DeviceID { get; set; }

    [Required(ErrorMessage = "Select a vehicle.")]
    public string? VehicleKey { get; set; }

    [Required(ErrorMessage = "Select a parking spot.")]
    [StringLength(15)]
    public string? SpotNum { get; set; }
}

public class MonitoredDeviceAssignment
{
    public int DeviceID { get; set; }

    public string? DeviceKind { get; set; }

    public string? DeviceSpot { get; set; }

    public int PlateNum { get; set; }

    public string PlateChar { get; set; } = string.Empty;

    public string SpotNum { get; set; } = string.Empty;

    public string? SpotLocation { get; set; }
}