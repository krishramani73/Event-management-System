using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EventManagement.Models;
using EventManagement.Data;
using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;

namespace EventManagement.Pages
{
    public class HomePageModel : PageModel
    {
        private readonly AppDBContext _context;

        public HomePageModel(AppDBContext context)
        {
            _context = context;
        }

        // Bind Feedback for form submission
        [BindProperty]
        public Feedback Feedback { get; set; }

        // Get User session
        public int? UserId => HttpContext.Session.GetInt32("UserId");
        public string UserName => HttpContext.Session.GetString("UserName");
        public List<Event> Events { get; set; }

        

        public void OnGet()
        {
            // Initialize Feedback object
            Feedback = new Feedback();
            Events = _context.Events.Where(e => e.Active).Take(6).ToList();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (UserId == null)
            {
                TempData["Error"] = "You must be logged in to submit feedback.";
                return RedirectToPage("/Login");
            }

            // Validate Rate manually (since radio buttons might not bind if nothing selected)
            if (Feedback.Rate < 1 || Feedback.Rate > 5)
            {
                TempData["Error"] = "Please select a rating between 1 and 5.";
                return Page();
            }

            try
            {
                // Set auto fields
                Feedback.UId = UserId.Value;
                Feedback.CreatedBy = UserName;
                Feedback.UpdatedAt = DateTime.Now;
                Feedback.Active = true;

                // Save to DB
                _context.Feedbacks.Add(Feedback);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Thank you! Your feedback has been submitted.";
                return RedirectToPage();
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while saving feedback: " + ex.Message;
                return Page();
            }
        }
    }
}
