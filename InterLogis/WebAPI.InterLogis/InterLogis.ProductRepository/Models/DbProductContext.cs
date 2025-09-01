using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace InterLogis.ProductRepository.Models;

public partial class DbProductContext : DbContext
{
    public DbProductContext()
    {
    }

    public DbProductContext(DbContextOptions<DbProductContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Currency> Currencies { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductCategory> ProductCategories { get; set; }

    public virtual DbSet<ProductMetaKey> ProductMetaKeys { get; set; }

    public virtual DbSet<ProductMetum> ProductMeta { get; set; }

    public virtual DbSet<ProductPrice> ProductPrices { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-JFJE4AR\\SQLEXPRESS;Database=InterLogis;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Currency>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Currency__3214EC0726C0EA64");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Product__3214EC074B13140A");

            entity.HasOne(d => d.ProductCategory).WithMany(p => p.Products).HasConstraintName("FK__Product__Product__4316F928");
        });

        modelBuilder.Entity<ProductCategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ProductC__3214EC07129F31AC");
        });

        modelBuilder.Entity<ProductMetaKey>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ProductM__3214EC075750B2B0");
        });

        modelBuilder.Entity<ProductMetum>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ProductM__3214EC07D4BA1F36");

            entity.HasOne(d => d.Product).WithMany(p => p.ProductMeta).HasConstraintName("FK__ProductMe__Produ__6EF57B66");

            entity.HasOne(d => d.ProductMetaKey).WithMany(p => p.ProductMeta).HasConstraintName("FK__ProductMe__Produ__6FE99F9F");
        });

        modelBuilder.Entity<ProductPrice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ProductP__3214EC07EA24DE5F");

            entity.HasOne(d => d.Currency).WithMany(p => p.ProductPrices).HasConstraintName("FK__ProductPr__Curre__47DBAE45");

            entity.HasOne(d => d.Product).WithMany(p => p.ProductPrices).HasConstraintName("FK__ProductPr__Produ__48CFD27E");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
