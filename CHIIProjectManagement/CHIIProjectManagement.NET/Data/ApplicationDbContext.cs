using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CHIIProjectManagement.NET.Models
{
    /// <summary>
    /// Database context for the application
/// Inherits from IdentityDbContext to include ASP.NET Core Identity tables
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
         : base(options)
      {
        }

        // DbSets for all entities
        public DbSet<Project> Projects { get; set; }
   public DbSet<UserStory> UserStories { get; set; }
        public DbSet<Sprint> Sprints { get; set; }
  public DbSet<Comment> Comments { get; set; }
        public DbSet<Holiday> Holidays { get; set; }
        public DbSet<WorkingDayConfiguration> WorkingDayConfigurations { get; set; }
        public DbSet<CustomColumn> CustomColumns { get; set; }
  public DbSet<UserRoleAudit> UserRoleAudits { get; set; }

   protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
         base.OnModelCreating(modelBuilder);

     // Configure Project relationships
          modelBuilder.Entity<Project>()
      .HasMany(p => p.UserStories)
              .WithOne(us => us.Project)
       .HasForeignKey(us => us.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

     modelBuilder.Entity<Project>()
              .HasMany(p => p.Sprints)
 .WithOne(s => s.Project)
         .HasForeignKey(s => s.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

          modelBuilder.Entity<Project>()
    .HasMany(p => p.Comments)
       .WithOne(c => c.Project)
   .HasForeignKey(c => c.ProjectId)
     .OnDelete(DeleteBehavior.Cascade);

     // Configure UserStory relationships
       modelBuilder.Entity<UserStory>()
.HasOne(us => us.AssignedToUser)
     .WithMany(u => u.AssignedUserStories)
          .HasForeignKey(us => us.AssignedToUserId)
      .OnDelete(DeleteBehavior.SetNull);

       modelBuilder.Entity<UserStory>()
 .HasOne(us => us.Sprint)
     .WithMany(s => s.UserStories)
    .HasForeignKey(us => us.SprintId)
       .OnDelete(DeleteBehavior.NoAction);

         modelBuilder.Entity<UserStory>()
        .HasMany(us => us.Comments)
     .WithOne(c => c.UserStory)
  .HasForeignKey(c => c.UserStoryId)
      .OnDelete(DeleteBehavior.NoAction);

   // Configure Comment relationships
    modelBuilder.Entity<Comment>()
    .HasOne(c => c.User)
       .WithMany(u => u.Comments)
     .HasForeignKey(c => c.UserId)
     .OnDelete(DeleteBehavior.Restrict);

            // Configure UserRoleAudit relationships
    modelBuilder.Entity<UserRoleAudit>()
              .HasOne(ura => ura.User)
              .WithMany(u => u.RoleAudits)
     .HasForeignKey(ura => ura.UserId)
     .OnDelete(DeleteBehavior.Cascade);

            // Configure decimal precision for WorkingDayConfiguration
        modelBuilder.Entity<WorkingDayConfiguration>()
        .Property(w => w.DefaultWorkHoursPerDay)
    .HasColumnType("decimal(4,2)");

        // Configure indexes for better query performance
  modelBuilder.Entity<Project>()
                .HasIndex(p => p.Status);

   modelBuilder.Entity<UserStory>()
          .HasIndex(us => us.Status);

       modelBuilder.Entity<UserStory>()
         .HasIndex(us => us.MoscowPriority);

          modelBuilder.Entity<Holiday>()
     .HasIndex(h => h.Date);

       modelBuilder.Entity<Holiday>()
        .HasIndex(h => new { h.Country, h.Year });

 modelBuilder.Entity<CustomColumn>()
    .HasIndex(cc => new { cc.EntityType, cc.IsActive });

 // Seed default working day configuration
 modelBuilder.Entity<WorkingDayConfiguration>().HasData(
      new WorkingDayConfiguration
          {
   Id = 1,
    IsSaturdayWorkingDay = false,
   IsSundayWorkingDay = false,
    DefaultWorkHoursPerDay = 8.0m,
      ObservePhilippineHolidays = true,
 ObserveUSHolidays = false
        }
         );
        }
    }
}
