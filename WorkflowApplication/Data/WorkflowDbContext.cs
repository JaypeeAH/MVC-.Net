using Microsoft.EntityFrameworkCore;
using WorkflowApplication.Models;

namespace WorkflowApplication.Data;

public class WorkflowDbContext : DbContext
{
    public WorkflowDbContext(DbContextOptions<WorkflowDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<AssignmentRule> AssignmentRules { get; set; }
    public DbSet<RuleCondition> RuleConditions { get; set; }
    public DbSet<Case> Cases { get; set; }
    public DbSet<EmailAttachment> EmailAttachments { get; set; }
    public DbSet<CaseCommunication> CaseCommunications { get; set; }
    public DbSet<CommunicationAttachment> CommunicationAttachments { get; set; }
    public DbSet<CaseAssignmentHistory> CaseAssignmentHistory { get; set; }
    public DbSet<CaseStatusHistory> CaseStatusHistory { get; set; }
    public DbSet<ApplicationSetting> ApplicationSettings { get; set; }
    public DbSet<MailboxSyncLog> MailboxSyncLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User indexes
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Case indexes
        modelBuilder.Entity<Case>()
            .HasIndex(c => c.OriginEmailID)
            .IsUnique();

        modelBuilder.Entity<Case>()
            .HasIndex(c => c.CaseNumber)
            .IsUnique();

        modelBuilder.Entity<Case>()
            .HasIndex(c => c.Status);

        modelBuilder.Entity<Case>()
            .HasIndex(c => c.AssignedToUserID);

        modelBuilder.Entity<Case>()
            .HasIndex(c => c.ReceivedDate);

        modelBuilder.Entity<Case>()
            .HasIndex(c => c.SenderEmail);

        // CaseCommunication indexes
        modelBuilder.Entity<CaseCommunication>()
            .HasIndex(cc => cc.CaseID);

        modelBuilder.Entity<CaseCommunication>()
            .HasIndex(cc => cc.MessageType);

        modelBuilder.Entity<CaseCommunication>()
            .HasIndex(cc => cc.CreatedDate);

        // AssignmentRule indexes
        modelBuilder.Entity<AssignmentRule>()
            .HasIndex(ar => new { ar.Priority, ar.IsActive });

        // CaseAssignmentHistory indexes
        modelBuilder.Entity<CaseAssignmentHistory>()
            .HasIndex(cah => cah.CaseID);

        modelBuilder.Entity<CaseAssignmentHistory>()
            .HasIndex(cah => cah.AssignmentDate);

        // CaseStatusHistory indexes
        modelBuilder.Entity<CaseStatusHistory>()
            .HasIndex(csh => csh.CaseID);

        modelBuilder.Entity<CaseStatusHistory>()
            .HasIndex(csh => csh.ChangedDate);

        // ApplicationSetting unique index
        modelBuilder.Entity<ApplicationSetting>()
            .HasIndex(a => a.SettingKey)
            .IsUnique();

        // Configure relationships with cascade delete
        modelBuilder.Entity<Case>()
            .HasMany(c => c.Attachments)
            .WithOne(a => a.Case)
            .HasForeignKey(a => a.CaseID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Case>()
            .HasMany(c => c.Communications)
            .WithOne(cc => cc.Case)
            .HasForeignKey(cc => cc.CaseID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<CaseCommunication>()
            .HasMany(cc => cc.Attachments)
            .WithOne(ca => ca.Communication)
            .HasForeignKey(ca => ca.CommunicationID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AssignmentRule>()
            .HasMany(ar => ar.Conditions)
            .WithOne(rc => rc.Rule)
            .HasForeignKey(rc => rc.RuleID)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure relationships with restrict delete (to preserve history)
        modelBuilder.Entity<Case>()
            .HasOne(c => c.AssignedToUser)
            .WithMany(u => u.AssignedCases)
            .HasForeignKey(c => c.AssignedToUserID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AssignmentRule>()
            .HasOne(ar => ar.AssignToUser)
            .WithMany()
            .HasForeignKey(ar => ar.AssignToUserID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AssignmentRule>()
            .HasOne(ar => ar.CreatedByUser)
            .WithMany(u => u.CreatedRules)
            .HasForeignKey(ar => ar.CreatedByUserID)
            .OnDelete(DeleteBehavior.Restrict);

        // Seed default admin user
        modelBuilder.Entity<User>().HasData(
            new User
            {
                UserID = 1,
                Username = "admin",
                Email = "admin@company.com",
                FirstName = "System",
                LastName = "Administrator",
                Role = "Admin",
                IsActive = true,
                CreatedDate = DateTime.Now,
                LastModifiedDate = DateTime.Now
            }
        );
    }
}
