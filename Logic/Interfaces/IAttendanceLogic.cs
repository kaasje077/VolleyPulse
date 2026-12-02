using Logic.Enums;
using Logic.Models;

namespace Logic.Interfaces
{
    public interface IAttendanceLogic
    {
        public void MarkAttendance(int playerId, int eventId, Status status);
        public Attendance GetAttendanceByPlayerAndEvent(int playerId, int eventId);
    }
}
