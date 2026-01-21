using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projo.Models
{
    public class Ward
    {
        [Key]
        public int WardId { get; set; }

        [Required, StringLength(100)]
        public string WardName { get; set; } = string.Empty;

        [Required]
        [ForeignKey("County")]
        public int CountyId { get; set; }
        public County? County { get; set; }

        [StringLength(10)]
        public string WardCode { get; set; } = string.Empty;

        public int Population { get; set; }

        [StringLength(100)]
        public string? WardRepresentative { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Project>? Projects { get; set; }
    }
}
