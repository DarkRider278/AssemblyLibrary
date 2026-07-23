using System;
using System.Collections.Generic;

namespace OptaReader.Opta
{
    public class StatsLine
    {
        private string _typ;
        private int _value;
        private string _id;
        public StatsLine()
        {
            _typ = "";
            _id = "";
            _value = 0;
        }

        public string Typ
        {
            get { return _typ; }
            set { _typ = value; }
        }

        public int Value
        {
            get { return _value; }
            set { _value = value; }
        }

        public string Id
        {
            get { return _id; }
            set { _id = value; }
        }

    }

    public class StatsGoal
    {
        private bool _isHome;
        private string _time;
        private DateTime _goaltime;
        private string _player;

        public string Time
        {
            get { return _time; }
            set { _time = value; }
        }

        public bool IsHome
        {
            get { return _isHome; }
            set { _isHome = value; }
        }

        public DateTime Goaltime
        {
            get { return _goaltime; }
            set { _goaltime = value; }
        }

        public string Player
        {
            get { return _player; }
            set { _player = value; }
        }
    }

    public class TeamStats
    {
        string _idOrg;
        private int _goalHome;
        private int _goalAway;
        private List<StatsLine> _stats;
        private List<PlayerStats> _playerStats;
        private List<StatsGoal> _goals; 

        public TeamStats()
        {
            Stats=new List<StatsLine>();
            Goals=new List<StatsGoal>();
            _playerStats = new List<PlayerStats>();
            _goalHome = _goalAway = -1;
        }

        public int GoalAway
        {
            get { return _goalAway; }
            set { _goalAway = value; }
        }

        public int GoalHome
        {
            get { return _goalHome; }
            set { _goalHome = value; }
        }

        public List<StatsLine> Stats
        {
            get { return _stats; }
            set { _stats = value; }
        }

        public List<StatsGoal> Goals
        {
            get { return _goals; }
            set { _goals = value; }
        }

        public string IDOrg
        {
            get { return _idOrg; }
            set { _idOrg = value; }
        }

        public List<PlayerStats> PlayerStats
        {
            get { return _playerStats; }
            set { _playerStats = value; }
        }

        public int GetStatValue(string stat)
        {
            foreach (StatsLine optaStatsLine in Stats)
            {
                if (optaStatsLine.Typ == stat)
                {
                    return optaStatsLine.Value;
                }
            }

            return 0;
        }

        public void AddPlayerStat(string id, StatsLine osl)
        {
            foreach (PlayerStats playerStat in _playerStats)
            {
                if (playerStat.IDOrg == id)
                {
                    playerStat.Stats.Add(osl);
                    return;
                }
            }
            PlayerStats os=new PlayerStats();
            os.IDOrg = id;
            os.Stats.Add(osl);
            _playerStats.Add(os);
            
        }
    }

    public class PlayerStats
    {
        string _idOrg;
        private List<StatsLine> _stats;

        public PlayerStats()
        {
            _stats = new List<StatsLine>();
        }
        public string IDOrg
        {
            get { return _idOrg; }
            set { _idOrg = value; }
        }

        public List<StatsLine> Stats
        {
            get { return _stats; }
            set { _stats = value; }
        }

        public int GetStatValue(string stat)
        {
            foreach (StatsLine optaStatsLine in _stats)
            {
                if (optaStatsLine.Typ == stat)
                {
                    return optaStatsLine.Value;
                }
            }

            return 0;
        }
    }
}
