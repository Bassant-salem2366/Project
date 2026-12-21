using System.ComponentModel.DataAnnotations;

namespace ParkingSystem.Models
{
    public class Security
    {
        public int Security_ID { get; set; }

        [Required]
        [StringLength(100)]
        public string Security_Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Security_sec { get; set; } = string.Empty;

        [Required]
        public TimeSpan Time { get; set; }

        [Required]
        [StringLength(20)]
        public string Day { get; set; } = string.Empty;
    }

    public class GuardAssignmentView
    {
        public string Security_Name { get; set; } = string.Empty;
        public int NUM { get; set; }
        public string Char { get; set; } = string.Empty;
        public string Device_Kind { get; set; } = string.Empty;
    }

    public class SecurityViewModel
    {
        public List<Security> Officers { get; set; } = new();
        public List<GuardAssignmentView> Assignments { get; set; } = new();
        public bool CanEdit { get; set; }
    }
}