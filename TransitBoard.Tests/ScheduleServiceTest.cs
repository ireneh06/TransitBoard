using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TransitBoard.Data;
using TransitBoard.Models;
using TransitBoard.Services;

namespace TransitBoard.Tests
{
    public class ScheduleServiceTest
    {

        [Fact]
        public void IsServiceActive_ReturnsTrue_WhenServiceRunsOnMonday()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<TransitBoardContext>()
                .UseSqlite("Data Source=:memory:")
                .Options;

            using var context = new TransitBoardContext(options);
            context.Database.OpenConnection();
            context.Database.EnsureCreated();

            context.ServiceCalendars.Add(new ServiceCalendar
            {
                ServiceId = "TEST",
                Monday = true,
                Tuesday = false,
                Wednesday = false,
                Thursday = false,
                Friday = false,
                Saturday = false,
                Sunday = false,
                StartDate = new DateOnly(2026, 12, 1),
                EndDate = new DateOnly(2026, 12, 31)
            });

            context.SaveChanges();

            var service = new ScheduleService(context);

            // Act
            bool result = service.IsServiceActive(
                "TEST",
                new DateOnly(2026, 12, 7)
            );

            // Assert
            Assert.True(result);
        }
    }
}
