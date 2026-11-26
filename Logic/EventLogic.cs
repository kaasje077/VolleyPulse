using Domain.DTO_s;
using Domain.Interfaces;


namespace Logic
{
    public class EventLogic : IEventLogic
    {
        private readonly IEventRepository _repo;

        public EventLogic(IEventRepository repo)
        {
            _repo = repo;
        }

        public void CreatePractice(Practice practice)
        {
            var errors = practice.GetErrors();

            if (errors.Count > 0)
            {
                throw new Exception(string.Join(" ", errors));
            }

            _repo.CreatePractice(practice);
        }

        public List<Practice> GetAllPractices()
        {
            return _repo.GetAllPractices();
        }

        public Practice GetPracticeById(int eventId)
        {
            return _repo.GetPracticeById(eventId);
        }
    }
}
