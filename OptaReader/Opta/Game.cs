using System;

namespace OptaReader.Opta
{
    public class Game : IComparable<Game>
    {
        private string _file;
        private string _text;
        private string _home;
        private string _guest;
        private string _date;
        private string _time;
        private string _place;
        private int _competitionId;
        private int _seasonId;
        private int _homeId;
        private string _orgHomeId;
        private int _guestId;
        private string _orgGuestId;
        private int _matchDay;
        private string _matchId;
        private int _scoreHome;
        private int _scoreGuest;

        public Game()
        {
            _scoreGuest = _scoreHome = -1;
        }

        public string File
        {
            get { return _file; }
            set { _file = value; }
        }

        public string Text
        {
            get { return _text; }
            set { _text = value; }
        }

        public string Home
        {
            get { return _home; }
            set { _home = value; }
        }

        public string Guest
        {
            get { return _guest; }
            set { _guest = value; }
        }

        public int CompetitionId
        {
            get { return _competitionId; }
            set { _competitionId = value; }
        }

        public int HomeId
        {
            get { return _homeId; }
            set { _homeId = value; }
        }

        public int GuestId
        {
            get { return _guestId; }
            set { _guestId = value; }
        }

        public int MatchDay
        {
            get { return _matchDay; }
            set { _matchDay = value; }
        }

        public int SeasonID
        {
            get { return _seasonId; }
            set { _seasonId = value; }
        }

        public string MatchId
        {
            get { return _matchId; }
            set { _matchId = value; }
        }

        public string Date
        {
            get { return _date; }
            set { _date = value; }
        }

        public string Place
        {
            get { return _place; }
            set { _place = value; }
        }

        public string OrgHomeId
        {
            get { return _orgHomeId; }
            set { _orgHomeId = value; }
        }

        public string OrgGuestId
        {
            get { return _orgGuestId; }
            set { _orgGuestId = value; }
        }

        public int ScoreHome
        {
            get { return _scoreHome; }
            set { _scoreHome = value; }
        }

        public int ScoreGuest
        {
            get { return _scoreGuest; }
            set { _scoreGuest = value; }
        }

        public string Time
        {
            get { return _time; }
            set { _time = value; }
        }


        public void SetDateTime(string dt)
        {
            string[] a = dt.Split(new[] { "T", "+" }, StringSplitOptions.None);
            if (a.Length < 2)
            {
                _date = dt;
                _time = dt;
            }
            else
            {
                _date = a[0];
                _time = a[1];
            }
        }

        public int CompareTo(Game other)
        {
            return String.Compare(_text, other.Text, StringComparison.InvariantCultureIgnoreCase);
        }
    }
}