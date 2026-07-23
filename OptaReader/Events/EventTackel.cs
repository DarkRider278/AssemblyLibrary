namespace OptaReader.Events
{
    public class EventTackel:EventMain
    {
        private bool _waslose;
        private bool _wastackel;
        private bool _wasAir;

        public EventTackel()
        {
            EventTyp = 7;
            WasTackel = false;
            Ignoreevents = new[] { 9,10,12,13,14,132,152,167,186,189,211,232,233,264,265,285,286,294,295,296 };
        }

        public bool WasLose
        {
            get { return _waslose; }
            set { _waslose = value; }
        }

        public bool WasTackel
        {
            get { return _wastackel; }
            set { _wastackel = value; }
        }

        public bool WasAir
        {
            get { return _wasAir; }
            set { _wasAir = value; }
        }
    }
}