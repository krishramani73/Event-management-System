using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EventManagement.Data;
using EventManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Pages
{
    public class ProfileModel : PageModel
    {
        private readonly AppDBContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ProfileModel(AppDBContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public User CurrentUser { get; set; }
        public List<EventBooking> MyBookings { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetInt32("UserId");
            if (userId == null) return RedirectToPage("/Login");

            CurrentUser = await _context.Users.FirstOrDefaultAsync(u => u.UId == userId);
            if (CurrentUser == null) return RedirectToPage("/Login");

            MyBookings = await _context.EventBookings
                .Include(b => b.Event)
                .Where(b => b.UId == userId && b.Active)
                .ToListAsync();

            return Page();
        }

        //  Buy Pass
        public async Task<IActionResult> OnPostBuyPassAsync()
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetInt32("UserId");
            if (userId == null) return RedirectToPage("/Login");

            var user = await _context.Users.FindAsync(userId);
            if (user != null && !user.HasPass)
            {
                user.HasPass = true;
                user.UpdatedAt = DateTime.Now;
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }

        //  Cancel Booking
        public async Task<IActionResult> OnPostCancelBookingAsync(int bookingId)
        {
            var booking = await _context.EventBookings.FindAsync(bookingId);
            if (booking != null)
            {
                booking.Active = false;
                booking.UpdatedAt = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}
