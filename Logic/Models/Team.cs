namespace Logic.Models
{
    public class Team
    {
        public int id { get; private set; }
        public string name { get; private set; }
        public string level { get; private set; }

        public Team(int id, string name, string level)
        {
            this.id = id;
            this.name = name;
            this.level = level;
        }
    }
}
