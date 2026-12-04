namespace Logic.Models
{
    public abstract class Event
    {
        public int id { get; private set; }
        public DateTime date { get; private set; }
        public TimeSpan startTime { get; private set; }
        public string location { get; private set; }
        public string? notes { get; private set; }
        public int CoachID { get; private set; }

        protected Event(int id, DateTime date, TimeSpan startTime,
                        string location, string? notes, int coachId)
        {
            this.id = id;
            this.date = date;
            this.startTime = startTime;
            this.location = location;
            this.notes = notes;
            this.CoachID = coachId;
        }

        public bool HasStarted()
        {
            return date.Date + startTime <= DateTime.Now;
        }

        public virtual List<string> GetErrors()
        {
            var errors = new List<string>();

            if (date.Date < DateTime.Today)
            {
                errors.Add("An event cannot be created in the past.");
            }

            return errors;
        }

        public abstract string Title { get; }

        public virtual string TimeDescription => startTime.ToString(@"hh\:mm");
    }
}
