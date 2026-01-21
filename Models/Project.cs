using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projo.Models
{
    public class Project
    {
        [Key]
        public int ProjectId { get; set; }

        [Required, StringLength(200)]
        public string ProjectName { get; set; } = string.Empty;

        [Required, ForeignKey("Sector")]
        public int SectorId { get; set; }
        public Sector? Sector { get; set; }

        [Required, ForeignKey("County")]
        public int CountyId { get; set; }
        public County? County { get; set; }

        [Required, ForeignKey("Ward")]
        public int WardId { get; set; }
        public Ward? Ward { get; set; }

        [Required]
        public string FinancialYear { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ProjectCost { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CostIncurred { get; set; }

        [DataType(DataType.Date)]
        public DateTime CommencementDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime ExpectedCompletionDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ActualCompletionDate { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = string.Empty;

        [StringLength(100)]
        public string FundingSource { get; set; } = string.Empty;

        public string? Remarks { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime UpdatedDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        // Navigation properties
        public ICollection<ProjectFeedback>? Feedbacks { get; set; }
        public ICollection<ProjectDocument>? Documents { get; set; }
    }
}
