using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EventManagement.Data;
using EventManagement.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EventManagement.Pages
{
    public class AdminPassesModel : PageModel
    {
        private readonly AppDBContext _context;

        public AdminPassesModel(AppDBContext context)
        {
            _context = context;
        }

        public List<PassUserViewModel> PassUsers { get; set; } = new();

        public async Task OnGetAsync()
        {
            // fetch users who have pass
            PassUsers = await _context.Users
                .Where(u => u.HasPass == true)
                .Select(u => new PassUserViewModel
                {
                    UId = u.UId,
                    Username = u.Username,
                    Email = u.Email,
                    BuyDate = u.UpdatedAt, // assuming UpdatedAt = Buy Date
                    ExpiryDate = u.UpdatedAt.AddYears(1) // example: pass valid for 1 year
                })
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToPage();
            }

            // instead of delete -> update pass to false
            user.HasPass = false;
            user.UpdatedAt = DateTime.Now;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Pass revoked for user {user.Username}.";
            return RedirectToPage();
        }
    }

    // ViewModel for displaying passes
    public class PassUserViewModel
    {
        public int UId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public DateTime BuyDate { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}
