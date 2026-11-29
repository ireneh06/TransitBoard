namespace TransitBoard.Models;

public class CalendarDate
{
    public string ServiceId { get; set; } = string.Empty;
    public DateOnly Date { get; set; }

    // ExceptionType 1: additional Trip, 2: cancelled Trip
    public int ExceptionType { get; set; }
}
