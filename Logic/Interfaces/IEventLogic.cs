using Logic.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logic.Interfaces
{
    public interface IEventLogic
    {
        void CreateEvent(Event newevent);
        List<Event> GetAllEvents();
        Event? GetEventById(int eventId);
    }
}
