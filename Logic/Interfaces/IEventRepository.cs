using System;
using System.Collections.Generic;
using System.Text;
using Logic.Models;

namespace Logic.Interfaces
{
    public interface IEventRepository
    {
        void CreateEvent(Event newevent);
        List<Event> GetAllEvents();
        Event GetEventById(int eventId);

    }
}
