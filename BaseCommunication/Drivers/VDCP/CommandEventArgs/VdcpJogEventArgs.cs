namespace BaseCommunication.Drivers.VDCP.CommandEventArgs
{
    public class VdcpJogEventArgs : BasicVdcpEventArgs
    {
        private readonly int _fields;

        public VdcpJogEventArgs(
            VDCP_Command command, byte[] data, byte unitAddress, VDCP_Reply defaultReply, IChannel channel)
            : base(command, data, unitAddress, defaultReply, channel)
        {
            if (data.Length == 1)
            {
                _fields = (sbyte) data[0];
            }
            else if (data.Length == 4)
            {
                _fields = data[0] | (data[1] << 8) | (data[2] << 16) | (data[3] << 24);
            }
            else
            {
                _fields = 0;
            }
        }

        public int Fields
        {
            get { return _fields; }
        }
    }
}