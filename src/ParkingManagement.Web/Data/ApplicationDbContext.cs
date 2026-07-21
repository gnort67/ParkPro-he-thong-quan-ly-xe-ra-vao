using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ParkingManagement.Web.Models;

namespace ParkingManagement.Web.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<VehicleType> VehicleTypes { get; set; } = null!;
    public DbSet<ParkingZone> ParkingZones { get; set; } = null!;
    public DbSet<Customer> Customers { get; set; } = null!;
    public DbSet<Vehicle> Vehicles { get; set; } = null!;
    public DbSet<ParkingSession> ParkingSessions { get; set; } = null!;
    public DbSet<Invoice> Invoices { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Vehicle>()
            .HasOne(v => v.VehicleType)
            .WithMany(t => t.Vehicles)
            .HasForeignKey(v => v.VehicleTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Vehicle>()
            .HasOne(v => v.Customer)
            .WithMany(c => c.Vehicles)
            .HasForeignKey(v => v.CustomerId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<Vehicle>()
            .HasIndex(v => v.LicensePlate)
            .IsUnique();

        builder.Entity<ParkingSession>()
            .HasOne(s => s.Vehicle)
            .WithMany(v => v.ParkingSessions)
            .HasForeignKey(s => s.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ParkingSession>()
            .HasOne(s => s.Zone)
            .WithMany(z => z.ParkingSessions)
            .HasForeignKey(s => s.ZoneId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ParkingSession>()
            .HasIndex(s => s.TicketCode)
            .IsUnique();

        builder.Entity<Invoice>()
            .HasOne(i => i.ParkingSession)
            .WithOne(s => s.Invoice)
            .HasForeignKey<Invoice>(i => i.ParkingSessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Invoice>()
            .HasOne(i => i.Customer)
            .WithMany()
            .HasForeignKey(i => i.CustomerId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<Invoice>()
            .HasIndex(i => i.InvoiceCode)
            .IsUnique();
    }
}
