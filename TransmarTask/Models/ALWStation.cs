using System.ComponentModel.DataAnnotations;

namespace TransmarTask.Models
{
    public class ALWStation
    {
        public int ALWStationID { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string ShortName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? PCName { get; set; }

        public bool AutoStart { get; set; } = false;

        public ICollection<ALAssLineWStationAllocation> Allocations { get; set; } = new List<ALAssLineWStationAllocation>();
    }
}
