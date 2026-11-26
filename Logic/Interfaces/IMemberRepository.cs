using Logic.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logic.Interfaces
{
    public interface IMemberRepository
    {
        public Member AuthenticateMember(string email, string password);
        public Player GetPlayerByMemberId(int memberId);
        public Coach? GetCoachByMemberId(int memberId);
    }
}
