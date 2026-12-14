using System;
using System.Collections;
using System.Runtime.Serialization;
using System.Text;
using System.Threading;
using BaseCommunication.Summators;
using log4net;
using HelpUtility;

namespace BaseCommunication.Drivers.VDCP
{
    #region Exceptions

    /// <summary>
    /// The exception that is thrown by the Sony9PinDriver class.
    /// </summary>
    /// <remarks>
    /// It is called in the cases when the device doesn't answer correctly.
    /// </remarks>
    [Serializable]
    public class VdcpDriverException : ApplicationException
    {
        /// <summary>
        /// Create exception without message.
        /// </summary>
        public VdcpDriverException()
        {
        }

        /// <summary>
        /// Create exception with given message.
        /// </summary>
        public VdcpDriverException(string message) : base(message)
        {
        }

        /// <summary>
        /// Create exception with message formated from given message and arguments.
        /// </summary>
        public VdcpDriverException(string message, params object[] args) : base(String.Format(message, args))
        {
        }

        public VdcpDriverException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }

    [Serializable]
    public class VdcpAnswerMismatchException : VdcpDriverException
    {
        public VdcpAnswerMismatchException() : base("Answer length mismatch.")
        {
        }

        public VdcpAnswerMismatchException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }

    [Serializable]
    public class VdcpNotAcknowledgeException : VdcpDriverException
    {
        private int _mErrorCode;
        public VdcpNotAcknowledgeException(byte errCode) : base(String.Format("Not acknowledge with error {0}.", GetMessage(errCode)))
        {
            _mErrorCode = errCode;
        }

        public VdcpNotAcknowledgeException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }

        private static string GetMessage(int errCode)
        {
            if ((errCode & 0x80) > 0)
            {
                return "Timeout";
            }
            if ((errCode & 0x40) > 0)
            {
                return "Framing";
            }
            if ((errCode & 0x20) > 0)
            {
                return "Overrun";
            }
            if ((errCode & 0x10) > 0)
            {
                return "Parity";
            }
            if ((errCode & 0x4) > 0)
            {
                return "Checksub";
            }

            return "Unknown";
        }

        public int ErrorCode
        {
            get { return _mErrorCode; }
        }
    }

    [Serializable]
    public class VdcpUnknownAnswerException : VdcpDriverException
    {
        public VdcpUnknownAnswerException()
        {
        }

        /// <summary>
        /// Create exception with given message.
        /// </summary>
        public VdcpUnknownAnswerException(string message) : base(message)
        {
        }

        public VdcpUnknownAnswerException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }

    #endregion

    /// <summary>
    /// Driver for Video Disk Communication Protocol (VDCP).
    /// </summary>
    /// <remarks>
    /// This class includes basic commands for controlling video disk 
    /// devices supported VDCP protocol.
    /// </remarks>
    public class VDCPDriver
    {
        private const int NoCheck = -1;

        private readonly ICommunicator _communicator;
        private VideoUtils _videoUtils = VideoUtils.VideoUtils25;
        private bool _useLongNames;
        private static readonly ILog Log = LogManager.GetLogger("VDCPDriver");

        public VDCPDriver(ICommunicator communicator, bool useLongNames)
        {
            _useLongNames = useLongNames;
            _communicator = communicator;
            _communicator.SetCheckSummator(new SecondComplementCheckSumator(2));
        }

        #region Utils Methods

        private string GetNameFromData(int igonreCount, byte[] data)
        {
            if (data.Length == 0)
            {
                return "";
            }

            if (_useLongNames)
            {
                return Encoding.ASCII.GetString(data, igonreCount + 1, data.Length - 2);
            }
            else
            {
                return Encoding.ASCII.GetString(data, igonreCount, data.Length - 1);
            }
        }

        private static byte[] ConcatArrays(params byte[][] arrays)
        {
            ArrayList result = new ArrayList();
            foreach (byte[] arr in arrays)
            {
                result.AddRange(arr);
            }
            return (byte[])result.ToArray(typeof(byte));
        }

        private byte[] GetNameData(string name)
        {
            if (_useLongNames)
            {
                byte[] temp = Encoding.ASCII.GetBytes(name); // NO MORE PADDING TO 8 CHARACTERS
                                                             //byte[] temp = Encoding.ASCII.GetBytes(name.PadRight(VDCPConstants.ID_LENGTH));
                byte[] res = new byte[temp.Length + 1];
                Array.Copy(temp, 0, res, 1, temp.Length);
                res[0] = (byte)temp.Length;
                return res;
            }
            else
            {
                return Encoding.ASCII.GetBytes(name.PadRight(VDCPConstants.ID_LENGTH));
            }
        }

        /* ALREADY NOT USED
        private void ReadIds(IList list, byte[] source, int sourceIndex, int length)
        {
            for (int i = sourceIndex; i < sourceIndex + length; i += VDCPConstants.ID_LENGTH)
            {
                list.Add(Encoding.ASCII.GetString(source, i, VDCPConstants.ID_LENGTH));
            }
        }
        */

        private byte[] GetListBytes(byte[] command, byte[] nextCommand)
        {
            ArrayList buffer = new ArrayList();

            byte[] result = SendCommand(command, new byte[] { }, NoCheck);
            buffer.AddRange(result);
            buffer.RemoveRange(0, 2);

            int remaining = result[0] << 8 | result[1];

            while (remaining > 0)
            {
                int startPos = buffer.Count;

                Thread.Sleep(50); // the device need a time (bewusstes Timing)
                // Alternative in einer async-Methode: await Task.Delay(50);
                result = SendCommand(nextCommand, new byte[] { }, NoCheck);
                buffer.AddRange(result);
                buffer.RemoveRange(startPos, 2);

                remaining = result[0] << 8 | result[1];
            }

            return (byte[])buffer.ToArray(typeof(byte));
        }

        private string[] GetList(byte[] command)
        {
            byte[] temp = GetListBytes(command, VDCPCommands.Next);
            ArrayList ids = new ArrayList();
            for (int i = 0; i < temp.Length; i += VDCPConstants.ID_LENGTH)
            {
                ids.Add(Encoding.ASCII.GetString(temp, i, VDCPConstants.ID_LENGTH).Trim());
            }
            return (string[])ids.ToArray(typeof(string));
        }

        private string[] GetListLong(byte[] command)
        {
            ArrayList ids = new ArrayList();
            byte[] temp = GetListBytes(command, VDCPCommands.NextV);
            for (int i = 0; i < temp.Length;)
            {
                int length = temp[i];
                ids.Add(Encoding.ASCII.GetString(temp, i + 1, length));
                i += length + 1;
            }

            return (string[])ids.ToArray(typeof(string));
        }

        #endregion

        /// <summary>
        /// Sends command and read data by count included in acknoweledge answer.
        /// </summary>
        /// <param name="command">Command to send.</param>
        /// <param name="data">Data which could be readed in case that there are data to read.</param>
        /// <param name="expectedResLength"></param>
        /// <returns>The received data.</returns>
        private byte[] SendCommand(byte[] command, byte[] data, int expectedResLength)
        {
            if (!Active)
            {
                Log.Error("VCDP Not Active");
                throw new VdcpDriverException("VdcpDriver Driver Not Active");
            }

            lock (_communicator.SyncRoot)
            {
                byte[] dataToSend = new byte[2 + command.Length + data.Length];
                dataToSend[0] = VDCPConstants.STX;
                dataToSend[1] = (byte)(command.Length + data.Length);
                Array.Copy(command, 0, dataToSend, 2, command.Length);
                Array.Copy(data, 0, dataToSend, 2 + command.Length, data.Length);

                byte[] ack = _communicator.SendAndReceiveBytes(dataToSend, 1);

                if (ack.Length != 1)
                {
                    Active = false;
                    //**throw new VdcpDriverException("VDCP device doesn't answer.");
                    Log.ErrorFormat("VDCP ACK Wrong Size: {0}", ack.Length);
                    throw new VdcpDriverException("VdcpDriver VDCP Doesnt Answer");

                }

                switch (ack[0])
                {
                    case VDCPConstants.STX:
                        {
                            Log.Info("Get STX");
                            byte[] bc = _communicator.ReceiveBytes(1);

                            if (bc.Length != 1)
                            {
                                //**throw new VdcpDriverException("Can not read answer from VDCP device.");
                                Log.ErrorFormat("VDCP BC Wrong Size: {0}", bc.Length);
                                throw new VdcpDriverException("VdcpDriver Can Not Read Answer");
                            }

                            byte[] temp = _communicator.ReceiveBytes(bc[0]);
                            int resLength = temp.Length - 2;

                            if ((expectedResLength != NoCheck) && (resLength != expectedResLength))
                            {
                                Log.ErrorFormat("VDCP Anwser Wrong Size: {0} should be {1}", resLength, expectedResLength);
                                throw new VdcpAnswerMismatchException();
                            }

                            byte[] result = new byte[resLength];
                            Array.Copy(temp, 2, result, 0, resLength);
                            Log.InfoFormat("Anwser: {0}", BitConverter.ToString(result));
                            return result;
                        }
                    case (byte)VDCP_Reply.ACK:
                        {
                            Log.Info("Get ACK");
                            return new byte[0];
                        }
                    case (byte)VDCP_Reply.NACK:
                        {
                            byte[] err = _communicator.ReceiveBytes(1);
                            if (err.Length != 1)
                            {
                                //**throw new VdcpDriverException("Can not read error from VDCP device.");
                                Log.Error("Get NACK Error");
                                throw new VdcpDriverException("VdcpDriver Can Not Read Error");
                            }
                            Log.ErrorFormat("Get NACK {0}", err[0]);
                            throw new VdcpNotAcknowledgeException(err[0]);
                        }
                    default:
                        {
                            Log.Error("Get Unknow Error");
                            throw new VdcpUnknownAnswerException();
                        }
                }
            }
        }

        private void SendCommandStd(byte[] command, byte[] data)
        {
            byte[] result = SendCommand(command, data, 0);
            if (result.Length != 0)
            {
                //**throw new VdcpDriverException("Standard command returns data.");
                throw new VdcpDriverException("VdcpDriver Command Returns Data");
            }
        }

        private void SendCommandStd(byte[] command)
        {
            SendCommandStd(command, new byte[0]);
        }

        public bool Active
        {
            get { return _communicator.Active; }
            set { _communicator.Active = value; }
        }

        #region VDCP Methods

        public void OpenPort(int port, PortSecurityMode mode)
        {
            byte[] res = SendCommand(VDCPCommands.OpenPort, new[] { (byte)port, (byte)mode }, 1);
            if (res[0] != 1)
            {
                //**throw new VdcpDriverException("Open failed.");
                throw new VdcpDriverException("VdcpDriver Open Failed");
            }
        }

        public void ClosePort(int port)
        {
            SendCommandStd(VDCPCommands.ClosePort, new[] { (byte)port });
        }

        public void SelectPort(int port)
        {
            SendCommandStd(VDCPCommands.SelectPort, new[] { (byte)port });
        }

        public void Stop()
        {
            SendCommandStd(VDCPCommands.Stop);
        }

        public void Play()
        {
            SendCommandStd(VDCPCommands.Play);
        }

        public void Record()
        {
            SendCommandStd(VDCPCommands.Record);
        }

        public void Still()
        {
            SendCommandStd(VDCPCommands.Still);
        }

        public void Continue()
        {
            SendCommandStd(VDCPCommands.Continue);
        }

        /// <summary>
        /// Prepare device to record new clip.
        /// </summary>
        /// <param name="name">Id of the clip. It has to be 8 characters long maximally.</param>
        /// <param name="frameLength">The number of frames to recording.</param>
        public void RecordInit(string name, int frameLength)
        {
            if (name.Length > VDCPConstants.ID_LENGTH)
            {
                //**throw new ArgumentException("The name longer then 8 characters is not supported.");
                throw new ArgumentException("VdcpDriver Name Longer 8 Not Supported");
            }
            SendCommandStd(
                VDCPCommands.RecordInit, ConcatArrays(GetNameData(name), _videoUtils.FramesToTimeCode(frameLength)));
        }

        public void PlayCue(string name)
        {
            if (_useLongNames)
            {
                SendCommandStd(VDCPCommands.PlayCueV, GetNameData(name));
            }
            else
            {
                SendCommandStd(VDCPCommands.PlayCue, GetNameData(name));
            }
        }

        public void PlayCueWithData(string name, int startFrame, int frameDuration)
        {
            Log.DebugFormat("PlayCueWithData in-{0} out-{1}", startFrame, frameDuration);
            if (_useLongNames)
            {
                SendCommandStd(
                    VDCPCommands.PlayCueWithDataV,
                    ConcatArrays(
                        GetNameData(name), _videoUtils.FramesToTimeCode(startFrame),
                        _videoUtils.FramesToTimeCode(frameDuration)));
            }
            else
            {
                SendCommandStd(
                    VDCPCommands.PlayCueWithData,
                    ConcatArrays(
                        GetNameData(name), _videoUtils.FramesToTimeCode(startFrame),
                        _videoUtils.FramesToTimeCode(frameDuration)));
            }
        }

        public PortStateAndFlagStatus GetStateFlagStatus()
        {
            byte[] result =
                SendCommand(VDCPCommands.PortStatusRequest, new[] { (byte)PortStatusBitmap.StateAndFlagStatus }, 3);
            return (PortStateAndFlagStatus)result[1];
        }

        public PortHwMediaStatus GetHwMediaStatus()
        {
            byte[] result =
                SendCommand(VDCPCommands.PortStatusRequest, new[] { (byte)PortStatusBitmap.HwMediaStatus }, 2);
            return (PortHwMediaStatus)result[1];
        }

        public PortErrorStatus GetErrorStatus()
        {
            byte[] result =
                SendCommand(VDCPCommands.PortStatusRequest, new[] { (byte)PortStatusBitmap.ErrorStatus }, 4);
            return (PortErrorStatus)(result[1] | result[2] << 8 | result[3] << 16);
        }

        public PortSettings GetSettingsStatus()
        {
            byte[] result =
                SendCommand(VDCPCommands.PortStatusRequest, new[] { (byte)PortStatusBitmap.Settings }, 2);
            return (PortSettings)result[1];
        }

        public int GetPosition(Sony.PositionType posType)
        {
            byte[] result = SendCommand(VDCPCommands.PositionRequest, new[] { (byte)posType }, 5);

            return _videoUtils.TimeCodeToFrames(new byte[] { result[1], result[2], result[3], result[4] });
        }

        public bool IsAlive()
        {
            if (!Active)
            {
                return false;
            }

            try
            {
                byte[] result = SendCommand(VDCPCommands.PositionRequest, new[] { (byte)PositionType.Absolute }, 5);
                return result != null && result.Length == 5;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Gets id of active clip.
        /// </summary>
        /// <returns>Id of active clip if there is no active clip returns empty string.</returns>
        public string GetActiveId()
        {
            byte[] result;

            if (_useLongNames)
            {
                result = SendCommand(VDCPCommands.ActiveIdRequestV, new byte[] { }, NoCheck);
            }
            else
            {
                result = SendCommand(VDCPCommands.ActiveIdRequest, new byte[] { }, NoCheck);
            }
            if (result.Length == 0)
            {
                return String.Empty;
            }

            return GetNameFromData(1, result).Trim();
        }

        /// <summary>
        /// Gets id of manufacturer.
        /// </summary>
        public string GetDeviceType()
        {
            byte[] result = SendCommand(VDCPCommands.DeviceTypeRequest, new byte[] { }, NoCheck);
            if (result.Length == 0)
            {
                return String.Empty;
            }

            return Encoding.ASCII.GetString(result);
        }

        public int GetIdDuration(string id)
        {
            byte[] result =
                SendCommand(
                    _useLongNames ? VDCPCommands.IdSizeRequestV : VDCPCommands.IdSizeRequest, GetNameData(id), NoCheck);
            if (result != null && result.Length == 4)
            {
                return _videoUtils.TimeCodeToFrames(result);
            }
            return 0;
        }

        /// <summary>
        /// Gets all id's of clips stored in device.
        /// </summary>
        public string[] GetIdList()
        {
            if (_useLongNames)
            {
                return GetListLong(VDCPCommands.IdListV);
            }
            else
            {
                return GetList(VDCPCommands.IdList);
            }
        }

        public string[] GetIdAddedList()
        {
            if (_useLongNames)
            {
                return GetListLong(VDCPCommands.IdAddedListV);
            }
            else
            {
                return GetList(VDCPCommands.IdAddedList);
            }
        }

        public string[] GetIdDeleteList()
        {
            if (_useLongNames)
            {
                return GetListLong(VDCPCommands.IdDeletedListV);
            }
            else
            {
                return GetList(VDCPCommands.IdDeletedList);
            }
        }

        public bool GetIdRequest(
            string id, out VdcpIdRequestStatus requestStatus, out VideoCompresionType videoCompresionType)
        {
            byte[] result =
                SendCommand(
                    _useLongNames ? VDCPCommands.IdRequestV : VDCPCommands.IdRequest, GetNameData(id), NoCheck);
            if (result.Length == 1)
            {
                requestStatus = (VdcpIdRequestStatus)result[0];
                videoCompresionType = VideoCompresionType.Default;
                return true;
            }
            else if (result.Length == 3)
            {
                requestStatus = (VdcpIdRequestStatus)(result[0] | result[1] << 8);
                videoCompresionType = (VideoCompresionType)result[2];
                return true;
            }
            else
            {
                requestStatus = VdcpIdRequestStatus.NotReadyToPlay;
                videoCompresionType = VideoCompresionType.Default;
                return false;
            }
        }

        public byte[] GetSystemStatusBytes(SystemStatusBitmap statusBitmap)
        {
            return SendCommand(VDCPCommands.SystStatusRequest, new[] { (byte)statusBitmap }, NoCheck);
        }

        public void DeferedCommand(int cmd, int frame, int sec, int min, int hour)
        {
            SendCommand(
                new byte[] { 0x40, (byte)cmd },
                new[]
                    {
                    VideoUtils.DecToBCD(frame), VideoUtils.DecToBCD(sec), VideoUtils.DecToBCD(min),
                    VideoUtils.DecToBCD(hour)
                    }, NoCheck);
        }

        #endregion
    }

    public class VDCPCommands
    {
        private VDCPCommands()
        {
        }

        public static readonly byte[] LocalDisable = new byte[] { 0x00, 0x0C };
        public static readonly byte[] LocalEnable = new byte[] { 0x00, 0x0D };
        public static readonly byte[] DeleteFromArchive = new byte[] { 0x00, 0x14 };
        public static readonly byte[] DeleteFromArchiveV = new byte[] { 0x80, 0x14 };
        public static readonly byte[] DeleteProtectedId = new byte[] { 0x00, 0x15 };
        public static readonly byte[] DeleteProtectedIdV = new byte[] { 0x80, 0x15 };
        public static readonly byte[] UndeleteProtectId = new byte[] { 0x00, 0x16 };
        public static readonly byte[] UndeleteProtectIdV = new byte[] { 0x80, 0x16 };

        public static readonly byte[] Stop = new byte[] { 0x10, 0x00 };
        public static readonly byte[] Play = new byte[] { 0x10, 0x01 };
        public static readonly byte[] Record = new byte[] { 0x10, 0x02 };
        public static readonly byte[] Freeze = new byte[] { 0x10, 0x03 };
        public static readonly byte[] Still = new byte[] { 0x10, 0x04 };
        public static readonly byte[] Step = new byte[] { 0x10, 0x05 };
        public static readonly byte[] Continue = new byte[] { 0x10, 0x06 };
        public static readonly byte[] Jog = new byte[] { 0x10, 0x07 };
        public static readonly byte[] VariPlay = new byte[] { 0x10, 0x08 };
        public static readonly byte[] Unfreeze = new byte[] { 0x10, 0x09 };
        public static readonly byte[] EEMode = new byte[] { 0x10, 0x0A };

        public static readonly byte[] RenameId = new byte[] { 0x20, 0x1D };
        public static readonly byte[] RenameIdV = new byte[] { 0x20, 0x1D };
        public static readonly byte[] PresetStdTime = new byte[] { 0x20, 0x1E };
        public static readonly byte[] NewCopy = new byte[] { 0x20, 0x1F };
        public static readonly byte[] NewCopyV = new byte[] { 0xA0, 0x1F };
        public static readonly byte[] SortMode = new byte[] { 0x20, 0x20 };
        public static readonly byte[] ClosePort = new byte[] { 0x20, 0x21 };
        public static readonly byte[] SelectPort = new byte[] { 0x20, 0x22 };
        public static readonly byte[] RecordInit = new byte[] { 0x20, 0x23 };
        public static readonly byte[] RecordInitV = new byte[] { 0xA0, 0x23 };
        public static readonly byte[] PlayCue = new byte[] { 0x20, 0x24 };
        public static readonly byte[] PlayCueV = new byte[] { 0xA0, 0x24 };
        public static readonly byte[] PlayCueWithData = new byte[] { 0x20, 0x25 };
        public static readonly byte[] PlayCueWithDataV = new byte[] { 0xA0, 0x25 };
        public static readonly byte[] DeleteId = new byte[] { 0x20, 0x26 };
        public static readonly byte[] DeleteIdV = new byte[] { 0xA0, 0x26 };
        public static readonly byte[] GetFromArchive = new byte[] { 0x20, 0x27 };
        public static readonly byte[] GetFromArchiveV = new byte[] { 0x20, 0x27 };
        public static readonly byte[] Clear = new byte[] { 0x20, 0x29 };
        public static readonly byte[] SendToArchive = new byte[] { 0x20, 0x2A };
        public static readonly byte[] ToSignalFull = new byte[] { 0x20, 0x2B };
        public static readonly byte[] RecordInitWithData = new byte[] { 0x20, 0x2C };
        public static readonly byte[] SelectLogicalDrive = new byte[] { 0x20, 0x2D };
        public static readonly byte[] SystemDeleteId = new byte[] { 0x20, 0x2E };
        public static readonly byte[] Preset = new byte[] { 0x20, 0x30 };
        public static readonly byte[] VidComprRate = new byte[] { 0x20, 0x31 };
        public static readonly byte[] AudSampleRate = new byte[] { 0x20, 0x32 };
        public static readonly byte[] AudCompRate = new byte[] { 0x20, 0x33 };
        public static readonly byte[] AudInLevel = new byte[] { 0x20, 0x34 };
        public static readonly byte[] AudOutLevel = new byte[] { 0x20, 0x35 };
        public static readonly byte[] VidComprParam = new byte[] { 0x20, 0x37 };
        public static readonly byte[] SelectOutput = new byte[] { 0x20, 0x38 };
        public static readonly byte[] SelectInput = new byte[] { 0x20, 0x39 };
        public static readonly byte[] RecordMode = new byte[] { 0x20, 0x3A };
        public static readonly byte[] SCAdjust = new byte[] { 0x20, 0x41 };
        public static readonly byte[] HPosAdjust = new byte[] { 0x20, 0x42 };
        public static readonly byte[] DiskPreroll = new byte[] { 0x20, 0x43 };
        public static readonly byte[] CopyFileTo = new byte[] { 0x20, 0x50 };
        public static readonly byte[] DeleteFileFrom = new byte[] { 0x20, 0x51 };
        public static readonly byte[] AbortCopyFileTo = new byte[] { 0x20, 0x52 };

        public static readonly byte[] OpenPort = new byte[] { 0x30, 0x01 };
        public static readonly byte[] Next = new byte[] { 0x30, 0x02 };
        public static readonly byte[] NextV = new byte[] { 0xB0, 0x02 };
        public static readonly byte[] Last = new byte[] { 0x30, 0x03 };
        public static readonly byte[] PortStatusRequest = new byte[] { 0x30, 0x05 };
        public static readonly byte[] PositionRequest = new byte[] { 0x30, 0x06 };
        public static readonly byte[] ActiveIdRequest = new byte[] { 0x30, 0x07 };
        public static readonly byte[] ActiveIdRequestV = new byte[] { 0xB0, 0x07 };
        public static readonly byte[] DeviceTypeRequest = new byte[] { 0x30, 0x08 };
        public static readonly byte[] SystStatusRequest = new byte[] { 0x30, 0x10 };
        public static readonly byte[] IdList = new byte[] { 0x30, 0x11 };
        public static readonly byte[] IdListV = new byte[] { 0xB0, 0x11 };
        public static readonly byte[] IdSizeRequest = new byte[] { 0x30, 0x14 };
        public static readonly byte[] IdSizeRequestV = new byte[] { 0xB0, 0x14 };
        public static readonly byte[] IdAddedToArch = new byte[] { 0x30, 0x15 };
        public static readonly byte[] IdRequest = new byte[] { 0x30, 0x16 };
        public static readonly byte[] IdRequestV = new byte[] { 0xB0, 0x16 };
        public static readonly byte[] ComprSettinRequest = new byte[] { 0x30, 0x17 };
        public static readonly byte[] IdAddedList = new byte[] { 0x30, 0x18 };
        public static readonly byte[] IdAddedListV = new byte[] { 0xB0, 0x18 };
        public static readonly byte[] IdDeletedList = new byte[] { 0x30, 0x19 };
        public static readonly byte[] IdDeletedListV = new byte[] { 0xB0, 0x19 };
        public static readonly byte[] MultiPortStatusReq = new byte[] { 0x30, 0x25 };

        public static readonly byte[] AbortMacro = new byte[] { 0x50, 0x60 };
        public static readonly byte[] ActiveMacroList = new byte[] { 0x50, 0x61 };
        public static readonly byte[] MacroStatus = new byte[] { 0x50, 0x62 };
        public static readonly byte[] CopyFileToMacro = new byte[] { 0x50, 0x63 };
        public static readonly byte[] GetFromArchiveMacro = new byte[] { 0x50, 0x64 };
        public static readonly byte[] SendToArchiveMacro = new byte[] { 0x50, 0x65 };
        public static readonly byte[] PrepareIdToPlay = new byte[] { 0x50, 0x66 };
        public static readonly byte[] CloseIdFromPlay = new byte[] { 0x50, 0x67 };
    }
}
