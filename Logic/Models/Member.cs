using Logic.Enums;

namespace Logic.Models
{
    public class Member
    {
        public int id { get; private set; }
        public string name { get; private set; }
        public string email { get; private set; }
        public DateOnly doB { get; private set; }
        public Role Role { get; private set; }

        public Member(int id, string name, string email, DateOnly doB, Role role)
        {
            this.id = id;
            this.name = name;
            this.email = email;
            this.doB = doB;
            this.Role = role;
        }
    }
}
