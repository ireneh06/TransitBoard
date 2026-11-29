using TransitBoard.Data;

namespace TransitBoard.Services
{
    public class ScheduleService
    {
        private readonly TransitBoardContext _context;
        public ScheduleService(TransitBoardContext context)
        {
            _context = context;
        }
        public bool IsServiceActive(string serviceId, DateOnly date)
        {
            var calendarDate = _context.CalendarDates.FirstOrDefault(c => c.Date == date && c.ServiceId == serviceId);

            if (calendarDate != null)
            {
                return calendarDate.ExceptionType == 1;
            }

            var calendar = _context.ServiceCalendars.FirstOrDefault(c => c.ServiceId == serviceId && c.StartDate <= date && c.EndDate >= date);
            if (calendar != null)
            {
                return date.DayOfWeek switch
                {
                    DayOfWeek.Monday => calendar.Monday,
                    DayOfWeek.Tuesday => calendar.Tuesday,
                    DayOfWeek.Wednesday => calendar.Wednesday,
                    DayOfWeek.Thursday => calendar.Thursday,
                    DayOfWeek.Friday => calendar.Friday,
                    DayOfWeek.Saturday => calendar.Saturday,
                    DayOfWeek.Sunday => calendar.Sunday,
                    _ => false
                };
            }

            return false;
        }

        public DateTime ConvertGtfsTime(DateOnly serviceDate, string gtfsTime)
        {
            TimeSpan time = TimeSpan.Parse(gtfsTime);

            return serviceDate.ToDateTime(TimeOnly.MinValue).Add(time);
        }
    }
}
