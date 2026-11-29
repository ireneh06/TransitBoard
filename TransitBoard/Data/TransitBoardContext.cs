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
    public DbSet<CalendarDate> CalendarDates { get; set; }
    public DbSet<ServiceCalendar> ServiceCalendars { get; set; }


    //DbContextOptions -> Configuration of db
    public TransitBoardContext(DbContextOptions<TransitBoardContext> options) : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Composite primary key
        modelBuilder.Entity<StopTime>().HasKey(st => new {st.TripId, st.StopSequence});

        modelBuilder.Entity<CalendarDate>().HasKey(c => new { c.ServiceId, c.Date });

        modelBuilder.Entity<ServiceCalendar>().HasKey(c => c.ServiceId);

        // Foreign keys
        modelBuilder.Entity<Trip>()
            .HasOne(t => t.Route) // A trip points to one route
            .WithMany(r => r.Trips) // A route points to many trips
            .HasForeignKey(t => t.RouteId);

        modelBuilder.Entity<StopTime>()
            .HasOne(s => s.Stop)
            .WithMany(t => t.StopTimes)
            .HasForeignKey(s => s.StopId);

        modelBuilder.Entity<StopTime>()
            .HasOne(s => s.Trip)
            .WithMany(t => t.StopTimes)
            .HasForeignKey(s => s.TripId);
    }


}
