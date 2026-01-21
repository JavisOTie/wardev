using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projo.Models
{
    public class ProjectFeedback
    {
        [Key]
        public int FeedbackId { get; set; }

        [Required, ForeignKey("Project")]
        public int ProjectId { get; set; }
        public Project? Project { get; set; }

        [Required, StringLength(100)]
        public string UserName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string UserEmail { get; set; } = string.Empty;

        [Phone]
        public string? UserPhone { get; set; }

        [Required]
        public string FeedbackText { get; set; } = string.Empty;

        [StringLength(50)]
        public string? ObservedStatus { get; set; }

        public bool IsComplete { get; set; } = false;

        public int PercentageComplete { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateVisited { get; set; }

        public string? LocationDetails { get; set; }

        [DataType(DataType.Date)]
        public DateTime SubmissionDate { get; set; } = DateTime.Now;

        public bool IsApproved { get; set; } = false;
    }
}
