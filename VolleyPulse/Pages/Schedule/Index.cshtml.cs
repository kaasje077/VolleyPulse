using Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Domain.DTO_s;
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

        public List<Practice> practices { get; private set; } = new();
        public List<Competition> competitions { get; private set; } = new();

        public int currentWeek { get; set; }
        public int currentYear { get; set; }

        public IActionResult OnGet(int? week)
        {
            currentWeek = week ?? ISOWeek.GetWeekOfYear(DateTime.Today);
            currentYear = ISOWeek.GetYear(DateTime.Today);

            practices = _eventLogic.GetAllPractices()
            .Where(p =>
            ISOWeek.GetWeekOfYear(p.date) == currentWeek &&
            ISOWeek.GetYear(p.date) == currentYear)
            .OrderBy(p => p.date)
            .ToList();

            return Page();
        }
    }
}