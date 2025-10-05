using Microsoft.EntityFrameworkCore;
using WorkoutTracker.API.Models;

namespace WorkoutTracker.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<WorkoutProgram> WorkoutPrograms { get; set; } = null!;
        public DbSet<Exercise> Exercises { get; set; } = null!;
        public DbSet<Activity> Activities { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<WorkoutProgram>()
                .HasOne(wp => wp.User)
                .WithMany(u => u.WorkoutPrograms)
                .HasForeignKey(wp => wp.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            
            modelBuilder.Entity<Exercise>()
                .HasOne(e => e.WorkoutProgram)
                .WithMany(wp => wp.Exercises)
                .HasForeignKey(e => e.WorkoutProgramId)
                .OnDelete(DeleteBehavior.Restrict);

           
            modelBuilder.Entity<Exercise>()
                .HasOne(e => e.User)
                .WithMany(u => u.Exercises)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            
            modelBuilder.Entity<Activity>()
                .HasOne(a => a.Exercise)
                .WithMany(e => e.Activities)
                .HasForeignKey(a => a.ExerciseId)
                .OnDelete(DeleteBehavior.Restrict);

          
            modelBuilder.Entity<Activity>()
                .HasOne(a => a.User)
                .WithMany(u => u.Activities)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);

         
            modelBuilder.Entity<Activity>()
                .HasIndex(a => new { a.UserId, a.ActivityDate });

            modelBuilder.Entity<Exercise>()
                .HasIndex(e => new { e.UserId, e.IsActive });

            modelBuilder.Entity<WorkoutProgram>()
                .HasIndex(w => new { w.UserId, w.IsActive });

            base.OnModelCreating(modelBuilder);
        }
    }
}