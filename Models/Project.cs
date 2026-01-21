using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace wards.Models;

[Table("Project")]
public partial class Project
{
    [Key]
    public int ProjectId { get; set; }

    [StringLength(200)]
    public string ProjectName { get; set; } = null!;

    public int SectorId { get; set; }

    public int CountyId { get; set; }

    public int WardId { get; set; }

    public int FinancialYear { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal ProjectCost { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? CostIncurred { get; set; }

    public DateOnly CommencementDate { get; set; }

    public DateOnly? ExpectedCompletionDate { get; set; }

    public DateOnly? ActualCompletionDate { get; set; }

    public int Status { get; set; }

    public int FundingSource { get; set; }

    [StringLength(1000)]
    public string? Remarks { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedDate { get; set; }

    public bool IsActive { get; set; }

    [ForeignKey("CountyId")]
    [InverseProperty("Projects")]
    public virtual County County { get; set; } = null!;

    [InverseProperty("Project")]
    public virtual ICollection<ProjectDocument> ProjectDocuments { get; set; } = new List<ProjectDocument>();

    [InverseProperty("Project")]
    public virtual ICollection<ProjectFeedback> ProjectFeedbacks { get; set; } = new List<ProjectFeedback>();

    [ForeignKey("SectorId")]
    [InverseProperty("Projects")]
    public virtual Sector Sector { get; set; } = null!;

    [ForeignKey("WardId")]
    [InverseProperty("Projects")]
    public virtual Ward Ward { get; set; } = null!;
}
