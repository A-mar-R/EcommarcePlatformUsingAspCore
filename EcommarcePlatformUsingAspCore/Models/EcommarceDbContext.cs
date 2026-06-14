using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EcommarcePlatformUsingAspCore.Models;

public partial class EcommarceDbContext : DbContext
{
    public EcommarceDbContext()
    {
    }

    public EcommarceDbContext(DbContextOptions<EcommarceDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<SellerInfo> SellerInfos { get; set; }

    public virtual DbSet<UserInfo> UserInfos { get; set; }

    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SellerInfo>(entity =>
        {
            entity.HasKey(e => e.SellerId);

            entity.ToTable("SellerInfo");

            entity.Property(e => e.SellerId).HasColumnName("SellerID");
            entity.Property(e => e.Dob)
                .HasDefaultValueSql("('')")
                .HasColumnName("DOB");
            entity.Property(e => e.SellerEmail)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SellerFirstName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SellerLastName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SellerPassword)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SellerPhone)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<UserInfo>(entity =>
        {
            entity.HasKey(e => e.UserId);

            entity.ToTable("UserInfo");

            entity.Property(e => e.Dob).HasColumnName("DOB");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
