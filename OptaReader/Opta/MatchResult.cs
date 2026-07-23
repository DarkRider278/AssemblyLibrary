using System;

namespace OptaReader.Opta
{
    public class MatchResult
    {
        private string _mId;
        private string _idOrg;
        private int _mday;
        private int _homeId;
        private int _guestId;
        private string _goalHome;
        private string _goalGuest;
        private string _status;
        private DateTime _date;
        private string _matchWinner;

        public MatchResult()
        {
            _mId = "";
            _idOrg = "";
            _goalGuest = _goalHome = "-1";
        }
        public string MId
        {
            get { return _mId; }
            set { _mId = value; }
        }

        public int MDay
        {
            get { return _mday; }
            set { _mday = value; }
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

        public string GoalHome
        {
            get { return _goalHome; }
            set { _goalHome = value; }
        }

        public string GoalGuest
        {
            get { return _goalGuest; }
            set { _goalGuest = value; }
        }

        public string Status
        {
            get { return _status; }
            set { _status = value; }
        }

        public DateTime Date
        {
            get { return _date; }
            set { _date = value; }
        }

        public string MatchWinner
        {
            get { return _matchWinner; }
            set { _matchWinner = value; }
        }

        public string IDOrg
        {
            get { return _idOrg; }
            set { _idOrg = value; }
        }
    }
}
