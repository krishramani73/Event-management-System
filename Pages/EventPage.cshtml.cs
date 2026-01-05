using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EventManagement.Data;
using EventManagement.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace EventManagement.Pages
{
    public class EventPageModel : PageModel
    {
        private readonly AppDBContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public EventPageModel(AppDBContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        [BindProperty]
        public Event Event { get; set; }

        [BindProperty]
        public int Tier { get; set; }

        [BindProperty]
        public int Quantity { get; set; } = 1;

        public bool UserHasPass { get; set; } = false;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Event = await _context.Events.FindAsync(id);
            if (Event == null)
            {
                return NotFound();
            }

            var userId = _httpContextAccessor.HttpContext?.Session.GetInt32("UserId");
            if (userId != null)
            {
                var user = await _context.Users.FindAsync(userId.Value);
                if (user != null)
                {
                    UserHasPass = user.HasPass;
                }
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetInt32("UserId");

            if (userId == null)
            {
                TempData["Error"] = "You must be logged in to book tickets.";
                return RedirectToPage("/Login");
            }

            Event = await _context.Events.FindAsync(id);
            if (Event == null)
            {
                TempData["Error"] = "Event not found.";
                return RedirectToPage("/Events");
            }

            var user = await _context.Users.FindAsync(userId.Value);
            bool hasPass = user?.HasPass ?? false;

            decimal price = Tier switch
            {
                1 => Event.Tier1Price,
                2 => Event.Tier2Price,
                3 => Event.Tier3Price,
                4 => Event.Tier4Price,
                5 => Event.Tier5Price,
                _ => 0
            };

            if (hasPass)
            {
                price *= 0.8m; // 20% off
            }

            var booking = new EventBooking
            {
                EId = Event.EId,
                UId = userId.Value,
                TierSelected = "Tier " + Tier,
                Pay = price,
                Quantity = Quantity,
                CreatedBy = "System",
                HasPass = hasPass
            };

            _context.EventBookings.Add(booking);
            await _context.SaveChangesAsync();

            // Show success message with discount info
            string discountMsg = hasPass ? " (20% Pass Discount Applied)" : "";
            TempData["Success"] = $"Successfully booked {Quantity} ticket(s) for {Event.EventName}. " +
                                  $"Total: ₹{(price * Quantity):F2}{discountMsg}";

            return RedirectToPage(new { id = Event.EId });
        }
    }
}
