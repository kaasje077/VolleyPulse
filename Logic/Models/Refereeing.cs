namespace Logic.Models
{
    public class Refereeing : Event
    {
        public string teamToReferee { get; private set; }

        public Refereeing(int id, DateTime date, TimeSpan startTime, string teamToReferee,
                          string location, string? notes, int coachId)
            : base(id, date, startTime, location, notes, coachId)
        {
            this.teamToReferee = teamToReferee;
        }

        public override string Title => "Refereeing";
    }
}

