using System;
using System.Collections.Generic;
using System.Text;
using Logic.Models;

namespace Logic.Interfaces
{
    public interface IAttendanceRepository
    {
        public void MarkAttendance(Attendance attendance);
        public Attendance? GetAttendanceByPlayerAndEvent(int playerId, int eventId);
        List<Attendance> GetAttendancesByEvent(int eventId);
    }
}
