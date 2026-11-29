using CsvHelper;
using System.Globalization;
using TransitBoard.Data;
using TransitBoard.Models;

namespace TransitBoard.Services
{
    public class GtfsImporter
    {
        //transitionboard context - how should db look like
        private readonly TransitBoardContext _context;

        public GtfsImporter(TransitBoardContext context)
        {
            _context = context;
        }

        public void ImportStops()
        {
            string filePath = "GTFS/stops.txt";

            //open csv file and automatically detect headings
            using var csv = CsvReader.FromFile(filePath);

            var existingIds = _context.Stops
                .Select(s => s.Id)
                .ToHashSet();

            //reads row
            while (csv.Read())
            {
                string id = csv.GetString("stop_id");

                if (string.IsNullOrWhiteSpace(id) || existingIds.Contains(id))
                {
                    continue;
                }

                string latitudeText = csv.GetString("stop_lat");
                string longitudeText = csv.GetString("stop_lon");

                double? latitude = double.TryParse(
                    latitudeText,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out double lat) ? lat : null;

                double? longitude = double.TryParse(
                    longitudeText,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out double lon) ? lon : null;

                //create database object
                var stop = new Stop
                {
                    Id = id,
                    Name = csv.GetString("stop_name"),
                    Latitude = latitude,
                    Longitude = longitude
                };

                _context.Stops.Add(stop);
                existingIds.Add(id);
            }
            _context.SaveChanges();
        }

        public void ImportRoutes()
        {
            string filePath = "GTFS/routes.txt";
            using var csv = CsvReader.FromFile(filePath);
            var existingIds = _context.Routes
                .Select(r => r.Id)
                .ToHashSet();

            while (csv.Read())
            {
                string id = csv.GetString("route_id");

                if (string.IsNullOrWhiteSpace(id) || existingIds.Contains(id))
                {
                    continue;
                }

                string shortName = csv.GetString("route_short_name");
                string longName = csv.GetString("route_long_name");

                string routeTypeText = csv.GetString("route_type");

                int routeType = 0;
                if (int.TryParse(routeTypeText, out int rt) == false)
                {
                    continue;
                }
                routeType = rt;

                var route = new Models.Route
                {
                    Id = id,
                    ShortName = shortName,
                    LongName = longName,
                    RouteType = routeType
                };

                _context.Routes.Add(route);
                existingIds.Add(id);

            }
            _context.SaveChanges();
        }

        public void ImportTrips()
        {
            string filePath = "GTFS/trips.txt";
            using var csv = CsvReader.FromFile(filePath);
            var existingIds = _context.Trips
                .Select(t => t.Id)
                .ToHashSet();

            while (csv.Read())
            {
                string id = csv.GetString("trip_id");

                if (string.IsNullOrWhiteSpace(id) || existingIds.Contains(id))
                {
                    continue;
                }

                string routeId = csv.GetString("route_id");
                string serviceId = csv.GetString("service_id");
                string directionIdText = csv.GetString("direction_id");
                string tripHeadsign = csv.GetString("trip_headsign");

                int? directionId = int.TryParse(directionIdText, out int dir) ? dir : null;

                var trip = new Trip
                {
                    Id = id,
                    RouteId = routeId,
                    ServiceId = serviceId,
                    DirectionId = directionId,
                    TripHeadsign = tripHeadsign
                };
                _context.Trips.Add(trip);
                existingIds.Add(id);
            }
            _context.SaveChanges();
        }

        public void ImportStopTimes()
        {
            string filePath = "GTFS/stop_times.txt";
            using var csv = CsvReader.FromFile(filePath);
            var existingIds = _context.StopTimes
                .Select(t => new { t.TripId, t.StopSequence })
                .ToHashSet();

            while (csv.Read())
            {

                string tripId = csv.GetString("trip_id");
                string stopId = csv.GetString("stop_id");
                string stopSequenceText = csv.GetString("stop_sequence");
                string arrivalTime = csv.GetString("arrival_time");
                string departureTime = csv.GetString("departure_time");

                int stopSequence = 0;
                if (int.TryParse(stopSequenceText, out int seq) == false)
                {
                    continue;
                }
                stopSequence = seq;


                var id = new { TripId = tripId, StopSequence = stopSequence };

                if (string.IsNullOrWhiteSpace(tripId) ||
                    string.IsNullOrWhiteSpace(stopId) ||
                    existingIds.Contains(id))
                {
                    continue;
                }

                var stopTime = new StopTime
                {
                    TripId = tripId,
                    StopId = stopId,
                    StopSequence = stopSequence,
                    ArrivalTime = arrivalTime,
                    DepartureTime = departureTime
                };
                _context.StopTimes.Add(stopTime);
                existingIds.Add(id);
            }
            _context.SaveChanges();
        }

        public void ImportCalendarDates()
        {
            string filePath = "GTFS/calendar_dates.txt";
            using var csv = CsvReader.FromFile(filePath);
            var existingIds = _context.CalendarDates
                .Select(c => new { c.ServiceId, c.Date })
                .ToHashSet();

            while (csv.Read())
            {

                string serviceId = csv.GetString("service_id");
                string dateString = csv.GetString("date");
                string exceptionTypeString = csv.GetString("exception_type");


                int exceptionType = 0;
                if (!int.TryParse(exceptionTypeString, out int excType) ||
                    (excType != 1 && excType != 2))
                {
                    continue;
                }
                exceptionType = excType;

                if (!DateOnly.TryParseExact(
                    dateString,
                    "yyyyMMdd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateOnly date))
                {
                    continue;
                }



                var id = new { ServiceId = serviceId, Date = date };

                if (string.IsNullOrWhiteSpace(serviceId) ||
                    string.IsNullOrWhiteSpace(dateString) ||
                    existingIds.Contains(id))
                {
                    continue;
                }

                var calendarDate = new CalendarDate
                {
                    ServiceId = serviceId,
                    Date = date,
                    ExceptionType = exceptionType
                };

                _context.CalendarDates.Add(calendarDate);
                existingIds.Add(id);
            }
            _context.SaveChanges();
        }

        public void ImportServiceCalendars()
        {
            string filePath = "GTFS/calendar.txt";
            using var csv = CsvReader.FromFile(filePath);
            var existingIds = _context.ServiceCalendars
                .Select(s => s.ServiceId)
                .ToHashSet();

            while (csv.Read())
            {

                string serviceId = csv.GetString("service_id");
                string mondayString = csv.GetString("monday");
                string tuesdayString = csv.GetString("tuesday");
                string wednesdayString = csv.GetString("wednesday");
                string thursdayString = csv.GetString("thursday");
                string fridayString = csv.GetString("friday");
                string saturdayString = csv.GetString("saturday");
                string sundayString = csv.GetString("sunday");
                string startDateString = csv.GetString("start_date");
                string endDateString = csv.GetString("end_date");

                bool monday = mondayString == "1";
                bool tuesday = tuesdayString == "1";
                bool wednesday = wednesdayString == "1";
                bool thursday = thursdayString == "1";
                bool friday = fridayString == "1";
                bool saturday = saturdayString == "1";
                bool sunday = sundayString == "1";

                if (!DateOnly.TryParseExact(
                     startDateString,
                     "yyyyMMdd",
                     CultureInfo.InvariantCulture,
                     DateTimeStyles.None,
                     out DateOnly startDate
                ))
                {
                    continue;
                }


                if(!DateOnly.TryParseExact(
                    endDateString,
                    "yyyyMMdd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateOnly endDate
                ))
                {
                    continue;
                }
                

                if (string.IsNullOrWhiteSpace(serviceId) ||
                    existingIds.Contains(serviceId))
                {
                    continue;
                }

                var serviceCalendar = new ServiceCalendar
                {
                    ServiceId = serviceId,
                    Monday = monday,
                    Tuesday = tuesday,
                    Wednesday = wednesday,
                    Thursday = thursday,
                    Friday = friday,
                    Saturday = saturday,
                    Sunday = sunday,
                    StartDate = startDate,
                    EndDate = endDate
                };

                _context.ServiceCalendars.Add(serviceCalendar);
                existingIds.Add(serviceId);
            }
            _context.SaveChanges();
        }
    }


}
