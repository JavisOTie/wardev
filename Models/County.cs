using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace wards.Models;

[Table("County")]
public partial class County
{
    [Key]
    public int CountyId { get; set; }

    [StringLength(100)]
    public string CountyName { get; set; } = null!;

    [StringLength(10)]
    public string CountyCode { get; set; } = null!;

    [StringLength(50)]
    public string? Region { get; set; }

    public int? Population { get; set; }

    public bool IsActive { get; set; }

    [InverseProperty("County")]
    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();

    [InverseProperty("County")]
    public virtual ICollection<Ward> Wards { get; set; } = new List<Ward>();
}
