using BikeDealerWebAPI.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace BikeDealerWebAPI.Data;

public partial class BikeDealerContext : IdentityDbContext<ApplicationUser>
{
    public int? CurrentManufacturerId { get; set; }
    public string? CurrentUserId { get; set; }
    public BikeDealerContext()
    {
    }

    public BikeDealerContext(DbContextOptions<BikeDealerContext> options)
        : base(options)
    {
    }

    public virtual DbSet<BikeStore> BikeStores { get; set; }

    public virtual DbSet<Dealer> Dealers { get; set; }

    public virtual DbSet<DealerMaster> DealerMasters { get; set; }

    public virtual DbSet<Manufacturer> Manufacturers { get; set; }
    public DbSet<DealerOrder> DealerOrders { get; set; }  
    public virtual DbSet<Invite> Invites { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=BikeDealerDB");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Ensure Identity mappings are applied
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<BikeStore>(entity =>
        {
            entity.HasKey(e => e.BikeId).HasName("PK__BikeStor__7DC8172173B9BC57");

            entity.HasOne(bs => bs.Manufacturer)
                  .WithMany(m => m.BikeStores)
                  .HasForeignKey(bs => bs.ManufacturerId)
                  .OnDelete(DeleteBehavior.Restrict)
                  .HasConstraintName("FK_BikeStore_Manufacturer");
            entity.HasQueryFilter(b => CurrentManufacturerId == null || b.ManufacturerId == CurrentManufacturerId);
        });

        modelBuilder.Entity<Dealer>(entity =>
        {
            entity.HasKey(e => e.DealerId).HasName("PK__Dealers__CA2F8EB267B6483C");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Manufacturer)
            .WithMany(m => m.Dealers)
            .HasForeignKey(d => d.ManufacturerId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Dealer_Manufacturer");
            
            entity.HasQueryFilter(d => CurrentManufacturerId == null || d.ManufacturerId == CurrentManufacturerId);
        });

        modelBuilder.Entity<DealerMaster>(entity =>
        {
            entity.HasKey(e => e.DealerMasterId).HasName("PK__DealerMa__70FBBB32A16E5E85");

            entity.HasOne(d => d.Bike)
                  .WithMany(p => p.DealerMasters)
                  .HasConstraintName("FK_DealerMaster_Bike");

            entity.HasOne(d => d.Dealer)
                  .WithMany(p => p.DealerMasters)
                  .HasConstraintName("FK_DealerMaster_Dealer");

            entity.HasOne(dm => dm.Manufacturer)
                  .WithMany(m => m.DealerMasters)
                  .HasForeignKey(dm => dm.ManufacturerId)
                  .OnDelete(DeleteBehavior.Restrict)
                  .HasConstraintName("FK_DealerMaster_Manufacturer");
            entity.HasQueryFilter(dm => CurrentManufacturerId == null || dm.ManufacturerId == CurrentManufacturerId);
        });

        // Corrected ApplicationUser mapping
        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.HasOne(u => u.Manufacturer)
                  .WithMany(m => m.Users)
                  .HasForeignKey(u => u.ManufacturerId)
                  .OnDelete(DeleteBehavior.Restrict)
                  .HasConstraintName("FK_ApplicationUser_Manufacturer");
        });

        OnModelCreatingPartial(modelBuilder);
    }
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var entries = ChangeTracker.Entries()
            .Where(e => e.Entity is BaseEntity && (e.State == EntityState.Added || e.State == EntityState.Modified));

        foreach (var entry in entries)
        {
            var entity = (BaseEntity)entry.Entity;
            if (entry.State == EntityState.Added)
            {
                entity.CreatedAt = now;
                entity.CreatedBy ??= CurrentUserId;
            }
            else
            {
                entity.UpdatedAt = now;
                entity.UpdatedBy = CurrentUserId;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }


    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
