using System;
using System.Drawing;

namespace OptaReader.Events
{
    public class EventMain
    {
        private int _eventID;
        private int _teamID;
        private int _eventTyp;
        private DateTime _eventtime;
        private int _minute;
        private int _playerID;
        private bool _outcome;
        private PointF _startP;
        private string _zone;           //56
        private bool _ignorecontact;

        protected int[] Ignoreevents = {0};

        public EventMain()
        {
            _eventTyp = 0;
            _zone = "ALL";
        }
        public bool Isignore(string id)
        {
            foreach (int i in Ignoreevents)
            {
                if(i.ToString()==id)
                    return true;
            }
            return false;
        }

        public int EventId
        {
            get { return _eventID; }
            set { _eventID = value; }
        }

        public int EventTyp
        {
            get { return _eventTyp; }
            set { _eventTyp = value; }
        }

        public DateTime Eventtime
        {
            get { return _eventtime; }
            set { _eventtime = value; }
        }

        public int Minute
        {
            get { return _minute; }
            set { _minute = value; }
        }

        public int PlayerId
        {
            get { return _playerID; }
            set { _playerID = value; }
        }

        public bool Outcome
        {
            get { return _outcome; }
            set { _outcome = value; }
        }

        public int TeamId
        {
            get { return _teamID; }
            set { _teamID = value; }
        }

        public PointF StartP
        {
            get { return _startP; }
            set { _startP = value; }
        }
        public string Zone
        {
            get { return _zone; }
            set { _zone = value; }
        }

        public bool IgnoreContact
        {
            get { return _ignorecontact; }
            set { _ignorecontact = value; }
        }
    }
}