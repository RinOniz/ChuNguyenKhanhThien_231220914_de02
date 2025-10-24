using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace cnkt_231220914_de02.Models;

public partial class ChuNguyenKhanhThien231220914De02Context : DbContext
{
    public ChuNguyenKhanhThien231220914De02Context()
    {
    }

    public ChuNguyenKhanhThien231220914De02Context(DbContextOptions<ChuNguyenKhanhThien231220914De02Context> options)
        : base(options)
    {
    }

    public virtual DbSet<CnktCatalog> CnktCatalogs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-R5AST0M\\SQLEXPRESS;Database=ChuNguyenKhanhThien_231220914_de02;Trusted_Connection=True;Encrypt=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CnktCatalog>(entity =>
        {
            entity.HasKey(e => e.CnktId).HasName("PK__cnktCata__BEAE33DFD17E7B08");

            entity.ToTable("cnktCatalog");

            entity.Property(e => e.CnktId)
                .HasMaxLength(20)
                .HasColumnName("cnktId");
            entity.Property(e => e.CnktCateActive)
                .HasDefaultValue(false)
                .HasColumnName("cnktCateActive");
            entity.Property(e => e.CnktCateName)
                .HasMaxLength(50)
                .HasColumnName("cnktCateName");
            entity.Property(e => e.CnktCatePrice).HasColumnName("cnktCatePrice");
            entity.Property(e => e.CnktCateQty).HasColumnName("cnktCateQty");
            entity.Property(e => e.CnktPicture)
                .HasMaxLength(100)
                .HasColumnName("cnktPicture");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
