using System;
using System.Collections.Generic;
using System.Text;
using Logic.Models;

namespace Logic.Interfaces
{
    public interface IMemberLogic
    {
        public Member AuthenticateMember(string email, string password);
        public Player GetPlayerByMemberId(int memberId);
        public Coach? GetCoachByMemberId(int memberId);
    }
}
