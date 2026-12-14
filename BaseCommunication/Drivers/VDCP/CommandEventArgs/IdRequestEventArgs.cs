namespace BaseCommunication.Drivers.VDCP.CommandEventArgs
{
    public class IdRequestEventArgs : IdNameEventArgs
    {
        private readonly bool _diskHandleUsed;
        private readonly byte _diskHandle;
        private VdcpIdRequestStatus _idRequestStatus;
        private VideoCompresionType _videoCompresionType;

        public IdRequestEventArgs(VDCP_Command command, byte[] data, byte unitAddress)
            : base(command, data, unitAddress, VDCP_Reply.NACK, null)
        {
            _diskHandleUsed = NextDataStartIndex != -1;
            if (_diskHandleUsed)
            {
                _diskHandle = data[NextDataStartIndex];
            }
        }

        public byte DiskHandle
        {
            get { return _diskHandle; }
        }

        public VdcpIdRequestStatus IdRequestStatus
        {
            get { return _idRequestStatus; }
            set { _idRequestStatus = value; }
        }

        public VideoCompresionType VideoCompresionType
        {
            get { return _videoCompresionType; }
            set { _videoCompresionType = value; }
        }

        public bool DiskHandleUsed
        {
            get { return _diskHandleUsed; }
        }
    }
}