using System.Collections.Generic;

namespace OptaReader.Opta
{
    public class ScorerLine
    {
        private string _name;
        private string _team;
        private int _games;
        private int _goals;

        public ScorerLine()
        {
            Name = "";
            Team = "";
            Games = Goals = 0;
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public string Team
        {
            get { return _team; }
            set { _team = value; }
        }

        public int Games
        {
            get { return _games; }
            set { _games = value; }
        }

        public int Goals
        {
            get { return _goals; }
            set { _goals = value; }
        }
    }
    
    public class Scorers
    {
        private List<ScorerLine> _scorer;

        public Scorers()
        {
            Scorer=new List<ScorerLine>();
        }

        public List<ScorerLine> Scorer
        {
            get { return _scorer; }
            set { _scorer = value; }
        }
    }
}
