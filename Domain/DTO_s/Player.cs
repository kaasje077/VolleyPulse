using Domain.Enums;

namespace Domain.DTO_s
{
    public class Player : Member
    {
        public int PlayerID { get; set; }
        public Position Position { get; set; }
        public int number { get; set; }
    }
}
