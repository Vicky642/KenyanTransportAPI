using Microsoft.EntityFrameworkCore;
using KenyanTransportAPI.Models;
using RouteModel = KenyanTransportAPI.Models.Route;
using StageModel = KenyanTransportAPI.Models.Stage;
using FareModel = KenyanTransportAPI.Models.Fare;

namespace KenyanTransportAPI.Data;

public class TransportDbContext : DbContext
{
    public TransportDbContext(DbContextOptions<TransportDbContext> options) : base(options)
    {
    }
    
    public DbSet<RouteModel> Routes { get; set; }
    public DbSet<StageModel> Stages { get; set; }
    public DbSet<FareModel> Fares { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Configure Route entity
        modelBuilder.Entity<RouteModel>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.RouteNumber).IsUnique();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.RouteNumber).IsRequired().HasMaxLength(20);
        });
        
        // Configure Stage entity
        modelBuilder.Entity<StageModel>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Latitude).IsRequired();
            entity.Property(e => e.Longitude).IsRequired();
            
            entity.HasOne(e => e.Route)
                  .WithMany(r => r.Stages)
                  .HasForeignKey(e => e.RouteId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
        
        // Configure Fare entity
        modelBuilder.Entity<FareModel>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Amount).HasColumnType("decimal(10,2)");
            
            entity.HasOne(e => e.Route)
                  .WithMany(r => r.Fares)
                  .HasForeignKey(e => e.RouteId)
                  .OnDelete(DeleteBehavior.Cascade);
                  
            entity.HasOne(e => e.FromStage)
                  .WithMany(s => s.FaresFrom)
                  .HasForeignKey(e => e.FromStageId)
                  .OnDelete(DeleteBehavior.Restrict);
                  
            entity.HasOne(e => e.ToStage)
                  .WithMany(s => s.FaresTo)
                  .HasForeignKey(e => e.ToStageId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
