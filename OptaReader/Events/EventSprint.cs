using System.Collections.Generic;
using System.Drawing;

namespace OptaReader.Events
{
    class EventSprint:EventMain
    {
        private string _directions;
        private float _time;
        private float _distance;
        private float _speed;
        private List<PointF> _position;
        public EventSprint()
        {
            EventTyp = 1000;
            PlayerId = 0;
            _position=new List<PointF>();
           
        }
        public void AddPosition(PointF p)
        {
            _position.Add(p);
        }

        public string Directions
        {
            get { return _directions; }
            set { _directions = value; }
        }

        public float Time
        {
            get { return _time; }
            set { _time = value; }
        }

        public float Distance
        {
            get { return _distance; }
            set { _distance = value; }
        }

        public float Speed
        {
            get { return _speed; }
            set { _speed = value; }
        }

        public List<PointF> Position
        {
            get { return _position; }
            set { _position = value; }
        }
    }
}