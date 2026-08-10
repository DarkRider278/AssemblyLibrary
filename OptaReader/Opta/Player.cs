using System.Drawing;

namespace OptaReader.Opta
{
    public class Player
    {
        private int _team;
        private int _id;
        private string _idOrg;
        private string _name;
        private string _nr;
        private bool _active;
        private int _timeIn;
        private int _timeOut;
        private string _knowName;
        
        private string _iForeName;
        private string _iSureName;

        private PointF _position;
        private int _positioncount;

        private string _birthdate;
        private string _nationality;
        private string _playPosition;

        private bool _isOfficial;

        public Player()
        {
            _timeIn = -1;
            _timeOut = 999;
            _team = -1;
            _name = "";
            _knowName = _iForeName = _iSureName = "";
            _birthdate = _nationality = "";
            _idOrg = "";
            _isOfficial = false;
        }

        public void InitPosition()
        {
            _position = new PointF(-100, -100);
            _positioncount = 0;
        }

        public void AddPoint(PointF np)
        {
            if (_positioncount == 0)
            {
                _position = new PointF(np.X, np.Y);
            }
            else
            {
                _position.X += np.X;
                _position.Y += np.Y;
            }
            _positioncount++;
        }

        public PointF GetaveragePosition()
        {
            if (_positioncount == 0)
            {
                return new PointF(-100, -100);
            }
            return new PointF(_position.X / _positioncount, _position.Y / _positioncount);
        }


        public int Team
        {
            get { return _team; }
            set { _team = value; }
        }

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public string Nr
        {
            get { return _nr; }
            set { _nr = value; }
        }

        public bool Active
        {
            get { return _active; }
            set { _active = value; }
        }

        public int TimeIn
        {
            get { return _timeIn; }
            set { _timeIn = value; }
        }

        public int TimeOut
        {
            get { return _timeOut; }
            set { _timeOut = value; }
        }

        public string KnowName
        {
            get { return _knowName; }
            set { _knowName = value; }
        }

        public string ForeName
        {
            get { return _iForeName; }
            set { _iForeName = value; }
        }

        public string SureName
        {
            get { return _iSureName; }
            set { _iSureName = value; }
        }

        public string Birthdate
        {
            get { return _birthdate; }
            set { _birthdate = value; }
        }

        public string Nationality
        {
            get { return _nationality; }
            set { _nationality = value; }
        }

        public string IDOrg
        {
            get { return _idOrg; }
            set { _idOrg = value; }
        }

        public string PlayPosition
        {
            get { return _playPosition; }

            set{ _playPosition=value; }
        }

        public bool IsOfficial
        {
            get { return _isOfficial; }
            set { _isOfficial = value; }
        }
    }
}
