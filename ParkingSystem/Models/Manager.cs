using System.ComponentModel.DataAnnotations;

namespace ParkingSystem.Models
{
    public class Manager
    {
        public int ManagerID { get; set; }

        [Required]
        [StringLength(100)]
        public string Manager_Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string MangZone { get; set; } = string.Empty;
    }

    public class ItSupportOption
    {
        public int IT_ID { get; set; }
        public string IT_Name { get; set; } = string.Empty;
    }

    public class SessionOption
    {
        public int SessionID { get; set; }
        public int NUM { get; set; }
        public string Char { get; set; } = string.Empty;
        public DateTime Check_in { get; set; }
        public string Display => $"{NUM} {Char} - {Check_in:yyyy-MM-dd HH:mm}";
    }

    public class ManageAssignmentView
    {
        public int ManagerID { get; set; }
        public int IT_ID { get; set; }
        public int SessionID { get; set; }
        public string Manager_Name { get; set; } = string.Empty;
        public string IT_Name { get; set; } = string.Empty;
        public int NUM { get; set; }
        public string Char { get; set; } = string.Empty;
        public DateTime Check_in { get; set; }
    }

    public class ManagerViewModel
    {
        public List<Manager> Managers { get; set; } = new();
        public List<ItSupportOption> Employees { get; set; } = new();
        public List<SessionOption> ParkingSessions { get; set; } = new();
        public List<ManageAssignmentView> Assignments { get; set; } = new();
    }
}