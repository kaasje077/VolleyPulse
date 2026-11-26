using Domain.Enums;

namespace Domain.DTO_s
{
    public class Attendance
    {
        public int id { get; private set; }
        public DateTime timeStamp { get; private set; }
        public Status Status { get; private set; }
        public int PlayerID { get; private set; }
        public int EventID { get; private set; }

        public Attendance(int id, DateTime timeStamp, Status status, int playerId, int eventId)
        {
            this.id = id;
            this.timeStamp = timeStamp;
            this.Status = status;
            this.PlayerID = playerId;
            this.EventID = eventId;
        }
    }
}

