namespace Domain.DTO_s
{
    public class Competition : Event
    {
        public string opponent { get; private set; }
        public TimeSpan arrivalTime { get; private set; }

        public Competition(int id, DateTime date, TimeSpan startTime, TimeSpan arrivalTime,
                           string opponent, string location, string? notes, int coachId)
            : base(id, date, startTime, location, notes, coachId)
        {
            this.opponent = opponent;
            this.arrivalTime = arrivalTime;
        }
    }
}

