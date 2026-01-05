using EventManagement.Data;
using EventManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Linq;

namespace EventManagement.Pages
{
    public class LoginModel : PageModel
    {
        private readonly AppDBContext _context;

        public LoginModel(AppDBContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string ErrorMessage { get; set; }

        public void OnGet()
        {
            HttpContext.Session.Clear(); // clear any previous session
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "Please enter both username and password.";
                return Page();
            }

            // ✅ Admin login
            var admin = _context.Admins
                .FirstOrDefault(a => a.Username == Username && a.Password == Password);

            if (admin != null)
            {
                HttpContext.Session.SetInt32("AdminId", admin.AdminId);
                HttpContext.Session.SetString("AdminUsername", admin.Username);
                return RedirectToPage("/AdminDashboard");
            }

            // ✅ User login
            var user = _context.Users
                .FirstOrDefault(u => u.Username == Username && u.Password == Password && u.Active);

            if (user != null)
            {
                HttpContext.Session.SetInt32("UserId", user.UId);
                HttpContext.Session.SetString("UserName", user.Username);
                return RedirectToPage("/Home");
            }

            ErrorMessage = "Invalid username or password.";
            return Page();
        }
    }
}
