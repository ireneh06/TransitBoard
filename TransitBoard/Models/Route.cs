namespace TransitBoard.Models
{
    public class Route
    {
        public string Id { get; set; } = string.Empty;
        public string ShortName { get; set; } = string.Empty;
        public string LongName { get; set; } = string.Empty;
        public int RouteType { get; set; } //vehicle

        //route can have mulitple trips
        public ICollection<Trip> Trips { get; set; } = new List<Trip>();

    }
}
