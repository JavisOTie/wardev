using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace wards.Models;

[Table("ProjectFeedback")]
public partial class ProjectFeedback
{
    [Key]
    public int FeedbackId { get; set; }

    public int ProjectId { get; set; }

    [StringLength(100)]
    public string UserName { get; set; } = null!;

    [StringLength(150)]
    public string? UserEmail { get; set; }

    [StringLength(20)]
    public string? UserPhone { get; set; }

    [StringLength(2000)]
    public string FeedbackText { get; set; } = null!;

    public int ObservedStatus { get; set; }

    public bool IsComplete { get; set; }

    public int? PercentageComplete { get; set; }

    public DateOnly? DateVisited { get; set; }

    [StringLength(500)]
    public string? LocationDetails { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime SubmissionDate { get; set; }

    public bool IsApproved { get; set; }

    [ForeignKey("ProjectId")]
    [InverseProperty("ProjectFeedbacks")]
    public virtual Project Project { get; set; } = null!;
}
