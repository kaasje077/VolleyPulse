namespace Logic.Models
{
    public class Practice : Event
    {
        public TimeSpan endTime { get; private set; }

        public Practice(int id, DateTime date, TimeSpan startTime, TimeSpan endTime,
                        string location, string? notes, int coachId)
            : base(id, date, startTime, location, notes, coachId)
        {
            this.endTime = endTime;
        }

        public override List<string> GetErrors()
        {
            var errors = base.GetErrors();

            if (endTime <= startTime)
            {
                errors.Add("End time must be after start time.");
            }

            return errors;
        }

        public override string Title => "Practice";

        public override string TimeDescription =>
            startTime.ToString(@"hh\:mm") + " - " + endTime.ToString(@"hh\:mm");
    }
}
