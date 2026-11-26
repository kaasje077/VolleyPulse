using Logic.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logic.Interfaces
{
    public interface IEventLogic
    {
        void CreatePractice(Practice practice);
        List<Practice> GetAllPractices();
        Practice GetPracticeById(int eventId);
    }
}
