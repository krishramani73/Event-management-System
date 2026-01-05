using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EventManagement.Data;
using EventManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Pages.Admin
{
    public class AdminContactModel : PageModel
    {
        private readonly AppDBContext _context;

        public List<Contact> Contacts { get; set; }

        public AdminContactModel(AppDBContext context)
        {
            _context = context;
        }

        public void OnGet()
        {
            Contacts = _context.Contacts
                .Include(c => c.User)
                .OrderByDescending(c => c.UpdatedAt)
                .ToList();
        }

        public IActionResult OnPostDelete(int id)
        {
            var contact = _context.Contacts.FirstOrDefault(c => c.CId == id);
            if (contact != null)
            {
                _context.Contacts.Remove(contact);
                _context.SaveChanges();
            }

            return RedirectToPage();
        }
    }
}
