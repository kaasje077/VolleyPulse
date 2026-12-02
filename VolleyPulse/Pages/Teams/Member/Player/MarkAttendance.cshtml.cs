using Logic.Models;
using Logic.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Logic.Enums;

namespace UI.Pages.Teams.Member.Player
{
    public class MarkAttendanceModel : PageModel
    {
        private readonly IAttendanceLogic _attendanceLogic;
        private readonly IEventLogic _eventLogic;
        private readonly IMemberLogic _memberLogic;

        public MarkAttendanceModel(IAttendanceLogic attendanceLogic, IEventLogic eventLogic, IMemberLogic memberLogic)
        {
            _attendanceLogic = attendanceLogic;
            _eventLogic = eventLogic;
            _memberLogic = memberLogic;
        }

        public Practice practice { get; private set; }
        public Event Event { get; private set; }
        public Attendance Attendance { get; private set; }


        [BindProperty(SupportsGet = true)]
        public int id { get; set; }

        public IActionResult OnPostPresent() => Mark(Status.present);
        public IActionResult OnPostAbsent() => Mark(Status.absent);

        public IActionResult Mark(Status status)
        {
            int memberId = int.Parse(HttpContext.Session.GetString("MemberId"));
            var player = _memberLogic.GetPlayerByMemberId(memberId);

            if (player == null)
            {
                return RedirectToPage("/Schedule/Index");
            }
            try
            {
                _attendanceLogic.MarkAttendance(player.PlayerID, id, status);
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToPage("/Schedule/Details", new { id });
        }

        public IActionResult OnGet(int id)
        {
            practice = _eventLogic.GetPracticeById(id);

            int memberId = int.Parse(HttpContext.Session.GetString("MemberId"));

            var player = _memberLogic.GetPlayerByMemberId(memberId);

            Attendance = _attendanceLogic.GetAttendanceByPlayerAndEvent(
                player.PlayerID,
                id);

            return Page();
        }
    }
}
