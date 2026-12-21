using System.Security.Claims;

namespace ParkingSystem.AccessControl;

public static class ParkingPermissions
{
    private static bool HasRole(
        ClaimsPrincipal user,
        params string[] roles)
    {
        return user.Identity?.IsAuthenticated == true
            && roles.Any(role => user.IsInRole(role));
    }

    public static bool CanViewDevices(ClaimsPrincipal user)
    {
        return HasRole(
            user, "Admin", "Manager", "Security", "IT_Support");
    }

    public static bool CanAssignDevice(ClaimsPrincipal user)
    {
        return HasRole(user, "Admin", "Manager");
    }

    public static bool CanViewMaintenance(ClaimsPrincipal user)
    {
        return HasRole(
            user, "Admin", "Manager", "IT_Support");
    }

    public static bool CanAssignMaintenance(ClaimsPrincipal user)
    {
        return HasRole(user, "Admin", "Manager");
    }

    public static bool CanViewReports(ClaimsPrincipal user)
    {
        return HasRole(user, "Admin", "Manager");
    }
}