namespace BaseCommunication.Drivers.VDCP.CommandEventArgs
{
    public class IdSizeRequestEventArgs : IdNameEventArgs
    {
        private int _size;

        public IdSizeRequestEventArgs(VDCP_Command command, byte[] data, byte unitAddress)
            : base(command, data, unitAddress, VDCP_Reply.NACK, null)
        {}

        public int Size
        {
            get { return _size; }
            set { _size = value; }
        }
    }
}