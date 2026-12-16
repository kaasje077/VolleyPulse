using Logic.Enums;
using Logic.Models;

namespace Logic.Interfaces
{
    public interface IAttendanceLogic
    {
        public void MarkAttendance(Player player, int eventId, Status status);
        public Attendance? GetAttendanceByPlayerAndEvent(int playerId, int eventId);
        List<Attendance> GetAttendancesByEvent(int eventId);
    }
}
