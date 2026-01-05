using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EventManagement.Data;
using EventManagement.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventManagement.Pages
{
    public class EventsModel : PageModel
    {
        private readonly AppDBContext _context;

        public EventsModel(AppDBContext context)
        {
            _context = context;
        }

        public List<Event> Events { get; set; }

        public async Task OnGetAsync()
        {
            Events = await _context.Events
                .Where(e => e.Active == true)
                .OrderBy(e => e.EventDate)
                .ToListAsync();
        }
    }
}
