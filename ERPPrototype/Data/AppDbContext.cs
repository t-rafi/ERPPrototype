using System;
using System.Collections.Generic;
using ERPPrototype.Data.Generated;
using Microsoft.EntityFrameworkCore;

namespace ERPPrototype.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<BookingList> BookingLists { get; set; }

    public virtual DbSet<ProjectInfo> ProjectInfos { get; set; }

    public virtual DbSet<UnitInfo> UnitInfos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BookingList>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__BookingL__3213E83F360EE7DA");

            entity.ToTable("BookingList");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Acccode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("acccode");
            entity.Property(e => e.Accdesc)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("accdesc");
            entity.Property(e => e.BookingDate).HasColumnName("booking_date");
            entity.Property(e => e.BookingNotes)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("booking_notes");
            entity.Property(e => e.Comcod)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("comcod");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_date");
            entity.Property(e => e.Creatusername)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("creatusername");
            entity.Property(e => e.Custcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("custcode");
            entity.Property(e => e.Customername)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("customername");
            entity.Property(e => e.IsCancel).HasColumnName("is_cancel");
            entity.Property(e => e.Qty)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("qty");
            entity.Property(e => e.Rescode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("rescode");
            entity.Property(e => e.UnitName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("unit_name");
        });

        modelBuilder.Entity<ProjectInfo>(entity =>
        {
            entity.HasKey(e => e.Acccode).HasName("PK__ProjectI__8DA1718F580041EB");

            entity.ToTable("ProjectInfo");

            entity.Property(e => e.Acccode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("acccode");
            entity.Property(e => e.Accdesc)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("accdesc");
        });

        modelBuilder.Entity<UnitInfo>(entity =>
        {
            entity.HasKey(e => e.Rescode).HasName("PK__UnitInfo__B8FCEFF447E4328E");

            entity.ToTable("UnitInfo");

            entity.Property(e => e.Rescode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("rescode");
            entity.Property(e => e.Acccode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("acccode");
            entity.Property(e => e.UnitName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("unit_name");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
