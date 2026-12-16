
using Logic.Interfaces;
using Logic.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace UI.Pages.Schedule
{
    public class DetailsModel : PageModel
    {
        private readonly IEventLogic _eventLogic;
        private readonly IMemberLogic _memberLogic;
        private readonly IAttendanceLogic _attendanceLogic;

        public DetailsModel(IEventLogic eventLogic, IMemberLogic memberLogic, IAttendanceLogic attendanceLogic)
        {
            _eventLogic = eventLogic;
            _memberLogic = memberLogic;
            _attendanceLogic = attendanceLogic;
        }

        public Logic.Models.Event? scheduledEvent { get; private set; }
        public Logic.Models.Attendance Attendance { get; private set; }
        public List<Attendance> eventAttendances { get; set; } = new();

        public IActionResult OnGet(int id)
        {
            scheduledEvent = _eventLogic.GetEventById(id);

            if (scheduledEvent == null)
            {
                return NotFound();
            }

            string role = HttpContext.Session.GetString("MemberRole");

            if (role == "Coach")
            {
                eventAttendances = _attendanceLogic.GetAttendancesByEvent(id);
            }

            if (role != "Coach")
            {
                int memberId = int.Parse(HttpContext.Session.GetString("MemberId"));

                var player = _memberLogic.GetPlayerByMemberId(memberId);

                if (player != null)
                {
                    Attendance = _attendanceLogic.GetAttendanceByPlayerAndEvent(
                        player.PlayerID,
                        id);
                }
            }



            return Page();
        }
    }
}
