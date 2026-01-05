using EventManagement.Data;
using EventManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EventManagement.Pages
{
    public class AdminUserModel : PageModel
    {
        private readonly AppDBContext _context;

        public AdminUserModel(AppDBContext context)
        {
            _context = context;
        }

        [BindProperty]
        public User User { get; set; } = new User();

        public IList<User> UserList { get; set; } = new List<User>();

        public async Task OnGetAsync(int? id)
        {
            if (id.HasValue)
            {
                User = await _context.Users.FindAsync(id.Value) ?? new User();
            }

            UserList = await _context.Users.OrderBy(u => u.UId).ToListAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                UserList = await _context.Users.OrderBy(u => u.UId).ToListAsync();
                return Page();
            }

            if (User.UId == 0)
            {
                User.UpdatedAt = DateTime.Now;
                _context.Users.Add(User);
            }
            else
            {
                var userToUpdate = await _context.Users.FindAsync(User.UId);
                if (userToUpdate == null) return NotFound();

                userToUpdate.Username = User.Username;
                userToUpdate.Email = User.Email;
                userToUpdate.MobileNumber = User.MobileNumber;
                userToUpdate.Address = User.Address;
                userToUpdate.City = User.City;
                userToUpdate.State = User.State;
                userToUpdate.ZipNumber = User.ZipNumber;
                userToUpdate.UpdatedAt = DateTime.Now;

                if (!string.IsNullOrWhiteSpace(User.Password))
                {
                    userToUpdate.Password = User.Password; //  replace with hashing
                }

                _context.Update(userToUpdate);
            }

            await _context.SaveChangesAsync();
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var userToDelete = await _context.Users.FindAsync(id);
            if (userToDelete != null)
            {
                _context.Users.Remove(userToDelete);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage(new { id = (int?)null });
        }
    }
}
