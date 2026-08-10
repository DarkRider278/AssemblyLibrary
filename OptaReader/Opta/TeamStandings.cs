using System.Collections.Generic;

namespace OptaReader.Opta
{
    public class TeamStanding
    {
        private int _teamID;
        private string _idOrg;
        private int _pointsHome;
        private int _pointsAway;
        private int _goalsHome;
        private int _goalsAway;
        private int _goalsAgainHome;
        private int _goalsAgainAway;
        private int _gamesHome;
        private int _gamesAway;
        private int _winHome;
        private int _winAway;
        private int _lostHome;
        private int _lostAway;
        private int _drawHome;
        private int _drawAway;
        private int _posHome;
        private int _posAway;
        private int _position;
        private int _lastPosition;

        public int GetPoints(int typ=0)
        {
            return (typ==0?(_pointsHome+_pointsAway):typ==1?_pointsHome:_pointsAway);
        }

        public string GetGoals(int typ = 0)
        {
            int goals;
            int cgoals;
            if(typ==0)
            {
                goals = _goalsHome + _goalsAway;
                cgoals = _goalsAgainHome + _goalsAgainAway;
            }
            else if(typ==1)
            {
                goals = _goalsHome;
                cgoals = _goalsAgainHome;
            }
            else
            {
                goals = _goalsAway;
                cgoals = _goalsAgainAway;
            }

            return goals+" : "+cgoals;
        }

        public int GetGoalsFor(int typ = 0)
        {

            return (typ == 0 ? (_goalsHome + _goalsAway) : typ == 1 ? _goalsHome : _goalsAway);
        }

        public int GetGoalsAgain(int typ = 0)
        {
            return (typ == 0 ? (_goalsAgainHome + _goalsAgainAway) : typ == 1 ? _goalsAgainHome : _goalsAgainAway);
        }

        public int GetGames(int typ = 0)
        {
            return (typ == 0 ? (_gamesHome + _gamesAway) : typ == 1 ? _gamesHome : _gamesAway);
        }

        public int GetDiff(int typ = 0)
        {
            int goals;
            int cgoals;
            if (typ == 0)
            {
                goals = _goalsHome + _goalsAway;
                cgoals = _goalsAgainHome + _goalsAgainAway;
            }
            else if (typ == 1)
            {
                goals = _goalsHome;
                cgoals = _goalsAgainHome;
            }
            else
            {
                goals = _goalsAway;
                cgoals = _goalsAgainAway;
            }

            return goals - cgoals;
        }

        public int GetPosition(int typ = 0)
        {
            return (typ == 0 ? _position : typ == 1 ? _posHome : _posAway);
        }

        public int GetTrend()
        {
            if (_lastPosition == -99)
                return 0;
            if (_position < _lastPosition)
                return 1;
            if (_position > _lastPosition)
                return -1;
            return 0;
        }

        public int GetWin(int typ = 0)
        {
            return (typ == 0 ? (_winHome + _winAway) : typ == 1 ? _winHome : _winAway);
        }

        public int GetLost(int typ = 0)
        {
            return (typ == 0 ? (_lostHome + _lostAway) : typ == 1 ? _lostHome : _lostAway);
        }

        public int GetDraw(int typ = 0)
        {
            return (typ == 0 ? (_drawHome + _drawAway) : typ == 1 ? _drawHome : _drawAway);
        }

        public int TeamId
        {
            get { return _teamID; }
            set { _teamID = value; }
        }

        public int PointsHome
        {
            get { return _pointsHome; }
            set { _pointsHome = value; }
        }

        public int PointsAway
        {
            get { return _pointsAway; }
            set { _pointsAway = value; }
        }

        public int GoalsHome
        {
            get { return _goalsHome; }
            set { _goalsHome = value; }
        }

        public int GoalsAway
        {
            get { return _goalsAway; }
            set { _goalsAway = value; }
        }

        public int GoalsAgainHome
        {
            get { return _goalsAgainHome; }
            set { _goalsAgainHome = value; }
        }

        public int GoalsAgainAway
        {
            get { return _goalsAgainAway; }
            set { _goalsAgainAway = value; }
        }

        public int GamesHome
        {
            get { return _gamesHome; }
            set { _gamesHome = value; }
        }

        public int GamesAway
        {
            get { return _gamesAway; }
            set { _gamesAway = value; }
        }

        public int WinHome
        {
            get { return _winHome; }
            set { _winHome = value; }
        }

        public int WinAway
        {
            get { return _winAway; }
            set { _winAway = value; }
        }

        public int LostHome
        {
            get { return _lostHome; }
            set { _lostHome = value; }
        }

        public int LostAway
        {
            get { return _lostAway; }
            set { _lostAway = value; }
        }

        public int DrawHome
        {
            get { return _drawHome; }
            set { _drawHome = value; }
        }

        public int DrawAway
        {
            get { return _drawAway; }
            set { _drawAway = value; }
        }

        public int PosHome
        {
            get { return _posHome; }
            set { _posHome = value; }
        }

        public int PosAway
        {
            get { return _posAway; }
            set { _posAway = value; }
        }

        public int Position
        {
            get { return _position; }
            set { _position = value; }
        }

        public int LastPosition
        {
            get { return _lastPosition; }
            set { _lastPosition = value; }
        }

        public string IDOrg
        {
            get { return _idOrg; }
            set { _idOrg = value; }
        }
    }
    public class TeamStandings
    {
        private string _matchDay;
        private List<TeamStanding> _standings;

        public TeamStandings()
        {
            _standings=new List<TeamStanding>();
        }

        public string MatchDay
        {
            get { return _matchDay; }
            set { _matchDay = value; }
        }

        public List<TeamStanding> Standings
        {
            get { return _standings; }
            set { _standings = value; }
        }
    }
}
