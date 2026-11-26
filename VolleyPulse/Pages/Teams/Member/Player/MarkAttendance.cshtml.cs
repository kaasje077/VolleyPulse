using Domain.DTO_s;
using Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Domain.Enums;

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

        public IActionResult OnPostPresent()
        {
            int memberId = int.Parse(HttpContext.Session.GetString("MemberId"));

            Domain.DTO_s.Player player = _memberLogic.GetPlayerByMemberId(memberId);

            Attendance attendance = new Attendance
            (
                0, 
                DateTime.Now, 
                Status.present, 
                player.PlayerID, 
                id
            );

            _attendanceLogic.MarkAttendance(attendance);

            return RedirectToPage("/Schedule/Details", new { id });
        }

        public IActionResult OnPostAbsent()
        {
            int memberId = int.Parse(HttpContext.Session.GetString("MemberId"));

            Domain.DTO_s.Player player = _memberLogic.GetPlayerByMemberId(memberId);

            Attendance attendance = new Attendance
            (
                0, 
                DateTime.Now, 
                Status.absent, 
                player.PlayerID, 
                id
            );

            _attendanceLogic.MarkAttendance(attendance);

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
