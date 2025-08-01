using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace webapi.Repository.Models;

public partial class SurpriseTaskContext : DbContext
{
    public SurpriseTaskContext()
    {
    }

    public SurpriseTaskContext(DbContextOptions<SurpriseTaskContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserCourseMapping> UserCourseMappings { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Database=SurpriseTask;Username=postgres;password=tatva123");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>(entity =>
        {
            entity.Property(e => e.CreatedById).HasDefaultValue(0);
            entity.Property(e => e.DeletedById).HasDefaultValue(0);
            entity.Property(e => e.EditedById).HasDefaultValue(0);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.Password)
                .HasDefaultValueSql("''::text")
                .HasColumnName("password");
        });

        modelBuilder.Entity<UserCourseMapping>(entity =>
        {
            entity.HasKey(e => e.MappingId);

            entity.ToTable("UserCourseMapping");

            entity.HasIndex(e => e.CourseId, "IX_UserCourseMapping_CourseId");

            entity.HasIndex(e => e.UserId, "IX_UserCourseMapping_UserId");

            entity.HasOne(d => d.Course).WithMany(p => p.UserCourseMappings).HasForeignKey(d => d.CourseId);

            entity.HasOne(d => d.User).WithMany(p => p.UserCourseMappings).HasForeignKey(d => d.UserId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
