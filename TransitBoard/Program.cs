using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Internal;
using TransitBoard.Data;
using TransitBoard.Models;
using TransitBoard.Services;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TransitBoardContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
      ));


// Add services to the container.

builder.Services.AddScoped<GtfsImporter>();
builder.Services.AddScoped<ScheduleService>();
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var importer = scope.ServiceProvider
    .GetRequiredService<GtfsImporter>();

    importer.ImportStops();
    importer.ImportRoutes();
    importer.ImportTrips();
    importer.ImportStopTimes();
    importer.ImportServiceCalendars();
    importer.ImportCalendarDates();

}


//db open with db browser for sqllite

//Configure the HTTP request pipeline.

app.UseHttpsRedirection();

//register endpoint for stops
app.MapGet("/stops", async (TransitBoardContext context) =>
{
    var stops = await context.Stops.ToListAsync();
    return stops;
});


app.MapGet("/stops/search", async (string name, TransitBoardContext context) =>
{
    var stops = await context.Stops
        .Where(s => s.Name.Contains(name))
        .ToListAsync();
    return stops;
});

app.MapGet("/stops/{stopId}/departures", async (string stopId, TransitBoardContext context, ScheduleService scheduleService) =>
{
    var departures = await context.StopTimes
        .Where(s => s.StopId.Equals(stopId))
        .Where(s => scheduleService.IsServiceActive(s.Trip.ServiceId, DateOnly.FromDateTime(DateTime.Now)))
        .Include(s => s.Trip) //get associated trip
        .ThenInclude(s => s.Route) //load further navigation property with theninclude
        .ToListAsync();



    var nextFiveDepartures = departures
    .Where(s => TimeOnly.Parse(s.DepartureTime) > TimeOnly.FromDateTime(DateTime.Now))
    .OrderBy(s => TimeSpan.Parse(s.DepartureTime))
    .Take(5)
    .Select(s=> new DepartureDto
    {
        Line = s.Trip.Route.ShortName,
        Destination = s.Trip.TripHeadsign,
        DepartureTime = s.DepartureTime
    });

    return nextFiveDepartures;
});



app.Run();

