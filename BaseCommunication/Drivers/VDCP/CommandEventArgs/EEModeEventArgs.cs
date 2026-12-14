namespace BaseCommunication.Drivers.VDCP.CommandEventArgs
{
    // ReSharper disable once InconsistentNaming
    public class EEModeEventArgs : BasicVdcpEventArgs
    {
        private readonly VdcpEEMode _eeMode;

        public EEModeEventArgs(
            VDCP_Command command, byte[] data, byte unitAddress, VDCP_Reply defaultReply, IChannel channel)
            : base(command, data, unitAddress, defaultReply, channel)
        {
            _eeMode = data.Length == 1 ? (VdcpEEMode) data[0] : VdcpEEMode.Auto;
        }

        // ReSharper disable once InconsistentNaming
        public VdcpEEMode EEMode
        {
            get { return _eeMode; }
        }
    }
}