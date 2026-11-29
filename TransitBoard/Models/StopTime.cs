namespace TransitBoard.Models
{
    public class StopTime
    {
        public string TripId { get; set; } = string.Empty;

        public string StopId { get; set; } = string.Empty;

        public int StopSequence { get; set; }  //Order of Stops

        public string ArrivalTime {  get; set; } = string.Empty; //values can be "25:10:00"

        public string DepartureTime {  get; set; } = string.Empty;

        public Trip Trip { get; set; } = null!;

        public Stop Stop { get; set; } = null!;

    }
}
