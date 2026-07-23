using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Xml;
using OptaReader.Opta;
using OptaReader.Events;

namespace OptaReader
{
    public partial class COptaReader
    {
        private int _teamhomeid;
        private readonly List<EventMain> _eventlist;
        private readonly List<EventMain> _tempeventlist;
        private readonly List<Player> _teamhomeplayer;
        private readonly List<Player> _teamawayplayer;

        private bool _firstrefresh = true;

        private string _currentfileF24;

        private int _goalhome;
        private int _goalaway;

        private readonly List<Game> _games; 

        private readonly List<Team> _teams;
        private readonly List<MatchResult> _scores;

        private readonly List<TeamStandings> _standings;

        private readonly List<string> _eventfromgames;

        private readonly List<Possession> _statpossession; 

        private int _competitionId = 22;
        private int _seasonId = 2013;
        private string _competitionName = "";
        private string _competitionCode = "";

        private string _datapath;

        //private string _gamepath;
        private string _gamefilter;
        private int _matchdayfilter;
        private NameMapping _namemapping;


        private string _lasterror;

        public COptaReader(string datapath)
        {
            _datapath = datapath;
            _eventlist=new List<EventMain>();
            _tempeventlist = new List<EventMain>();
            _teamhomeplayer=new List<Player>();
            _teamawayplayer=new List<Player>();
            _teams=new List<Team>();
            _games=new List<Game>();
            _scores=new List<MatchResult>();
            _standings=new List<TeamStandings>();
            _eventfromgames=new List<string>();
            _statpossession=new List<Possession>();
            _lasterror = "";
            LoadNameMapping();
        }

        public List<Team> Teams
        {
            get { return _teams; }
        }

        public List<Game> Games
        {
            get { return _games; }
        }

        public string Datapath
        {
            set { _datapath = value; }
        }

        public int CompetitionID
        {
            get { return _competitionId; }
            set { _competitionId = value; }
        }

        public int SeasonID
        {
            get { return _seasonId; }
            set { _seasonId = value; }
        }

        public List<EventMain> Eventlist
        {
            get { return _eventlist; }
        }

        public List<Player> Teamhomeplayer
        {
            get { return _teamhomeplayer; }
        }

        public List<Player> Teamawayplayer
        {
            get { return _teamawayplayer; }
        }

        public bool Firstrefresh
        {
            get { return _firstrefresh; }
            set { _firstrefresh = value; }
        }

        public int Goalhome
        {
            get { return _goalhome; }
        }

        public int Goalaway
        {
            get { return _goalaway; }
        }

        public string Lasterror
        {
            get { return _lasterror; }
        }

        public List<string> Eventfromgames
        {
            get { return _eventfromgames; }
        }

        public string CompetitionName
        {
            get { return _competitionName; }
            set { _competitionName = value; }
        }

        public string CompetitionCode
        {
            get { return _competitionCode; }
            set { _competitionCode = value; }
        }

        private static PointF Rotateandnormalized(PointF p)
        {
            const float fx = 10500;
            const float fy = 6800;
            PointF r = new PointF();
            float x = p.X;
            float y = p.Y;
            x = (float)((fx / 100.0) * x);
            y = (float)((fy / 100.0) * y);
            float ty = x;
            float tx = -y;
            r.X = tx + fy;
            r.Y = fx - ty;
            return r;
        }

        DateTime getTimefromTimeStamp(string timestamp)
        {
            DateTime dt=new DateTime();
            try
            {
                string y = "2013", m = "08", d = "09";
                string temp = timestamp.ToUpper();
                int pos = temp.IndexOf("+", StringComparison.Ordinal);
                if (pos > -1)
                    temp = temp.Remove(pos);
                try
                {
                    dt = DateTime.Parse(temp);
                    return dt;
                }
                catch
                {
                    // ignored
                }

                pos = temp.IndexOf("T", StringComparison.Ordinal);
                if (pos > -1)
                {
                    string date = temp.Substring(0, pos );
                    temp = temp.Remove(0, pos+1);
                    y = date.Substring(0, 4);
                    m = date.Substring(4, 2);
                    d = date.Substring(6, 2);
                }
                string time = temp;
                string h = time.Substring(0, 2);
                string mi = time.Substring(2, 2);
                string s = time.Substring(4, 2);

                dt = DateTime.Parse(y + "-" + m + "-" + d + "T" + h + ":" + mi + ":" + s);
            }
            catch (Exception)
            {
                // ignored
            }

            return dt;
        }
        private string getZone(float x, float y)
        {
            if (x < 50)
                return "back";
            if (y <= 33.3)
                return "right";
            return y >= 66.7 ? "left" : "center";
        }

        #region Compare
        private static int CompareDate(MatchResult x, MatchResult y)
        {
            if (x == null)
            {
                if (y == null)
                {
  
                    return 0;
                }
                return -1;
            }

            if (y == null)
            {
                return 1;
            }

            if (x.Date > y.Date)
                return 1;
            if (x.Date < y.Date)
                return -1;
            return 0;
        }

        private static int ComparePosition(TeamStanding x,TeamStanding y)
        {
            if (x == null)
            {
                if (y == null)
                {

                    return 0;
                }
                return -1;
            }

            if (y == null)
            {
                return 1;
            }

            if (x.Position > y.Position)
                return 1;
            if (x.Position < y.Position)
                return -1;
            return 0;
        }

        private static int ComparePositionHome(TeamStanding x, TeamStanding y)
        {
            if (x == null)
            {
                if (y == null)
                {

                    return 0;
                }
                return -1;
            }

            if (y == null)
            {
                return 1;
            }

            if (x.PosHome > y.PosHome)
                return 1;
            if (x.PosHome < y.PosHome)
                return -1;
            return 0;
        }
        
        private static int ComparePositionAway(TeamStanding x, TeamStanding y)
        {
            if (x == null)
            {
                if (y == null)
                {

                    return 0;
                }
                return -1;
            }

            if (y == null)
            {
                return 1;
            }

            if (x.PosAway > y.PosAway)
                return 1;
            if (x.PosAway < y.PosAway)
                return -1;
            return 0;
        }

        private static int CompareTimestamp(StatsGoal x, StatsGoal y)
        {
            if (x == null)
            {
                if (y == null)
                {

                    return 0;
                }
                return -1;
            }

            if (y == null)
            {
                return 1;
            }

            if (x.Goaltime > y.Goaltime)
                return 1;
            if (x.Goaltime < y.Goaltime)
                return -1;
            return 0;
        }

        private static int CompareScore(ScorerLine x, ScorerLine y)
        {
            if (x == null)
            {
                if (y == null)
                {

                    return 0;
                }
                return -1;
            }

            if (y == null)
            {
                return 1;
            }

            if (x.Goals < y.Goals)
                return 1;
            if (x.Goals > y.Goals)
                return -1;
            if (x.Games < y.Games)
                return -1;
            if (x.Games > y.Games)
                return 1;
            return 0;
        }

        private static int CompareStats(StatsLine x, StatsLine y)
        {
            if (x == null)
            {
                if (y == null)
                    return 0;
                return -1;
            }

            if (y == null)
            {
                return 1;
            }
            try
            {
                int xi = x.Value;
                int yi = y.Value;
                if (xi < yi)
                    return 1;
                if (xi > yi)
                    return -1;  
            }
            catch
            {
                /*try
                {
                    double xf = double.Parse(x.Value);
                    float yf = Int32.Parse(y.Value);
                    if (xf < yf)
                        return 1;
                    if (xf > yf)
                        return -1;
                }
                catch (Exception)
                {}*/
            }
            return String.CompareOrdinal(x.Value.ToString(), y.Value.ToString());
            /*if (x.Value < y.Value)
                return 1;
            if (x.Value > y.Value)
                return -1;  */         
            //return 0;
        }

        private int Comparison(Player x, Player y)
        {
            if (x == null)
            {
                if (y == null)
                {

                    return 0;
                }
                return -1;
            }

            if (y == null)
            {
                return 1;
            }
            string n1 = string.IsNullOrEmpty(x.KnowName) ? x.SureName : x.KnowName;
            string n2 = string.IsNullOrEmpty(y.KnowName) ? y.SureName : y.KnowName;
            if (x.Name.IndexOf("[O]", StringComparison.Ordinal) > -1)
                n1 = "ZZZZ "+n1;
            if (y.Name.IndexOf("[O]", StringComparison.Ordinal) > -1)
                n2 = "ZZZZ "+n2;
            return String.CompareOrdinal(n1, n2);
        }
        #endregion
        private void LoadNameMapping()
        {

            _namemapping=HelpUtility.SerializeHelper.LoadXml<NameMapping>("Mapping\\NameMapping.xml");
        }

        string GetCompetitionName(string id)
        {
            foreach (NameMapping.Mapping mapping in _namemapping.CompetitionMapping)
            {
                if (id.Equals(mapping.ID))
                {
                    return mapping.NewName;
                }
            }
            return id;
        }

        string GetTranslatetYear(string year)
        {
            switch (year)
            {
                case "8":
                    year = "2007";
                    break;
                case "7":
                    year = "2006";
                    break;
                case "6":
                    year = "2005";
                    break;
                case "5":
                    year = "2004";
                    break;
                case "4":
                    year = "2003";
                    break;
                case "11":
                    year = "1992";
                    break;
                case "9":
                    year = "1998";
                    break;
            }
            return year;
        }

        public Game GetGame(string id)
        {
            return _games.FirstOrDefault(optaGame => optaGame.MatchId == id);
        }

        int IntParse(string number)
        {
            try
            {
                return Int32.Parse(number,CultureInfo.InvariantCulture);
            }
            catch (Exception)
            {

                try
                {
                    number=number.Replace(",", ".");
                    return (int) (Double.Parse(number, CultureInfo.InvariantCulture)*100);
                }
                catch (Exception)
                {
                    // ignored
                }

                return -1;
            }
        }

        double DoubleParse(string number)
        {
            try
            {
                number=number.Replace(",", ".");
                return Double.Parse(number,CultureInfo.InvariantCulture);
            }
            catch (Exception)
            {

                return -1;
            }
        }

        string GetAttribute(XmlNode node, string attribute)
        {
            try
            {
                if (node.Attributes != null)
                {
                    if (node.Attributes[attribute] != null)
                    {
                        return node.Attributes[attribute].InnerText;
                    }
                }
            }
            catch (Exception)
            {
                // ignored
            }

            return "";
        }

    }
}
