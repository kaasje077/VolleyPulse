using Logic.Models;
using Logic.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace UI.Pages.Teams.Member.Coach
{
    public enum EventType
    {
        Practice,
        Competition
    }

    public class CreateEventModel : PageModel
    {
        private readonly IEventLogic _eventLogic;
        private readonly IMemberLogic _memberLogic;

        public CreateEventModel(IEventLogic eventLogic, IMemberLogic memberLogic)
        {
            _eventLogic = eventLogic;
            _memberLogic = memberLogic;
        }

        [BindProperty]
        public EventType eventType { get; set; }

        // shared by every type
        [BindProperty, Required(ErrorMessage = "Date is required.")]
        public DateTime? date { get; set; }

        [BindProperty, Required(ErrorMessage = "Start time is required.")]
        public TimeSpan? startTime { get; set; }

        [BindProperty, Required(ErrorMessage = "Location is required.")]
        public string location { get; set; } = string.Empty;

        [BindProperty]
        public string? notes { get; set; }

        // practice only
        [BindProperty]
        public TimeSpan? endTime { get; set; }

        // competition only
        [BindProperty]
        public string? opponent { get; set; }

        [BindProperty]
        public TimeSpan? arrivalTime { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            ValidateTypeFields();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            int memberId = int.Parse(HttpContext.Session.GetString("MemberId")!);
            var coach = _memberLogic.GetCoachByMemberId(memberId);

            if (coach == null)
            {
                ModelState.AddModelError(string.Empty, "Your account is not registered as a coach.");
                return Page();
            }

            Event newEvent = BuildEvent(coach.CoachID);

            try
            {
                _eventLogic.CreateEvent(newEvent);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return Page();
            }

            return RedirectToPage("/Schedule/Index");
        }

        private void ValidateTypeFields()
        {
            if (eventType == EventType.Practice && endTime == null)
            {
                ModelState.AddModelError(nameof(endTime), "End time is required.");
            }

            if (eventType == EventType.Competition)
            {
                if (string.IsNullOrWhiteSpace(opponent))
                {
                    ModelState.AddModelError(nameof(opponent), "Opponent is required.");
                }

                if (arrivalTime == null)
                {
                    ModelState.AddModelError(nameof(arrivalTime), "Arrival time is required.");
                }
            }
        }

        private Event BuildEvent(int coachId)
        {
            return eventType switch
            {
                EventType.Practice => new Practice(
                    id: 0,
                    date: date!.Value,
                    startTime: startTime!.Value,
                    endTime: endTime!.Value,
                    location: location,
                    notes: notes,
                    coachId: coachId),

                EventType.Competition => new Competition(
                    id: 0,
                    date: date!.Value,
                    startTime: startTime!.Value,
                    arrivalTime: arrivalTime!.Value,
                    opponent: opponent!,
                    location: location,
                    notes: notes,
                    coachId: coachId),

                _ => throw new InvalidOperationException("Unknown event type.")
            };
        }
    }
}