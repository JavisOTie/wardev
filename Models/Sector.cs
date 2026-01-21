using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace wards.Models;

[Table("Sector")]
public partial class Sector
{
    [Key]
    public int SectorId { get; set; }

    [StringLength(100)]
    public string SectorName { get; set; } = null!;

    [StringLength(500)]
    public string? Description { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    public bool IsActive { get; set; }

    [InverseProperty("Sector")]
    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
}
