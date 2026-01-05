using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EventManagement.Data;
using EventManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Pages.Admin
{
    public class AdminFeedbackModel : PageModel
    {
        private readonly AppDBContext _context;

        public AdminFeedbackModel(AppDBContext context)
        {
            _context = context;
        }

        public List<Feedback> Feedbacks { get; set; }

        public void OnGet()
        {
            //  Load feedback with related User
            Feedbacks = _context.Feedbacks
                .Include(f => f.User)
                .OrderByDescending(f => f.UpdatedAt)
                .ToList();
        }

        public IActionResult OnPostDelete(int id)
        {
            var feedback = _context.Feedbacks.Find(id);
            if (feedback != null)
            {
                _context.Feedbacks.Remove(feedback);
                _context.SaveChanges();
            }
            return RedirectToPage();
        }
    }
}
