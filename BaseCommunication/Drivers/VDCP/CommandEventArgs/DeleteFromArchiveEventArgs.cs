namespace BaseCommunication.Drivers.VDCP.CommandEventArgs
{
    public class DeleteFromArchiveEventArgs : IdNameEventArgs
    {
        private readonly bool _tapeIdUsed = false;
        private readonly byte _tapeId = 0;

        public DeleteFromArchiveEventArgs(
            VDCP_Command command, byte[] data, byte unitAddress, VDCP_Reply defaultReply, IChannel channel)
            : base(command, data, unitAddress, defaultReply, channel)
        {
            _tapeIdUsed = NextDataStartIndex != -1;
            if (_tapeIdUsed)
            {
                _tapeId = data[NextDataStartIndex];
            }
        }

        public bool TapeIdUsed
        {
            get { return _tapeIdUsed; }
        }

        public byte TapeId
        {
            get { return _tapeId; }
        }
    }
}