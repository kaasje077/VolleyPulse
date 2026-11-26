using System;
using System.Collections.Generic;
using System.Text;
using Logic.Models;

namespace Logic.Interfaces
{
    public interface IEventRepository
    {
        void CreatePractice(Practice practice);
        List<Practice> GetAllPractices();
        Practice GetPracticeById(int eventId);

    }
}
