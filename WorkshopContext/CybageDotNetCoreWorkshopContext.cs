using System;
using System.Collections.Generic;
using DemoApi1_24thSep2025.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoApi1_24thSep2025.WorkshopContext;

public partial class CybageDotNetCoreWorkshopContext : DbContext
{
    public CybageDotNetCoreWorkshopContext()
    {
    }

    public CybageDotNetCoreWorkshopContext(DbContextOptions<CybageDotNetCoreWorkshopContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CybageEmployee> CybageEmployees { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=WorkshopConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CybageEmployee>(entity =>
        {
            entity.HasKey(e => e.EmpId).HasName("CybageEmployee_EmpId_Pk");

            entity.ToTable("CybageEmployee");

            entity.HasIndex(e => e.EmpName, "CybageEmployee_EmpName_Idx");

            entity.Property(e => e.EmpId).ValueGeneratedNever();
            entity.Property(e => e.EmpDepartment)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.EmpName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
