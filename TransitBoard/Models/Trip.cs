namespace TransitBoard.Models
{
    public class Trip
    {
        public string Id { get; set; } = string.Empty;
        public string RouteId { get; set; } = string.Empty;

        public string ServiceId { get; set; } = string.Empty; //Timetable calendar

        public int? DirectionId { get; set; }

        public string TripHeadsign { get; set; } = string.Empty;

        //every trip has a route
        public Route Route { get; set; } = null!;

        public ICollection<StopTime> StopTimes { get; set; } = new List<StopTime>();
    }
}
