using EventManagement.Data;
using EventManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Pages.Admin
{
    public class AdminEventModel : PageModel
    {
        private readonly AppDBContext _context;

        public AdminEventModel(AppDBContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Event EventData { get; set; }

        public List<Event> Events { get; set; }

        // This property is used in Razor Page to determine add/edit mode
        public bool IsEditMode { get; set; } = false;

        public async Task OnGetAsync(int? id)
        {
            Events = await _context.Events.ToListAsync();

            if (id != null)
            {
                EventData = await _context.Events.FindAsync(id);
                if (EventData != null)
                {
                    IsEditMode = true;
                }
            }
        }

        // Add new event
        public async Task<IActionResult> OnPostAddAsync()
        {
            if (!ModelState.IsValid)
            {
                Events = await _context.Events.ToListAsync();
                return Page();
            }

            _context.Events.Add(EventData);
            await _context.SaveChangesAsync();
            return RedirectToPage(); // Refresh page
        }

        // Update existing event
        public async Task<IActionResult> OnPostUpdateAsync()
        {
            if (!ModelState.IsValid)
            {
                Events = await _context.Events.ToListAsync();
                IsEditMode = true;
                return Page();
            }

            var eventFromDb = await _context.Events.FindAsync(EventData.EId);
            if (eventFromDb == null)
                return NotFound();

            // Update fields
            eventFromDb.EventName = EventData.EventName;
            eventFromDb.EventPlace = EventData.EventPlace;
            eventFromDb.EventType = EventData.EventType;
            eventFromDb.EventDate = EventData.EventDate;
            eventFromDb.EventTime = EventData.EventTime;
            eventFromDb.EventMainHost = EventData.EventMainHost;
            eventFromDb.Tier1People = EventData.Tier1People;
            eventFromDb.Tier1Price = EventData.Tier1Price;
            eventFromDb.Tier2People = EventData.Tier2People;
            eventFromDb.Tier2Price = EventData.Tier2Price;
            eventFromDb.Tier3People = EventData.Tier3People;
            eventFromDb.Tier3Price = EventData.Tier3Price;
            eventFromDb.Tier4People = EventData.Tier4People;
            eventFromDb.Tier4Price = EventData.Tier4Price;
            eventFromDb.Tier5People = EventData.Tier5People;
            eventFromDb.Tier5Price = EventData.Tier5Price;

            await _context.SaveChangesAsync();
            return RedirectToPage();
        }

        // Delete event
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var eventFromDb = await _context.Events.FindAsync(id);
            if (eventFromDb != null)
            {
                _context.Events.Remove(eventFromDb);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}
