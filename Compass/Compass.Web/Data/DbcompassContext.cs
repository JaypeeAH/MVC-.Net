using System;
using System.Collections.Generic;
using Compass.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace Compass.Web.Data;

public partial class DbcompassContext : DbContext
{
    public DbcompassContext()
    {
    }

    public DbcompassContext(DbContextOptions<DbcompassContext> options)
        : base(options)
    {
    }

    public virtual DbSet<LswChecklist> LswChecklists { get; set; }

    public virtual DbSet<LswSupervisorDim> LswSupervisorDims { get; set; }

    public virtual DbSet<LswTaskTemplatesDim> LswTaskTemplatesDims { get; set; }

    public virtual DbSet<LswVolume> LswVolumes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=DefaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LswChecklist>(entity =>
        {
            entity.HasKey(e => e.LswChecklistId).HasName("PK__LSW_Chec__467F1C2D014A43BF");

            entity.ToTable("LSW_Checklist", "dbo");

            entity.Property(e => e.LswChecklistId).HasColumnName("LSW_ChecklistID");
            entity.Property(e => e.AssignedTo)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.LswCategory)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("LSW_Category");
            entity.Property(e => e.LswComments)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("LSW_Comments");
            entity.Property(e => e.LswCompletedAt)
                .HasColumnType("datetime")
                .HasColumnName("LSW_CompletedAt");
            entity.Property(e => e.LswDate)
                .HasColumnType("datetime")
                .HasColumnName("LSW_Date");
            entity.Property(e => e.LswIncReason)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("LSW_IncReason");
            entity.Property(e => e.LswIsCompleted)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("LSW_IsCompleted");
            entity.Property(e => e.LswPriority)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("LSW_Priority");
            entity.Property(e => e.LswSupervisorId).HasColumnName("LSW_SupervisorID");
            entity.Property(e => e.LswTaskId).HasColumnName("LSW_TaskID");
            entity.Property(e => e.LswTaskType)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("LSW_TaskType");
            entity.Property(e => e.TaskDescription)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.TaskName)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.LswSupervisor).WithMany(p => p.LswChecklists)
                .HasForeignKey(d => d.LswSupervisorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LSW_SupervisorDIM_TO_LSW_Checklist");

            entity.HasOne(d => d.LswTask).WithMany(p => p.LswChecklists)
                .HasForeignKey(d => d.LswTaskId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LSW_TaskTemplatesDIM_TO_LSW_Checklist");
        });

        modelBuilder.Entity<LswSupervisorDim>(entity =>
        {
            entity.HasKey(e => e.LswSupervisorId).HasName("PK__LSW_Supe__61AC0A2A3AF10997");

            entity.ToTable("LSW_SupervisorDIM", "dbo");

            entity.Property(e => e.LswSupervisorId)
                .ValueGeneratedNever()
                .HasColumnName("LSW_SupervisorID");
            entity.Property(e => e.LswDepartment)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("LSW_Department");
            entity.Property(e => e.LswDirectorEmail)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("LSW_DirectorEmail");
            entity.Property(e => e.LswIsActive)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("LSW_IsActive");
            entity.Property(e => e.LswManagerEmail)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("LSW_ManagerEmail");
            entity.Property(e => e.LswPosition)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("LSW_Position");
            entity.Property(e => e.LswRole)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("LSW_Role");
            entity.Property(e => e.LswSupervisorName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("LSW_SupervisorName");
            entity.Property(e => e.Title).HasColumnType("text");
        });

        modelBuilder.Entity<LswTaskTemplatesDim>(entity =>
        {
            entity.HasKey(e => e.LswTaskId).HasName("PK__LSW_Task__B49111DF50BD6403");

            entity.ToTable("LSW_TaskTemplatesDIM", "dbo");

            entity.Property(e => e.LswTaskId)
                .ValueGeneratedNever()
                .HasColumnName("LSW_TaskID");
            entity.Property(e => e.LswCategory)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("LSW_Category");
            entity.Property(e => e.LswDescription)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("LSW_Description");
            entity.Property(e => e.LswTaskType)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("LSW_TaskType");
            entity.Property(e => e.TaskName)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<LswVolume>(entity =>
        {
            entity.HasKey(e => e.LswVolumeId).HasName("PK__LSW_Volu__9F672D3451BD431C");

            entity.ToTable("LSW_Volume", "dbo");

            entity.Property(e => e.LswVolumeId).HasColumnName("LSW_VolumeID");
            entity.Property(e => e.LswBacklog).HasColumnName("LSW_Backlog");
            entity.Property(e => e.LswCompleted).HasColumnName("LSW_Completed");
            entity.Property(e => e.LswDate)
                .HasColumnType("datetime")
                .HasColumnName("LSW_Date");
            entity.Property(e => e.LswNew).HasColumnName("LSW_New");
            entity.Property(e => e.LswOnDeck).HasColumnName("LSW_OnDeck");
            entity.Property(e => e.LswOnLeave).HasColumnName("LSW_OnLeave");
            entity.Property(e => e.LswSupervisorId).HasColumnName("LSW_SupervisorID");
            entity.Property(e => e.LswTaskId).HasColumnName("LSW_TaskID");

            entity.HasOne(d => d.LswSupervisor).WithMany(p => p.LswVolumes)
                .HasForeignKey(d => d.LswSupervisorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LSW_SupervisorDIM_TO_LSW_Volume");

            entity.HasOne(d => d.LswTask).WithMany(p => p.LswVolumes)
                .HasForeignKey(d => d.LswTaskId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LSW_TaskTemplatesDIM_TO_LSW_Volume");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
