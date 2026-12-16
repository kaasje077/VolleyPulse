using Logic.Enums;

namespace Logic.Models
{
    public class Attendance
    {
        public int id { get; private set; }
        public DateTime timeStamp { get; private set; }
        public Status Status { get; private set; }
        public Player Player { get; private set; }
        public int EventID { get; private set; }

        public Attendance(int id, DateTime timeStamp, Status status, Player player, int eventId)
        {
            this.id = id;
            this.timeStamp = timeStamp;
            this.Status = status;
            this.Player = player;
            this.EventID = eventId;
        }
    }
}