namespace Logic.Models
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

        public override List<string> GetErrors()
        {
            var errors = base.GetErrors();

            if (string.IsNullOrWhiteSpace(opponent))
            {
                errors.Add("Opponent is required.");
            }

            if (arrivalTime >= startTime)
            {
                errors.Add("Arrival time must be before the start time.");
            }

            return errors;
        }

        public override string Title => "Match vs " + opponent;

        public override string TimeDescription =>
            "Arrive " + arrivalTime.ToString(@"hh\:mm") + ", start " + startTime.ToString(@"hh\:mm");
    }
}

