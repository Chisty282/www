using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace WinFormsApp30.Models;

public partial class ZNagaeva1Context : DbContext
{
    public ZNagaeva1Context()
    {
    }

    public ZNagaeva1Context(DbContextOptions<ZNagaeva1Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Admin> Admins { get; set; }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Kategorium> Kategoria { get; set; }

    public virtual DbSet<Mera> Meras { get; set; }

    public virtual DbSet<Postav> Postavs { get; set; }

    public virtual DbSet<Proizvod> Proizvods { get; set; }

    public virtual DbSet<Rol> Rols { get; set; }

    public virtual DbSet<Seller> Sellers { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    public virtual DbSet<Tovar> Tovars { get; set; }

    public virtual DbSet<Zakaz> Zakazs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=85.239.57.125;database=z_nagaeva_1;uid=z_nagaeva;password=Password123!", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.46-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Admin>(entity =>
        {
            entity.HasKey(e => e.Idadmin).HasName("PRIMARY");

            entity.ToTable("admin");

            entity.Property(e => e.Idadmin).HasColumnName("idadmin");
            entity.Property(e => e.Login)
                .HasMaxLength(45)
                .HasColumnName("login");
            entity.Property(e => e.Password)
                .HasMaxLength(45)
                .HasColumnName("password");
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.Idclient).HasName("PRIMARY");

            entity.ToTable("client");

            entity.Property(e => e.Idclient).HasColumnName("idclient");
            entity.Property(e => e.Login)
                .HasMaxLength(45)
                .HasColumnName("login");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.Number)
                .HasMaxLength(45)
                .HasColumnName("number");
            entity.Property(e => e.Password)
                .HasMaxLength(45)
                .HasColumnName("password");
            entity.Property(e => e.Pochta)
                .HasMaxLength(100)
                .HasColumnName("pochta");
            entity.Property(e => e.Rol).HasColumnName("rol");
        });

        modelBuilder.Entity<Kategorium>(entity =>
        {
            entity.HasKey(e => e.Idkategoria).HasName("PRIMARY");

            entity.ToTable("kategoria");

            entity.Property(e => e.Idkategoria)
                .ValueGeneratedNever()
                .HasColumnName("idkategoria");
            entity.Property(e => e.Kategoria)
                .HasMaxLength(45)
                .HasColumnName("kategoria");
        });

        modelBuilder.Entity<Mera>(entity =>
        {
            entity.HasKey(e => e.Idmera).HasName("PRIMARY");

            entity.ToTable("mera");

            entity.Property(e => e.Idmera)
                .ValueGeneratedNever()
                .HasColumnName("idmera");
            entity.Property(e => e.Mera1)
                .HasMaxLength(45)
                .HasColumnName("mera");
        });

        modelBuilder.Entity<Postav>(entity =>
        {
            entity.HasKey(e => e.Idpostav).HasName("PRIMARY");

            entity.ToTable("postav");

            entity.Property(e => e.Idpostav)
                .ValueGeneratedNever()
                .HasColumnName("idpostav");
            entity.Property(e => e.Postav1)
                .HasMaxLength(45)
                .HasColumnName("postav");
        });

        modelBuilder.Entity<Proizvod>(entity =>
        {
            entity.HasKey(e => e.Idproizvod).HasName("PRIMARY");

            entity.ToTable("proizvod");

            entity.Property(e => e.Idproizvod)
                .ValueGeneratedNever()
                .HasColumnName("idproizvod");
            entity.Property(e => e.Proizvod1)
                .HasMaxLength(45)
                .HasColumnName("proizvod");
        });

        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(e => e.Idrol).HasName("PRIMARY");

            entity.ToTable("rol");

            entity.Property(e => e.Idrol)
                .ValueGeneratedNever()
                .HasColumnName("idrol");
            entity.Property(e => e.Rol1)
                .HasMaxLength(45)
                .HasColumnName("rol");
        });

        modelBuilder.Entity<Seller>(entity =>
        {
            entity.HasKey(e => e.Idseller).HasName("PRIMARY");

            entity.ToTable("seller");

            entity.Property(e => e.Idseller).HasColumnName("idseller");
            entity.Property(e => e.Login)
                .HasMaxLength(45)
                .HasColumnName("login");
            entity.Property(e => e.Password)
                .HasMaxLength(45)
                .HasColumnName("password");
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.HasKey(e => e.Idstatus).HasName("PRIMARY");

            entity.ToTable("status");

            entity.Property(e => e.Idstatus)
                .ValueGeneratedNever()
                .HasColumnName("idstatus");
            entity.Property(e => e.Status1)
                .HasMaxLength(45)
                .HasColumnName("status");
        });

        modelBuilder.Entity<Tovar>(entity =>
        {
            entity.HasKey(e => e.Idtovar).HasName("PRIMARY");

            entity.ToTable("tovar");

            entity.Property(e => e.Idtovar).HasColumnName("idtovar");
            entity.Property(e => e.Art)
                .HasMaxLength(45)
                .HasColumnName("art");
            entity.Property(e => e.Kategoria).HasColumnName("kategoria");
            entity.Property(e => e.Mera).HasColumnName("mera");
            entity.Property(e => e.Name)
                .HasMaxLength(45)
                .HasColumnName("name");
            entity.Property(e => e.Opisanie)
                .HasMaxLength(45)
                .HasColumnName("opisanie");
            entity.Property(e => e.Ost)
                .HasMaxLength(45)
                .HasColumnName("ost");
            entity.Property(e => e.Postav).HasColumnName("postav");
            entity.Property(e => e.Price)
                .HasPrecision(10, 2)
                .HasColumnName("price");
            entity.Property(e => e.Proizvod).HasColumnName("proizvod");
            entity.Property(e => e.Sale)
                .HasMaxLength(45)
                .HasColumnName("sale");
        });

        modelBuilder.Entity<Zakaz>(entity =>
        {
            entity.HasKey(e => e.Idzakaz).HasName("PRIMARY");

            entity.ToTable("zakaz");

            entity.Property(e => e.Idzakaz).HasColumnName("idzakaz");
            entity.Property(e => e.Adres)
                .HasMaxLength(100)
                .HasColumnName("adres");
            entity.Property(e => e.Art)
                .HasMaxLength(45)
                .HasColumnName("art");
            entity.Property(e => e.DataD).HasColumnName("dataD");
            entity.Property(e => e.DataZ).HasColumnName("dataZ");
            entity.Property(e => e.Kolvo)
                .HasMaxLength(45)
                .HasColumnName("kolvo");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.Status).HasColumnName("status");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
