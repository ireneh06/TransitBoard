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


builder.Services.AddScoped<GtfsImporter>();
builder.Services.AddScoped<ScheduleService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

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
        .Where(s => s.StopId == stopId)
        .Include(s => s.Trip) //get associated trip
        .ThenInclude(s => s.Route) //load further navigation property with theninclude
        .ToListAsync();


    Console.WriteLine($"StopTimes gefunden: {departures.Count}");

    var now = DateTime.Now;
    //var now = new DateTime(2027, 1, 10, 16, 0, 0);
    var today = DateOnly.FromDateTime(now);

    var serviceDates = new[]
    {
        today,
        today.AddDays(-1)
    };

    var nextFiveDepartures = departures
        .SelectMany(st => serviceDates.Select(serviceDate => new
        {
            StopTime = st,
            ServiceDate = serviceDate,
            DepartureDateTime = scheduleService.ConvertGtfsTime(
                serviceDate,
                st.DepartureTime
            )
        }))
        .Where(x => scheduleService.IsServiceActive(
            x.StopTime.Trip.ServiceId,
            x.ServiceDate
        ))
        .Where(x => x.DepartureDateTime > now)
        .OrderBy(x => x.DepartureDateTime)
        .Take(5)
        .Select(x => new DepartureDto
        {
            Line = x.StopTime.Trip.Route.ShortName,
            Destination = x.StopTime.Trip.TripHeadsign,
            DepartureTime = x.DepartureDateTime.ToString("HH:mm")
        })
    .ToList();

    Console.WriteLine($"Gefundene Abfahrten: {nextFiveDepartures.Count}");


    return nextFiveDepartures;

});



app.Run();

