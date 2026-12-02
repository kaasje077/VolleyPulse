using Logic.Enums;

namespace Logic.Models
{
    public class Coach : Member
    {
        public int CoachID { get; private set; }
        public string? contactNumber { get; private set; }

        public Coach(int id, string name, string email,
                     DateOnly doB, int coachId, string? contactNumber)
            : base(id, name, email, doB, Role.Coach)
        {
            this.CoachID = coachId;
            this.contactNumber = contactNumber;
        }
    }
}

