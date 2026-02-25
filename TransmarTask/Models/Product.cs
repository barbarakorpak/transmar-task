using System.ComponentModel.DataAnnotations;

namespace TransmarTask.Models
{
    public class Product
    {
        public int ProductID { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public bool Active { get; set; } = true;

        public ICollection<ALAssLine> AssemblyLines { get; set; } = new List<ALAssLine>();
    }
}
