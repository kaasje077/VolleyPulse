using Logic.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Logic.Models;
using System.Globalization; //used for ISOWeek

namespace UI.Pages.Schedule
{
    public class IndexModel : PageModel
    {
        private readonly IEventLogic _eventLogic;

        public IndexModel(IEventLogic eventLogic)
        {
            _eventLogic = eventLogic;
        }

        public List<Event> scheduledEvents { get; private set; } = new();
        public List<Competition> competitions { get; private set; } = new();

        public int currentWeek { get; set; }
        public int currentYear { get; set; }

        public IActionResult OnGet(int? week)
        {
            currentWeek = week ?? ISOWeek.GetWeekOfYear(DateTime.Today);
            currentYear = ISOWeek.GetYear(DateTime.Today);

            scheduledEvents = _eventLogic.GetAllEvents()
            .Where(p =>
            ISOWeek.GetWeekOfYear(p.date) == currentWeek &&
            ISOWeek.GetYear(p.date) == currentYear)
            .OrderBy(p => p.date)
            .ToList();

            return Page();
        }
    }
}