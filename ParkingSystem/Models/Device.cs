using System.ComponentModel.DataAnnotations;

namespace ParkingSystem.Models;

public class Device
{
    [Display(Name = "Device ID")]
    public int DeviceID { get; set; }

    [Display(Name = "Device Kind")]
    [StringLength(50)]
    public string? DeviceKind { get; set; }

    [Display(Name = "Device Spot")]
    [StringLength(100)]
    public string? DeviceSpot { get; set; }
}