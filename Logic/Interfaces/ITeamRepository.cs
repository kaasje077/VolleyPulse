using System;
using System.Collections.Generic;
using System.Text;
using Logic.Models;

namespace Logic.Interfaces
{
    public interface ITeamRepository
    {
        List<Team> GetAllTeams();
    }
}
