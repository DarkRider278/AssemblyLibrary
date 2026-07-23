using System.Drawing;

namespace OptaReader.Events
{
    public class EventPass:EventMain
    { 
        private bool _keypass;
        private bool _assist;
        private bool _2Ndassist;        //218
        private PointF _endP;           //140/141
        private double _angle;          //213
        private double _length;         //212
        private bool _attackingPass;   //106
        
        private bool _longpass;         //1
        
        //Exclude normal pass
        private bool _wideplay;         //2
        private bool _corner;           //6
        private bool _throwin;          //107
        private bool _keeperthrow;      //123
        private bool _goalkick;         //124
        private bool _freekicktacken;   //5
        private bool _chipped;          //155
        
        private bool _offside;

        private string _svgTmp; 

        //3,5,6,154,155,156,157,168,196,198,199,210,214

        public EventPass()
        {
            EventTyp = 1;
            PlayerId = 0;
            Ignoreevents=new[] {3,4,7,8,22,23,24,25,74,152,154,156,157,168,189,195,196,198,199,210,214,223,224,225,233,235,236,237,238,265,278,285,286};
        }
        public bool IsNormalPass()
        {
            return !(_wideplay ||  _throwin || _keeperthrow || (_corner && _wideplay ) || _freekicktacken);
        }
        public bool IsNormalPassCross()
        {
            return !(_corner || _freekicktacken);
        }
        public bool IsStandart()
        {
            return _corner || _freekicktacken;
        }

        public bool Keypass
        {
            get { return _keypass; }
            set { _keypass = value; }
        }

        public bool Assist
        {
            get { return _assist; }
            set { _assist = value; }
        }

        public double Angle
        {
            get { return _angle; }
            set { _angle = value; }
        }

        public double Length
        {
            get { return _length; }
            set { _length = value; }
        }

        public bool AttackingPass
        {
            get { return _attackingPass; }
            set { _attackingPass = value; }
        }

        public bool Longpass
        {
            get { return _longpass; }
            set { _longpass = value; }
        }

        public bool Offside
        {
            get { return _offside; }
            set { _offside = value; }
        }

        public PointF EndP
        {
            get { return _endP; }
            set { _endP = value; }
        }

        public bool Wideplay
        {
            get { return _wideplay; }
            set { _wideplay = value; }
        }

        public bool Corner
        {
            get { return _corner; }
            set { _corner = value; }
        }

        public bool Throwin
        {
            get { return _throwin; }
            set { _throwin = value; }
        }

        public bool Keeperthrow
        {
            get { return _keeperthrow; }
            set { _keeperthrow = value; }
        }

        public bool Goalkick
        {
            get { return _goalkick; }
            set { _goalkick = value; }
        }

        public bool Assist2Nd
        {
            get { return _2Ndassist; }
            set { _2Ndassist = value; }
        }

        public string SvgTmp
        {
            get { return _svgTmp; }
            set { _svgTmp = value; }
        }

        public bool Freekicktacken
        {
            get { return _freekicktacken; }
            set { _freekicktacken = value; }
        }

        public bool Chipped
        {
            get { return _chipped; }
            set { _chipped = value; }
        }
    }
}