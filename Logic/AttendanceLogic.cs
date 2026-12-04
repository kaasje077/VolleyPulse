using Logic.Enums;
using Logic.Interfaces;
using Logic.Models;

namespace Logic
{
    public class AttendanceLogic : IAttendanceLogic
    {
        private readonly IAttendanceRepository _attendanceRepo;
        private readonly IEventLogic _eventLogic;

        public AttendanceLogic(IAttendanceRepository attendanceRepo, IEventLogic eventLogic)
        {
            _attendanceRepo = attendanceRepo;
            _eventLogic = eventLogic;
        }

        public void MarkAttendance(int playerId, int eventId, Status status)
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

            if (_attendanceRepo.GetAttendanceByPlayerAndEvent(playerId, eventId) != null)
            {
                throw new InvalidOperationException("You have already marked your attendance for this event.");
            }

            var attendance = new Attendance(0, DateTime.Now, status, playerId, eventId);
            _attendanceRepo.MarkAttendance(attendance);
        }

        public Attendance GetAttendanceByPlayerAndEvent(int playerId, int eventId)
        {
            return _attendanceRepo.GetAttendanceByPlayerAndEvent(playerId, eventId);
        }
    }
}
