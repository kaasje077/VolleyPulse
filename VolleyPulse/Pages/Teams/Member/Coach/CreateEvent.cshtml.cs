using Domain.DTO_s;
using Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace UI.Pages.Teams.Member.Coach
{
    public class CreatePracticeModel : PageModel
    {
        private readonly IEventLogic _eventLogic;
        private readonly IMemberLogic _memberLogic;

        public CreatePracticeModel(IEventLogic eventLogic, IMemberLogic memberLogic)
        {
            _eventLogic = eventLogic;
            _memberLogic = memberLogic;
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

            int memberId = int.Parse(HttpContext.Session.GetString("MemberId")!);
            Domain.DTO_s.Coach? coach = _memberLogic.GetCoachByMemberId(memberId);

            if (coach == null)
            {
                ModelState.AddModelError(string.Empty, "Your account is not registered as a coach.");
                return Page();
            }

            var practice = new Practice(
                id: 0,
                date: date!.Value,
                startTime: startTime!.Value,
                endTime: endTime!.Value,
                location: location,
                notes: notes,
                coachId: coach.CoachID);

            try
            {
                _eventLogic.CreatePractice(practice);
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
