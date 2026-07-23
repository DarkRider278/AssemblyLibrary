using System.Collections.Generic;

namespace OptaReader.Opta
{
    public class Team
    {
        private int _teamId;
        private string _idOrg;
        private string _name;
        private string _shortName;
        private List<Player> _players;
        private string _symid;

        public Team()
        {
            _idOrg = "";
            Players=new List<Player>();
        }

        public int TeamID
        {
            get { return _teamId; }
            set { _teamId = value; }
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public List<Player> Players
        {
            get { return _players; }
            set { _players = value; }
        }

        public string Symid
        {
            get { return _symid; }
            set { _symid = value; }
        }

        public string ShortName
        {
            get { return _shortName; }
            set { _shortName = value; }
        }

        public string IDOrg
        {
            get { return _idOrg; }
            set { _idOrg = value; }
        }
    }
}
