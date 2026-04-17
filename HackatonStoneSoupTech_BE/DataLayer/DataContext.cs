using HackatonStoneSoupTech_BE.Models;
using Microsoft.EntityFrameworkCore;

namespace HackatonStoneSoupTech_BE.DataLayer;

public class DataContext : DbContext
{
    public DbSet<Listing> Listings { get; set; } = null!;

    public DataContext(DbContextOptions<DataContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Listing>(entity =>
        {
            entity.ToTable("listings");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Title).HasColumnName("title").IsRequired();
            entity.Property(e => e.Description).HasColumnName("description").IsRequired();
            entity.Property(e => e.Rooms).HasColumnName("rooms");
            entity.Property(e => e.AreaSqm).HasColumnName("area_sqm");
            entity.Property(e => e.Price).HasColumnName("price");
            entity.Property(e => e.ListingType).HasColumnName("listing_type");
            entity.Property(e => e.Tags).HasColumnName("tags").IsRequired();
            entity.Property(e => e.Lat).HasColumnName("lat");
            entity.Property(e => e.Lon).HasColumnName("lon");
            entity.Property(e => e.Floor).HasColumnName("floor");
        });
    }
}