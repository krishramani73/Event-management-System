using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EventManagement.Data;
using EventManagement.Models;

namespace EventManagement.Pages
{
    public class ContactModel : PageModel
    {
        private readonly AppDBContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        [BindProperty]
        public string Msg { get; set; }

        public ContactModel(AppDBContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public IActionResult OnPost()
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetInt32("UserId");
            var userName = _httpContextAccessor.HttpContext?.Session.GetString("UserName");

            if (userId == null)
            {
                ModelState.AddModelError("", "You must be logged in to send a message.");
                return Page();
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var contact = new Contact
            {
                UId = userId.Value,
                Msg = Msg,
                CreatedBy = userName ?? "Unknown",
                UpdatedAt = DateTime.Now,
                Active = true
            };

            _context.Contacts.Add(contact);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Your message has been sent successfully!";
            return RedirectToPage("/Contact");
        }
    }
}
