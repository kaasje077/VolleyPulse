using Logic.Enums;
using Logic.Interfaces;
using Logic.Models;

namespace Logic
{
    public class AttendanceLogic : IAttendanceLogic
    {
        private readonly IAttendanceRepository _attendanceRepo;
        private readonly IEventLogic _eventLogic;
        private Player player;

        public AttendanceLogic(IAttendanceRepository attendanceRepo, IEventLogic eventLogic)
        {
            _attendanceRepo = attendanceRepo;
            _eventLogic = eventLogic;
        }

        public void MarkAttendance(Player player, int eventId, Status status)
        {
            Event? scheduledEvent = _eventLogic.GetEventById(eventId);

            if (scheduledEvent == null)
            {
                throw new InvalidOperationException("This event does not exist.");
            }

            if (scheduledEvent.HasStarted())
            {
                throw new InvalidOperationException("Attendance can no longer be changed for this event.");
            }

            if (_attendanceRepo.GetAttendanceByPlayerAndEvent(player.PlayerID, eventId) != null)
            {
                throw new InvalidOperationException("You have already marked your attendance for this event.");
            }

            var attendance = new Attendance(0, DateTime.Now, status, player, eventId);
            _attendanceRepo.MarkAttendance(attendance);
        }

        public Attendance? GetAttendanceByPlayerAndEvent(int playerId, int eventId)
        {
            return _attendanceRepo.GetAttendanceByPlayerAndEvent(playerId, eventId);
        }

        public List<Attendance> GetAttendancesByEvent(int eventId)
        {
            return _attendanceRepo.GetAttendancesByEvent(eventId);
        }
    }
}
