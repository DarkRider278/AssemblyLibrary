namespace OptaReader.Opta
{
    public enum PossessionType
    {
        BallPossession,
        Territorial,
        TerritorialThird
    }

    public class Possession
    {
        private string _typ;
        private string _intervall;
        private float _home;
        private float _away;
        private float _middle;

        public Possession()
        {
            _typ = "";
            _intervall = "0-0";
            _home = _away = _middle = 0;
        }

        public string Typ
        {
            get { return _typ; }
            set { _typ = value; }
        }

        public string Intervall
        {
            get { return _intervall; }
            set { _intervall = value; }
        }

        public float Home
        {
            get { return _home; }
            set { _home = value; }
        }

        public float Away
        {
            get { return _away; }
            set { _away = value; }
        }

        public float Middle
        {
            get { return _middle; }
            set { _middle = value; }
        }
    }
}
