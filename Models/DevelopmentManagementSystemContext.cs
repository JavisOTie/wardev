using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace wards.Models;

public partial class DevelopmentManagementSystemContext : DbContext
{
    public DevelopmentManagementSystemContext()
    {
    }

    public DevelopmentManagementSystemContext(DbContextOptions<DevelopmentManagementSystemContext> options)
        : base(options)
    {
    }

    public virtual DbSet<County> Counties { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<ProjectDocument> ProjectDocuments { get; set; }

    public virtual DbSet<ProjectFeedback> ProjectFeedbacks { get; set; }

    public virtual DbSet<Sector> Sectors { get; set; }

    public virtual DbSet<Ward> Wards { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {

    }
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=DevelopmentManagementSystem;Trusted_Connection=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<County>(entity =>
        {
            entity.HasKey(e => e.CountyId).HasName("PK__County__B68F9D97E8AD04CE");

            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.ProjectId).HasName("PK__Project__761ABEF0D485D1BB");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.County).WithMany(p => p.Projects)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Project_County");

            entity.HasOne(d => d.Sector).WithMany(p => p.Projects)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Project_Sector");

            entity.HasOne(d => d.Ward).WithMany(p => p.Projects)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Project_Ward");
        });

        modelBuilder.Entity<ProjectDocument>(entity =>
        {
            entity.HasKey(e => e.DocumentId).HasName("PK__ProjectD__1ABEEF0FCCB22155");

            entity.Property(e => e.DocumentType).HasDefaultValue("Other");
            entity.Property(e => e.IsPublic).HasDefaultValue(true);
            entity.Property(e => e.UploadDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Project).WithMany(p => p.ProjectDocuments).HasConstraintName("FK_ProjectDocument_Project");
        });

        modelBuilder.Entity<ProjectFeedback>(entity =>
        {
            entity.HasKey(e => e.FeedbackId).HasName("PK__ProjectF__6A4BEDD668CA1283");

            entity.Property(e => e.SubmissionDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Project).WithMany(p => p.ProjectFeedbacks).HasConstraintName("FK_ProjectFeedback_Project");
        });

        modelBuilder.Entity<Sector>(entity =>
        {
            entity.HasKey(e => e.SectorId).HasName("PK__Sector__755E57E92E635873");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Ward>(entity =>
        {
            entity.HasKey(e => e.WardId).HasName("PK__Ward__C6BD9BCAE43BD09D");

            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.County).WithMany(p => p.Wards).HasConstraintName("FK_Ward_County");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
