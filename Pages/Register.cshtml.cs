using EventManagement.Data;
using EventManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EventManagement.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly AppDBContext _context;

        public RegisterModel(AppDBContext context)
        {
            _context = context;
        }

        [BindProperty]
        public User Input { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page(); // redisplay errors
            }

            // check if email already exists
            var exists = _context.Users.Any(u => u.Email == Input.Email);
            if (exists)
            {
                ModelState.AddModelError(string.Empty, "Email already registered.");
                return Page();
            }

            // hash password (for now storing plain text, but better to hash)
            Input.UpdatedAt = DateTime.Now;
            _context.Users.Add(Input);
            await _context.SaveChangesAsync();

            // redirect to login after successful signup
            return RedirectToPage("/Login");
        }
    }
}
