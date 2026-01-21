using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projo.Models
{
    public class County
    {
        [Key]
        public int CountyId { get; set; }

        [Required, StringLength(100)]
        public string CountyName { get; set; } = string.Empty;

        [Required, StringLength(10)]
        public string CountyCode { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string Region { get; set; } = string.Empty;

        public int Population { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation property
        public ICollection<Ward>? Wards { get; set; }
        public ICollection<Project>? Projects { get; set; }
    }
}
