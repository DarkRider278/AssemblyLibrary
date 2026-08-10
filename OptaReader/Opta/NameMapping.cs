using System.Collections.Generic;

namespace OptaReader.Opta
{
    public class NameMapping
    {
        public class Mapping
        {
            public Mapping()
            { }

            public Mapping(string id, string newname)
            {
                _id = id;
                _newName = newname;
            }
            private string _id;
            private string _newName;

            public string ID
            {
                get { return _id; }
                set { _id = value; }
            }

            public string NewName
            {
                get { return _newName; }
                set { _newName = value; }
            }
        }

        private List<Mapping> _teamMapping;
        private List<Mapping> _competitionMapping;

        public List<Mapping> TeamMapping
        {
            get { return _teamMapping; }
            set { _teamMapping = value; }
        }

        public List<Mapping> CompetitionMapping
        {
            get { return _competitionMapping; }
            set { _competitionMapping = value; }
        }

        public NameMapping()
        {
            _teamMapping = new List<Mapping>();
            _competitionMapping = new List<Mapping>();
        }
    }
}
