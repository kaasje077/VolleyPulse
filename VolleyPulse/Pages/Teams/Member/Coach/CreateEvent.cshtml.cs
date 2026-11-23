using Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace UI.Pages.Teams.Member.Coach
{
    public class CreatePracticeModel : PageModel
    {
        private readonly IEventLogic _eventLogic;

        public CreatePracticeModel(IEventLogic eventLogic)
        {
            _eventLogic = eventLogic;
        }

        [BindProperty, Required(ErrorMessage = "Date is required.")]
        public DateTime? date { get; set; }

        [BindProperty, Required(ErrorMessage = "Start time is required.")]
        public TimeSpan? startTime { get; set; }

        [BindProperty, Required(ErrorMessage = "End time is required.")]
        public TimeSpan? endTime { get; set; }

        [BindProperty, Required(ErrorMessage = "Location is required.")]
        public string location { get; set; } = string.Empty;

        [BindProperty]
        public string? notes { get; set; }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var NewEvent = new Domain.DTO_s.Event
            {
                date = date!.Value,
                startTime = startTime!.Value,
                location = location,
                notes = notes,
                CoachID = int.Parse(HttpContext.Session.GetString("MemberId")!)
            };

            try
            {
                _eventLogic.CreatePractice(NewEvent, endTime!.Value);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return Page();
            }

            return RedirectToPage("/Schedule/Index");
        }
    }
}
