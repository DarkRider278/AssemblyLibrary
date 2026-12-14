namespace BaseCommunication.Drivers.VDCP.CommandEventArgs
{
    public class VariPlayEventArgs : BasicVdcpEventArgs
    {
        private readonly float _speed;

        public VariPlayEventArgs(
            VDCP_Command command, byte[] data, byte unitAddress, VDCP_Reply defaultReply, IChannel channel)
            : base(command, data, unitAddress, defaultReply, channel)
        {
            if (data.Length == 3)
            {
                _speed = (data[0] | (data[1] << 8) | (data[2] << 16))/0x010000;
            }
        }

        public float Speed
        {
            get { return _speed; }
        }
    }
}