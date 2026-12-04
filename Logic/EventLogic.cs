using Logic.Models;
using Logic.Interfaces;


namespace Logic
{
    public class EventLogic : IEventLogic
    {
        private readonly IEventRepository _repo;

        public EventLogic(IEventRepository repo)
        {
            _repo = repo;
        }

        public void CreateEvent(Event newEvent)
        {
            var errors = newEvent.GetErrors();

            if (errors.Count > 0)
            {
                throw new Exception(string.Join(" ", errors));
            }

            _repo.CreateEvent(newEvent);
        }

        public List<Event> GetAllEvents()
        {
            return _repo.GetAllEvents();
        }

        public Event? GetEventById(int eventId)
        {
            return _repo.GetEventById(eventId);
        }


    }
}
