using System;
using System.Collections.Generic;
using System.Text;
using Logic.Models;
using Logic.Interfaces;

namespace Logic.Interfaces
{
    public interface IAttendanceLogic
    {
        public void MarkAttendance(Attendance attendance);
        public Attendance GetAttendanceByPlayerAndEvent(int playerId, int eventId);
    }
}
