using System.ComponentModel.DataAnnotations;

namespace TransmarTask.Models
{
    public class ALAssLine
    {
        public int ALAssLineID { get; set; }

        public int ProductID { get; set; }
        public Product? Product { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Status { get; set; }

        public ICollection<ALAssLineWStationAllocation> Allocations { get; set; } = new List<ALAssLineWStationAllocation>();
    }
}
