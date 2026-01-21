using System.ComponentModel.DataAnnotations;

namespace Projo.Models
{
    public class Sector
    {
        [Key]
        public int SectorId { get; set; }

        [Required, StringLength(100)]
        public string SectorName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public ICollection<Project>? Projects { get; set; }
    }
}
