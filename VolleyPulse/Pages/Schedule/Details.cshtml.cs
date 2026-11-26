using Domain.Interfaces;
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

        public Domain.DTO_s.Practice Practice { get; private set; }
        public Domain.DTO_s.Attendance Attendance { get; private set; }

        public IActionResult OnGet(int id)
        {
            Practice = _eventLogic.GetPracticeById(id);

            if (Practice == null)
            {
                return NotFound();
            }

            string role = HttpContext.Session.GetString("MemberRole");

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
