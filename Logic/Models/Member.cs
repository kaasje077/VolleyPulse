using Logic.Enums;

namespace Logic.Models
{
    public class Member
    {
        public int id { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        private DateOnly doB { get; set; }
        public string passwordHash { get; set; }
        public Role Role { get; set; }
    }
}
