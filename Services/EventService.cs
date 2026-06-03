using EventEase.Models;

namespace EventEase.Services
{
    public class EventService
    {
        public List<Event> Events { get; } = new()
        {
            new Event
            {
                Id = 1,
                EventName = "India Tech Summit 2026",
                EventDate = new DateTime(2026, 7, 15),
                Location = "Bengaluru",
                Description = "India's premier technology conference.",
                AttendanceCount = 120
            },

            new Event
            {
                Id = 2,
                EventName = "Startup India Conference",
                EventDate = new DateTime(2026, 8, 10),
                Location = "Mumbai",
                Description = "Connecting founders and investors.",
                AttendanceCount = 95
            },

            new Event
            {
                Id = 3,
                EventName = "Digital Gujarat Innovation Expo",
                EventDate = new DateTime(2026, 9, 5),
                Location = "Ahmedabad",
                Description = "Showcasing innovation across Gujarat.",
                AttendanceCount = 80
            },

            new Event
            {
                Id = 4,
                EventName = "AI & Data Science Summit",
                EventDate = new DateTime(2026, 10, 20),
                Location = "Hyderabad",
                Description = "Exploring the future of AI and analytics.",
                AttendanceCount = 150
            }
        };
    }
}