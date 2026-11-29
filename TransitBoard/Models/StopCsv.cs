namespace TransitBoard.Models
{
    public class StopCsv
    {
        public string stop_id { get; set; } = string.Empty;
        public string stop_name { get; set; } = string.Empty;
        public double? stop_lat { get; set; }
        public double? stop_lon { get; set; }
    }
}