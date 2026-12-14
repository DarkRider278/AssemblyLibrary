using System;
using System.Text;

namespace BaseCommunication.Drivers.VDCP
{
    public sealed class VDCPUtils
    {
        public static bool IsWideNameCommand(VDCP_Command cmd)
        {
            return ((int) cmd & VDCPConstants.VDCP_WIDE_FLAG) != 0;
        }

        public static byte GetReply1(VDCP_Command command, byte unitAddress)
        {
            return (byte) (((ushort) command) >> 8 | unitAddress);
        }

        public static byte GetReply2(VDCP_Command command)
        {
            return (byte) ((ushort) command | 0x80);
        }

        public static string GetIdNameFromBytes(VDCP_Command command, byte[] data, out int nextDataStartIndex)
        {
            if (!IsWideNameCommand(command))
            {
                nextDataStartIndex = data.Length > VDCPConstants.ID_LENGTH ? VDCPConstants.ID_LENGTH : -1;
                return
                    data.Length >= VDCPConstants.ID_LENGTH
                        ? Encoding.ASCII.GetString(data, 0, VDCPConstants.ID_LENGTH).Trim()
                        : String.Empty;
            }
            else
            {
                byte idLen = data.Length > 0 ? data[0] : (byte) 0;
                nextDataStartIndex = data.Length > idLen + 1 ? idLen + 1 : -1;
                return data.Length >= idLen + 1 ? Encoding.ASCII.GetString(data, 1, idLen) : String.Empty;
            }
        }

        public static byte[] GetIdNameBytes(bool longName, string idName)
        {
            if (idName == null)
            {
                idName = String.Empty;
            }

            if (longName)
            {
                byte length = (byte) idName.Length;
                byte[] result = new byte[idName.Length + 1];
                result[0] = length;
                Array.Copy(Encoding.ASCII.GetBytes(idName), 0, result, 1, length);
                return result;
            }
            else
            {
                idName = idName.Length > VDCPConstants.ID_LENGTH
                             ? idName.Remove(VDCPConstants.ID_LENGTH, idName.Length - VDCPConstants.ID_LENGTH)
                             : idName.PadRight(VDCPConstants.ID_LENGTH);
                return Encoding.ASCII.GetBytes(idName);
            }
        }
    }
}