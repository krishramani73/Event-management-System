using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EventManagement.Data;
using EventManagement.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventManagement.Pages
{
    public class AdminEventBookingModel : PageModel
    {
        private readonly AppDBContext _context;

        public AdminEventBookingModel(AppDBContext context)
        {
            _context = context;
        }

        public List<EventBooking> Bookings { get; set; }

        public async Task OnGetAsync()
        {
            // Load bookings with related Event + User data
            Bookings = await _context.EventBookings
                .Include(b => b.Event)
                .Include(b => b.User)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var booking = await _context.EventBookings.FindAsync(id);
            if (booking == null)
            {
                TempData["Error"] = "Booking not found.";
                return RedirectToPage();
            }

            // Instead of deleting, mark as inactive
            booking.Active = false;
            booking.UpdatedAt = DateTime.Now;

            _context.EventBookings.Update(booking);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Booking #{id} has been cancelled.";
            return RedirectToPage();
        }

    }
}
