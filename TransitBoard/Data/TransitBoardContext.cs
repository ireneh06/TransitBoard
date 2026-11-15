using Microsoft.EntityFrameworkCore;
using TransitBoard.Models;
using Route = TransitBoard.Models.Route;

namespace TransitBoard.Data;


public class TransitBoardContext:DbContext
{
    //DbSet means Database table
    public DbSet<Stop> Stops { get; set; }
    public DbSet<Route> Routes { get; set; }
    public DbSet<Trip> Trips { get; set; }
    public DbSet<StopTime> StopTimes { get; set; }

    //DbContextOptions -> Configuration of db
    public TransitBoardContext(DbContextOptions<TransitBoardContext> options) : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        //composite primary key
        modelBuilder.Entity<StopTime>().HasKey(st => new {st.TripId, st.StopSequence});

        //foreign keys
        modelBuilder.Entity<Trip>()
            .HasOne(t => t.Route) //a trip points to one route
            .WithMany(r => r.Trips) //a route points to many trips
            .HasForeignKey(t => t.RouteId);

        modelBuilder.Entity<StopTime>()
            .HasOne(s => s.Stop)
            .WithMany(t => t.StopTimes)
            .HasForeignKey(s => s.StopId);

        //Trip Id is foreign and primary key
        modelBuilder.Entity<StopTime>()
            .HasOne(s => s.Trip)
            .WithMany(t => t.StopTimes)
            .HasForeignKey(s => s.TripId);

    }


}
