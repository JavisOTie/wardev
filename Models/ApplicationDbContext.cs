//using Microsoft.EntityFrameworkCore;
//using System.Diagnostics.Metrics;

//namespace wards.Models
//{
//    public class ApplicationDbContext : DbContext
//    {
//        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
//            : base(options)
//        {
//        }

//        // Tables as DbSet
//        public DbSet<Sector> Sectors { get; set; }
//        public DbSet<County> Counties { get; set; }
//        public DbSet<Ward> Wards { get; set; }
//        public DbSet<Project> Projects { get; set; }
//        public DbSet<ProjectFeedback> ProjectFeedbacks { get; set; }
//        public DbSet<ProjectDocument> ProjectDocuments { get; set; }

//        protected override void OnModelCreating(ModelBuilder modelBuilder)
//        {
//            base.OnModelCreating(modelBuilder);

//            // Configure relationships if needed (optional, EF Core can infer)
//            modelBuilder.Entity<Ward>()
//                .HasOne(w => w.County)
//                .WithMany(c => c.Wards)
//                .HasForeignKey(w => w.CountyId)
//                .OnDelete(DeleteBehavior.Cascade);

//            modelBuilder.Entity<Project>()
//                .HasOne(p => p.Sector)
//                .WithMany(s => s.Projects)
//                .HasForeignKey(p => p.SectorId)
//                .OnDelete(DeleteBehavior.Restrict);

//            modelBuilder.Entity<Project>()
//                .HasOne(p => p.County)
//                .WithMany(c => c.Projects)
//                .HasForeignKey(p => p.CountyId)
//                .OnDelete(DeleteBehavior.Restrict);

//            modelBuilder.Entity<Project>()
//                .HasOne(p => p.Ward)
//                .WithMany(w => w.Projects)
//                .HasForeignKey(p => p.WardId)
//                .OnDelete(DeleteBehavior.Restrict);

//            modelBuilder.Entity<ProjectFeedback>()
//                .HasOne(f => f.Project)
//                .WithMany(p => p.Feedbacks)
//                .HasForeignKey(f => f.ProjectId)
//                .OnDelete(DeleteBehavior.Cascade);

//            modelBuilder.Entity<ProjectDocument>()
//                .HasOne(d => d.Project)
//                .WithMany(p => p.Documents)
//                .HasForeignKey(d => d.ProjectId)
//                .OnDelete(DeleteBehavior.Cascade);
//        }
//    }
//}
