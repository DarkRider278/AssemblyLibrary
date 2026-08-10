using System.Drawing;

namespace OptaReader.Events
{
    public enum Shottype
    {
        GOAL,
        MISS,
        POST,
        SAVE
    }

    public class EventGoalshots:EventMain
    {
        private Shottype _typ;
        private PointF _endP;           //102 or 146/147(block)
        private int _relatedeventId;    //55
        private int _relatedeventId2;  //216
        private bool _wasblock;         //82
        private float _height;            //103

        //15,20,21,22,24,29,16-19,60-71,72,73-75,76-87,103,154,214
        public EventGoalshots()
        {
            EventTyp = 16;
            _typ = Shottype.GOAL;
            Ignoreevents = new[] { 9,15,16,17,18,19,20,21,22,23,24,25,26,29,60,61,62,63,64,65,66,67,68,69,70,71,72,73,74,75,76,77,78,79,80,81,83,84,85,86,87,100,101,108,109,110,111,113,114,117,118,119,120,121,133,136,138,139,153,154,160,192,214,215,217,230,231,233,280,281,282 };
        }
        public Shottype Typ
        {
            get { return _typ; }
            set { _typ = value; }
        }

        public PointF EndP
        {
            get { return _endP; }
            set { _endP = value; }
        }

        public int RelatedeventID
        {
            get { return _relatedeventId; }
            set { _relatedeventId = value; }
        }

        public int RelatedeventID2
        {
            get { return _relatedeventId2; }
            set { _relatedeventId2 = value; }
        }

        public bool Wasblock
        {
            get { return _wasblock; }
            set { _wasblock = value; }
        }

        public float Height
        {
            get { return _height; }
            set { _height = value; }
        }
    }
}