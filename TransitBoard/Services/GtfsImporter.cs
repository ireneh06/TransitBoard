using TransitBoard.Data;

namespace TransitBoard.Services
{
    public class GtfsImporter
    {
        private readonly TransitBoardContext _context;

        public GtfsImporter(TransitBoardContext context)
        {
            _context = context;
        }

        public void ImportStops()
        {
            string filePath = "GTFS/stops.txt";

            var lines = File.ReadAllLines(filePath);

            foreach (var line in lines.Skip(1))
            {
                Console.WriteLine(line);
            }
        }
    }
}
