using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace wards.Models;

[Table("Ward")]
public partial class Ward
{
    [Key]
    public int WardId { get; set; }

    [StringLength(100)]
    public string WardName { get; set; } = null!;

    [Range(1, int.MaxValue, ErrorMessage = "Please select a county")]
    public int? CountyId { get; set; }

    [StringLength(20)]
    public string? WardCode { get; set; }

    public int? Population { get; set; }

    [StringLength(100)]
    public string? WardRepresentative { get; set; }

    public bool IsActive { get; set; }

    [ForeignKey("CountyId")]
    [InverseProperty("Wards")]
    public virtual County County { get; set; } = null!;

    [InverseProperty("Ward")]
    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
}
