using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projo.Models
{
    public class ProjectDocument
    {
        [Key]
        public int DocumentId { get; set; }

        [Required, ForeignKey("Project")]
        public int ProjectId { get; set; }
        public Project? Project { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [StringLength(50)]
        public string DocumentType { get; set; } = string.Empty;

        //[Required]
        public string FilePath { get; set; } = string.Empty;

        [Required]
        public string OriginalFileName { get; set; } = string.Empty;

        public long FileSize { get; set; }

        [StringLength(100)]
        public string? UploadedBy { get; set; }

        public DateTime UploadDate { get; set; } = DateTime.Now;

        public bool IsPublic { get; set; } = false;
    }
}
