using Domain.DTO_s;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IEventLogic
    {
        void CreatePractice(Practice practice);
        List<Practice> GetAllPractices();
        Practice GetPracticeById(int eventId);
    }
}
