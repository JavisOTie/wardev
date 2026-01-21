using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace wards.Models;

[Table("ProjectDocument")]
public partial class ProjectDocument
{
    [Key]
    public int DocumentId { get; set; }

    public int ProjectId { get; set; }

    [StringLength(200)]
    public string Title { get; set; } = null!;

    [StringLength(500)]
    public string? Description { get; set; }

    [StringLength(50)]
    public string DocumentType { get; set; } = null!;

    [StringLength(500)]
    public string FilePath { get; set; } = null!;

    [StringLength(100)]
    public string? OriginalFileName { get; set; }

    public long FileSize { get; set; }

    [StringLength(50)]
    public string UploadedBy { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime UploadDate { get; set; }

    public bool IsPublic { get; set; }

    [ForeignKey("ProjectId")]
    [InverseProperty("ProjectDocuments")]
    public virtual Project Project { get; set; } = null!;
}
