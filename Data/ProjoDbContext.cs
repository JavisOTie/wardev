using Microsoft.EntityFrameworkCore;

using Projo.Models;

namespace Projo.Data
{
    public class ProjoDbContext(DbContextOptions<ProjoDbContext> options) : DbContext(options)
    {
        public DbSet<County> Counties { get; set; }
        public DbSet<Ward> Wards { get; set; }
        public DbSet<Sector> Sectors { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectFeedback> ProjectFeedbacks { get; set; }
        public DbSet<ProjectDocument> ProjectDocuments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===========================
            // County → Wards
            // ===========================
            modelBuilder.Entity<County>()
                .HasMany(c => c.Wards)
                .WithOne(w => w.County)
                .HasForeignKey(w => w.CountyId)
                .OnDelete(DeleteBehavior.Restrict); // Avoid accidental cascade deletes

            // ===========================
            // County → Projects
            // ===========================
            modelBuilder.Entity<County>()
                .HasMany(c => c.Projects)
                .WithOne(p => p.County)
                .HasForeignKey(p => p.CountyId)
                .OnDelete(DeleteBehavior.Restrict);

            // ===========================
            // Ward → Projects
            // ===========================
            modelBuilder.Entity<Ward>()
                .HasMany(w => w.Projects)
                .WithOne(p => p.Ward)
                .HasForeignKey(p => p.WardId)
                .OnDelete(DeleteBehavior.Restrict);

            // ===========================
            // Sector → Projects
            // ===========================
            modelBuilder.Entity<Sector>()
                .HasMany(s => s.Projects)
                .WithOne(p => p.Sector)
                .HasForeignKey(p => p.SectorId)
                .OnDelete(DeleteBehavior.Restrict);

            // ===========================
            // Project → ProjectFeedback
            // ===========================
            modelBuilder.Entity<Project>()
                .HasMany(p => p.Feedbacks)
                .WithOne(f => f.Project)
                .HasForeignKey(f => f.ProjectId)
                .OnDelete(DeleteBehavior.Cascade); // Feedback deleted if project deleted

            // ===========================
            // Project → ProjectDocuments
            // ===========================
            modelBuilder.Entity<Project>()
                .HasMany(p => p.Documents)
                .WithOne(d => d.Project)
                .HasForeignKey(d => d.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            // ===========================
            // Table names (optional)
            // ===========================
            modelBuilder.Entity<County>().ToTable("Counties");
            modelBuilder.Entity<Ward>().ToTable("Wards");
            modelBuilder.Entity<Sector>().ToTable("Sectors");
            modelBuilder.Entity<Project>().ToTable("Projects");
            modelBuilder.Entity<ProjectFeedback>().ToTable("ProjectFeedbacks");
            modelBuilder.Entity<ProjectDocument>().ToTable("ProjectDocuments");
        }
    }
}
