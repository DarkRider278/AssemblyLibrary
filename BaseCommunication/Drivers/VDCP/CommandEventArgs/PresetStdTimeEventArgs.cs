using System;
using HelpUtility;

namespace BaseCommunication.Drivers.VDCP.CommandEventArgs
{
    public class PresetStdTimeEventArgs : BasicVdcpEventArgs
    {
        private readonly VdcpTimecodeType _timecodeType = VdcpTimecodeType.Pal;
        private readonly int _fields = 0;

        public PresetStdTimeEventArgs(
            VDCP_Command command, byte[] data, byte unitAddress, VDCP_Reply defaultReply, IChannel channel)
            : base(command, data, unitAddress, defaultReply, channel)
        {
            if (data.Length == 5)
            {
                _timecodeType = (VdcpTimecodeType) data[0];
                byte[] tcData = new byte[4];
                Array.Copy(data, 1, tcData, 0, 4);
                _fields = VideoUtils.VideoUtils25.TimeCodeToFrames(tcData);
            }
        }

        public VdcpTimecodeType TimecodeType
        {
            get { return _timecodeType; }
        }

        public int Fields
        {
            get { return _fields; }
        }
    }
}