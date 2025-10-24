using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace NguyenThiGiang_231230754_de02.Models;

public partial class NguyenThiGiang231230754De02Context : DbContext
{
    public NguyenThiGiang231230754De02Context()
    {
    }

    public NguyenThiGiang231230754De02Context(DbContextOptions<NguyenThiGiang231230754De02Context> options)
        : base(options)
    {
    }

    public virtual DbSet<HvtCatalog> HvtCatalogs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-RN03HOK\\SQLEXPRESS;Database=NguyenThiGiang_231230754_de02;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<HvtCatalog>(entity =>
        {
            entity.HasKey(e => e.HvtId).HasName("PK__HvtCatal__65251A3A2D57E521");

            entity.ToTable("HvtCatalog");

            entity.Property(e => e.HvtId).HasColumnName("hvtId");
            entity.Property(e => e.HvtCateActive).HasColumnName("hvtCateActive");
            entity.Property(e => e.HvtCateName)
                .HasMaxLength(100)
                .HasColumnName("hvtCateName");
            entity.Property(e => e.HvtCatePrice)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("hvtCatePrice");
            entity.Property(e => e.HvtCateQty).HasColumnName("hvtCateQty");
            entity.Property(e => e.HvtPicture)
                .HasMaxLength(255)
                .HasColumnName("hvtPicture");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
