using Logic.Enums;

namespace Logic.Models
{
    public class Player : Member
    {
        public int PlayerID { get; private set; }
        public Position Position { get; private set; }
        public int number { get; private set; }

        public Player(int id, string name, string email, DateOnly doB,
                      int playerId, Position position, int number)
            : base(id, name, email, doB, Role.Player)
        {
            this.PlayerID = playerId;
            this.Position = position;
            this.number = number;
        }
    }
}
