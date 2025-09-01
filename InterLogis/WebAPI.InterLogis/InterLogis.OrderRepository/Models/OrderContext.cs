using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace InterLogis.OrderRepository.Models;

public partial class OrderContext : DbContext
{
    public OrderContext()
    {
    }

    public OrderContext(DbContextOptions<OrderContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Currency> Currencies { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<CustomerEmail> CustomerEmails { get; set; }

    public virtual DbSet<CustomerPhone> CustomerPhones { get; set; }

    public virtual DbSet<DocumentType> DocumentTypes { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderDelivery> OrderDeliveries { get; set; }

    public virtual DbSet<OrderDetail> OrderDetails { get; set; }

    public virtual DbSet<OrderMetaKey> OrderMetaKeys { get; set; }

    public virtual DbSet<OrderMetum> OrderMeta { get; set; }

    public virtual DbSet<OrderStatus> OrderStatuses { get; set; }

    public virtual DbSet<OrderType> OrderTypes { get; set; }

    public virtual DbSet<PhoneType> PhoneTypes { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-JFJE4AR\\SQLEXPRESS;Database=InterLogis;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Currency>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Currency__3214EC0726C0EA64");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Customer__3214EC07E0EF4364");

            entity.HasOne(d => d.DocumentType).WithMany(p => p.Customers).HasConstraintName("FK__Customer__Docume__35BCFE0A");
        });

        modelBuilder.Entity<CustomerEmail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Customer__3214EC0711A98E85");

            entity.HasOne(d => d.Customer).WithMany(p => p.CustomerEmails).HasConstraintName("FK__CustomerE__Custo__38996AB5");
        });

        modelBuilder.Entity<CustomerPhone>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Customer__3214EC074397E188");

            entity.HasOne(d => d.Customer).WithMany(p => p.CustomerPhones).HasConstraintName("FK__CustomerP__Custo__3D5E1FD2");

            entity.HasOne(d => d.PhoneTypeNavigation).WithMany(p => p.CustomerPhones).HasConstraintName("FK__CustomerP__Phone__3E52440B");
        });

        modelBuilder.Entity<DocumentType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Document__3214EC07806C33F3");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Order__3214EC07C1BC51E1");

            entity.HasOne(d => d.Currency).WithMany(p => p.Orders).HasConstraintName("FK__Order__CurrencyI__52593CB8");

            entity.HasOne(d => d.Customer).WithMany(p => p.Orders).HasConstraintName("FK__Order__CustomerI__5165187F");

            entity.HasOne(d => d.OrderStatus).WithMany(p => p.Orders).HasConstraintName("FK__Order__OrderStat__5070F446");

            entity.HasOne(d => d.OrderType).WithMany(p => p.Orders).HasConstraintName("FK__Order__OrderType__4F7CD00D");
        });

        modelBuilder.Entity<OrderDelivery>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__OrderDel__3214EC074EDFA855");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderDeliveries).HasConstraintName("FK__OrderDeli__Order__59063A47");
        });

        modelBuilder.Entity<OrderDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__OrderDet__3214EC0730E65292");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderDetails).HasConstraintName("FK__OrderDeta__Order__5535A963");

            entity.HasOne(d => d.Product).WithMany(p => p.OrderDetails).HasConstraintName("FK__OrderDeta__Produ__5629CD9C");
        });

        modelBuilder.Entity<OrderMetaKey>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__OrderMet__3214EC072D5B157E");
        });

        modelBuilder.Entity<OrderMetum>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__OrderMet__3214EC0784A91E5A");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderMeta).HasConstraintName("FK__OrderMeta__Order__693CA210");

            entity.HasOne(d => d.OrderMetaKey).WithMany(p => p.OrderMeta).HasConstraintName("FK__OrderMeta__Order__6A30C649");
        });

        modelBuilder.Entity<OrderStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__OrderSta__3214EC079920F74C");
        });

        modelBuilder.Entity<OrderType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__OrderTyp__3214EC073974EE25");
        });

        modelBuilder.Entity<PhoneType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__PhoneTyp__3214EC07CDA13751");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Product__3214EC074B13140A");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
