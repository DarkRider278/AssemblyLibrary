namespace BaseCommunication.Drivers.VDCP.CommandEventArgs
{
    public class CueEventArgs : IdNameEventArgs
    {
        private readonly byte _idHandle;

        public CueEventArgs(
            VDCP_Command command, byte[] data, byte unitAddress, VDCP_Reply defaultReply, IChannel channel)
            : base(command, data, unitAddress, defaultReply, channel)
        {
            bool  idHandleUsed = NextDataStartIndex != -1;
            if (idHandleUsed)
            {
                _idHandle = data[NextDataStartIndex];
            }
        }

        public int IDHandle
        {
            get { return _idHandle; }
        }
    }
}