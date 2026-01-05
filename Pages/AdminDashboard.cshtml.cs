using Microsoft.AspNetCore.Mvc.RazorPages;
using EventManagement.Data;
using System.Linq;

namespace EventManagement.Pages
{
    public class AdminDashboardModel : PageModel
    {
        private readonly AppDBContext _context;

        public AdminDashboardModel(AppDBContext context)
        {
            _context = context;
        }

        public int TotalUsers { get; set; }
        public int TotalEvents { get; set; }
        public int TotalBookings { get; set; }
        public int PassCount { get; set; }
        public double AvgRating { get; set; }
        public int TotalFeedbacks { get; set; }

        // NEW PROPERTIES
        public decimal TotalRevenue { get; set; }
        public int CancelBookings { get; set; }
        public decimal OurRevenue { get; set; }

        public void OnGet()
        {
            // Counts
            TotalUsers = _context.Users.Count();
            TotalEvents = _context.Events.Count();
            TotalBookings = _context.EventBookings.Count();

            // Users who have pass
            PassCount = _context.EventBookings.Count(b => b.HasPass);

            // Feedback statistics
            TotalFeedbacks = _context.Feedbacks.Count();
            AvgRating = _context.Feedbacks.Any() ? _context.Feedbacks.Average(f => f.Rate) : 0;

            // Revenue (only active bookings)
            TotalRevenue = _context.EventBookings
                                   .Where(b => b.Active)
                                   .Sum(b => (decimal?)b.Total) ?? 0;

            // Cancelled bookings count
            CancelBookings = _context.EventBookings.Count(b => !b.Active);

            // Our profit (15% of active revenue)
            OurRevenue = TotalRevenue * 0.15m;
        }
    }
}
