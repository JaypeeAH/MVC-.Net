using Microsoft.EntityFrameworkCore;
using CompassWpf.Models;
using System;
using System.Diagnostics;

namespace CompassWpf.Data
{
    public class CompassDbContext : DbContext
    {
        public CompassDbContext(DbContextOptions<CompassDbContext> options) : base(options)
        {
            try
            {
                // Optimize for read-heavy operations
                ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
                ChangeTracker.AutoDetectChangesEnabled = false;
                
                Debug.WriteLine("[DbContext] CompassDbContext instance created with optimized settings");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR] DbContext constructor: {ex.Message}");
            }
        }

        public DbSet<LSW_Supervisor> Supervisors { get; set; }
        public DbSet<LSW_TaskTemplates> TaskTemplates { get; set; }
        public DbSet<LSW_Checklist> Checklists { get; set; }
        public DbSet<LSW_Volume> Volumes { get; set; }

        /// <summary>
        /// Tests the database connection
        /// </summary>
        public bool TestConnection()
        {
            try
            {
                Debug.WriteLine("[DbContext] Testing database connection...");
                var canConnect = Database.CanConnect();
                Debug.WriteLine($"[DbContext] Connection test result: {canConnect}");
                return canConnect;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR] DbContext.TestConnection: {ex.Message}");
                Debug.WriteLine($"[ERROR] Stack trace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    Debug.WriteLine($"[ERROR] Inner exception: {ex.InnerException.Message}");
                }
                return false;
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            try
            {
                Debug.WriteLine("[DbContext] Configuring model...");

                // Map entity names to table names explicitly
                modelBuilder.Entity<LSW_Supervisor>().ToTable("LSW_Supervisor");
                modelBuilder.Entity<LSW_TaskTemplates>().ToTable("LSW_TaskTemplates");
                modelBuilder.Entity<LSW_Checklist>().ToTable("LSW_Checklist");
                modelBuilder.Entity<LSW_Volume>().ToTable("LSW_Volume");
                
                // ========== PERFORMANCE INDEXES FOR 500K+ RECORDS ==========
                // These indexes dramatically improve analytics query performance
                
                // LSW_Checklist indexes
                modelBuilder.Entity<LSW_Checklist>()
                    .HasIndex(e => e.LSW_Date)
                    .HasDatabaseName("IX_LSW_Checklist_Date");
                
                modelBuilder.Entity<LSW_Checklist>()
                    .HasIndex(e => e.LSW_SupervisorID)
                    .HasDatabaseName("IX_LSW_Checklist_SupervisorID");
                
                modelBuilder.Entity<LSW_Checklist>()
                    .HasIndex(e => e.LSW_IsCompleted)
                    .HasDatabaseName("IX_LSW_Checklist_IsCompleted");
                
                // Composite index for analytics queries (most important for performance)
                modelBuilder.Entity<LSW_Checklist>()
                    .HasIndex(e => new { e.LSW_Date, e.LSW_SupervisorID, e.LSW_IsCompleted })
                    .HasDatabaseName("IX_LSW_Checklist_Analytics");
                
                // LSW_Supervisor indexes
                modelBuilder.Entity<LSW_Supervisor>()
                    .HasIndex(e => e.LSW_ManagerEmail)
                    .HasDatabaseName("IX_LSW_Supervisor_ManagerEmail");
                
                modelBuilder.Entity<LSW_Supervisor>()
                    .HasIndex(e => e.LSW_IsActive)
                    .HasDatabaseName("IX_LSW_Supervisor_IsActive");

                // Configure relationships if needed
                modelBuilder.Entity<LSW_Checklist>()
                    .HasOne(c => c.TaskTemplate)
                    .WithMany()
                    .HasForeignKey(c => c.LSW_TaskID)
                    .OnDelete(DeleteBehavior.NoAction);

                modelBuilder.Entity<LSW_Checklist>()
                    .HasOne(c => c.Supervisor)
                    .WithMany()
                    .HasForeignKey(c => c.LSW_SupervisorID)
                    .OnDelete(DeleteBehavior.NoAction);

                modelBuilder.Entity<LSW_Volume>()
                    .HasOne(v => v.Supervisor)
                    .WithMany()
                    .HasForeignKey(v => v.LSW_SupervisorID)
                    .OnDelete(DeleteBehavior.NoAction);

                modelBuilder.Entity<LSW_Volume>()
                    .HasOne(v => v.TaskTemplate)
                    .WithMany()
                    .HasForeignKey(v => v.LSW_TaskID)
                    .OnDelete(DeleteBehavior.NoAction);

                Debug.WriteLine("[DbContext] Model configuration complete with performance indexes");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR] DbContext.OnModelCreating: {ex.Message}");
            }
        }
    }
}
