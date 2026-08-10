using System;

namespace BaseCommunication.Drivers.VDCP.CommandEventArgs
{
    public class RenameIdEventArgs : IdNameEventArgs
    {
        private readonly string _newId;

        public RenameIdEventArgs(
            VDCP_Command command, byte[] data, byte unitAddress, VDCP_Reply defaultReply, IChannel channel)
            : base(command, data, unitAddress, defaultReply, channel)
        {
            if (NextDataStartIndex == -1)
            {
                _newId = String.Empty;
                return;
            }

            byte[] newIdData = new byte[data.Length - NextDataStartIndex];
            Array.Copy(data, NextDataStartIndex, newIdData, 0, newIdData.Length);
            int dummy;
            _newId = VDCPUtils.GetIdNameFromBytes(command, data, out dummy);
        }

        public string NewId
        {
            get { return _newId; }
        }
    }
}