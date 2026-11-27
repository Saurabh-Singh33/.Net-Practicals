using Microsoft.EntityFrameworkCore;
using SmartCampusPortal.Models;

namespace SmartCampusPortal.Data;

public class SmartCampusDbContext : DbContext
{
    public SmartCampusDbContext(DbContextOptions<SmartCampusDbContext> options) : base(options)
    {
    }

    public DbSet<CampusService> CampusServices => Set<CampusService>();
    public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();
    public DbSet<Facility> Facilities => Set<Facility>();
    public DbSet<FacilityBooking> FacilityBookings => Set<FacilityBooking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ServiceRequest Configuration
        modelBuilder.Entity<ServiceRequest>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.TicketCode).IsUnique();
            entity.Property(e => e.TicketCode).IsRequired().HasMaxLength(30);

            entity.HasOne(e => e.CampusService)
                  .WithMany(s => s.ServiceRequests)
                  .HasForeignKey(e => e.CampusServiceId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Facility Configuration
        modelBuilder.Entity<Facility>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
        });

        // FacilityBooking Configuration
        modelBuilder.Entity<FacilityBooking>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.BookingCode).IsUnique();
            entity.Property(e => e.BookingCode).IsRequired().HasMaxLength(30);

            entity.HasOne(e => e.Facility)
                  .WithMany(f => f.Bookings)
                  .HasForeignKey(e => e.FacilityId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
