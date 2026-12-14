using System;
using System.Collections;
using System.Text;
using System.Threading;
using BaseCommunication.Drivers.VDCP.CommandEventArgs;
using BaseCommunication.Serial;
using BaseCommunication.Summators;
using BaseCommunication.TCP;
using log4net;
using HelpUtility;

namespace BaseCommunication.Drivers.VDCP
{
    public class VDCPParser : IDisposable
    {
        public const string DefaultComPort = @"\\.\COM1";

        #region Private Members

        private IChannel _channel;
        private bool _active;
        private string _comPort = DefaultComPort;
        private int _tcpPort;
        private CommunicationChannelKind _communicationChannelKind = CommunicationChannelKind.Serial;
        private bool _threadRunning = true;
        private readonly VdcpPortList _portList = new VdcpPortList(0, 0);
        private Thread _readThread;
        private VDCP_Reply _defaultReply = VDCP_Reply.ACK;
        private readonly VdcpIdList _idList = new VdcpIdList();
        private readonly SecondComplementCheckSumator _checkSum = new SecondComplementCheckSumator(0, 0xff);
        private readonly VideoUtils _videoUtils = VideoUtils.VideoUtils25;
        private TcpChannelServer _tcpChannelServer;
        private long _storageTimeRemaining;
        private long _storageLargestBlock;
        private DiskStatus _systemDiskStatus = 0;
        private SubsytemStatus _subsytemStatus = 0;
        private byte _percentToSignalLevel;
        private int _readSleepTime = -1;
        private DateTime? _lastCommunication = new DateTime?();
        private static readonly ILog Log = LogManager.GetLogger("VDCPParser");
        private bool _receiveUnknownCommands;
        private bool _pauseSystemStatusRequest;

        #endregion

        #region Constructors

        public VDCPParser(byte inputPortCount, byte outputPortCount)
        {
            InputPortCount = inputPortCount;
            OutputPortCount = outputPortCount;
            _receiveUnknownCommands = false;
            _pauseSystemStatusRequest = false;
        }

        public VDCPParser(byte inputPortCount, byte outputPortCount, IChannel channel):this(inputPortCount, outputPortCount)
        {
            _communicationChannelKind = CommunicationChannelKind.Custom;
            _receiveUnknownCommands = true;
            this._channel = channel;
        }

        #endregion

        #region Private Methods

        private void Deactivate()
        {
            _active = false;
            _threadRunning = false;

            if (_readThread != null)
            {
                _readThread.Join();
                _readThread = null;
            }

            if (_channel != null)
            {
                _channel.Disconnect();
                if (_communicationChannelKind != CommunicationChannelKind.Custom)
                {                    
                    _channel = null;
                }                
            }

            if (_tcpChannelServer != null)
            {
                _tcpChannelServer.Active = false;
                _tcpChannelServer = null;
            }
        }

        private void Activate()
        {
            Deactivate();

            switch (_communicationChannelKind)
            {
                case CommunicationChannelKind.Serial:
                    ActivateSerial();
                    break;
                
                case CommunicationChannelKind.Tcp:
                    ActivateTcp();
                    break;
                
                default:
                    if (_channel!=null && !_channel.IsActive())
                    {
                        _channel.Connect();
                        _active = _channel.IsActive();
                    }
                    break;
            }            

            if (_active)
            {
                _threadRunning = true;
                _readThread = new Thread(new ThreadStart(ReadFnc));
                _readThread.Name = GetType().Name;
                _readThread.Start();
            }
        }

        private void ActivateTcp()
        {
            _tcpChannelServer = new TcpChannelServer(_tcpPort, Encoding.ASCII);
            _tcpChannelServer.ChannelAccepted += new ChannelAcceptedHandler(server_ChannelAccepted);
            _tcpChannelServer.Active = true;
            _active = _tcpChannelServer.Active;
            if (!_active)
            {
                _tcpChannelServer.Dispose();
                _tcpChannelServer = null;
            }
        }

        private void server_ChannelAccepted(object sender, ChannelAcceptedEventArgs e)
        {
            e.Channel.TimeOut = 200;
            _channel = e.Channel;
        }

        private void ActivateSerial()
        {
            SerialChannel serial = new SerialChannel();
            SerialVdcpSetup.Setup(serial);
            serial.Port = _comPort;
            _active = serial.Connect();
            if (!_active)
            {
                serial.Dispose();
                return;
            }
            _channel = serial;
        }

        private void OnVDCPCommand(BasicVdcpEventArgs e)
        {
            if (VDCPCommand != null)
            {
                try
                {
                    VDCPCommand(this, e);
                }
                catch (Exception ex)
                {
                    Log.Error("VdcpParser VDCP Command Event Failed: "+ex);
                }
            }
            e.SendReply();
        }

        public void SendData(byte[] data)
        {
            if (_channel == null)
            {
                return;
            }

            data = _checkSum.Count(data);
            byte[] protocol = new byte[data.Length + 2];
            data.CopyTo(protocol, 2);
            protocol[0] = VDCPConstants.STX;
            protocol[1] = (byte) (data.Length - 1);
            LogBytes("SendDate", protocol, false);
            _channel.Send(protocol);
        }

        private static void LogBytes(string message, byte[] bytes, bool insertNewLine)
        {
            StringBuilder builder = new StringBuilder();
            if (insertNewLine)
            {
                builder.AppendFormat("\n");
            }
            builder.Append(message);
            foreach (byte b in bytes)
            {
                builder.AppendFormat(" {0:X2}", b);
            }

            Log.Debug(builder.ToString());
        }

        private void SendAck()
        {
            if (_channel != null)
            {
                _channel.Send(new[] {(byte) VDCP_Reply.ACK});
                LogBytes("SendAck ", new[] {(byte) VDCP_Reply.ACK}, false);
            }
        }

        private void SendNack(VDCP_NackError nackError)
        {
            if (_channel != null)
            {
                _channel.Send(new[] {(byte) VDCP_Reply.NACK, (byte) nackError});
                LogBytes("SendNack", new[] {(byte) VDCP_Reply.NACK, (byte) nackError}, false);
            }
        }

        private void SendCurrentID(byte unitAddress, VDCP_Command cmd)
        {
            bool isLongName = VDCPUtils.IsWideNameCommand(cmd);

            byte[] data;

            if (_portList.SelectedPortInfo == null || !_portList.SelectedPortInfo.PortActive)
            {
                data = new byte[] {VDCPUtils.GetReply1(cmd, unitAddress), VDCPUtils.GetReply2(cmd), 0x00};
            }
            else
            {
                byte[] strData = VDCPUtils.GetIdNameBytes(isLongName, _portList.SelectedPortInfo.LoadedId);
                byte len = (byte) strData.Length;
                data = new byte[len + 3];
                data[0] = VDCPUtils.GetReply1(cmd, unitAddress);
                data[1] = VDCPUtils.GetReply2(cmd);
                data[2] = 0x01; //Port is Active
                Array.Copy(strData, 0, data, 3, len);
            }
            SendData(data);
        }

        private void SendListItem(byte unitAddress, VDCP_Command cmd, bool initializeList)
        {
            if (_portList.SelectedPortInfo == null)
            {
                SendNack(VDCP_NackError.Undefined);
                return;
            }

            if (initializeList)
            {
                _portList.SelectedPortInfo.InitializeTempIdList(cmd, _idList);
            }

            int remaining;
            bool isLongName = VDCPUtils.IsWideNameCommand(cmd);
            string[] idNames =
                _portList.SelectedPortInfo.PopFromTempIdList(
                    isLongName, VDCPConstants.AllowedReplayNamesByteCount, out remaining);

            ArrayList response = new ArrayList();
            response.Add(VDCPUtils.GetReply1(cmd, unitAddress));
            response.Add(VDCPUtils.GetReply2(cmd));
            response.Add((byte) ((remaining >> 8) & 0xff));
            response.Add((byte) (remaining & 0xff));
            foreach (string idName in idNames)
            {
                response.AddRange(VDCPUtils.GetIdNameBytes(isLongName, idName));
            }
            SendData((byte[]) response.ToArray(typeof (byte)));
        }

        private void SendTimeCode(byte timeCodeType, byte unitAddress)
        {
            int position = 0;
            byte[] data = new byte[7];

            data[0] = VDCPUtils.GetReply1(VDCP_Command.PositionRequest, unitAddress); //0x30
            data[1] = VDCPUtils.GetReply2(VDCP_Command.PositionRequest); //0x06
            data[2] = timeCodeType;
            if (_portList.SelectedPortInfo != null)
            {
                switch (timeCodeType)
                {
                    case 0:
                        position = _portList.SelectedPortInfo.TimeRemaining;
                        break;
                    case 1:
                        position = _portList.SelectedPortInfo.Position;
                        break;
                    case 2:
                        position = _portList.SelectedPortInfo.TimeCode;
                        break;
                }
            }
            _videoUtils.FramesToTimeCode(position).CopyTo(data, 3);
            SendData(data);
        }

        private void SendPortStatus(PortStatusBitmap statusBitmap, byte unitAddress)
        {
            byte[] statusBytes = (_portList.SelectedPortInfo == null)
                                     ? new byte[0]
                                     : _portList.SelectedPortInfo.GetStatusBytes(statusBitmap);
            byte[] response = new byte[statusBytes.Length + 3];
            response[0] = VDCPUtils.GetReply1(VDCP_Command.PortStatusRequest, unitAddress);
            response[1] = VDCPUtils.GetReply2(VDCP_Command.PortStatusRequest);
            response[2] = (byte) statusBitmap;
            Array.Copy(statusBytes, 0, response, 3, statusBytes.Length);
            SendData(response);
        }

        private void SendOpenPortReply(byte unitAddress, sbyte portNumber, VdcpOpenMode openMode)
        {
            byte[] respones = new byte[3];
            respones[0] = VDCPUtils.GetReply1(VDCP_Command.OpenPort, unitAddress);
            respones[1] = VDCPUtils.GetReply2(VDCP_Command.OpenPort);
            respones[2] = _portList.OpenPort(portNumber, openMode) ? (byte) 1 : (byte) 0;
            SendData(respones);
        }

        private void SendSelectPortReply(sbyte portNumber)
        {
            _portList.SelectPort(portNumber);
            if (_portList.SelectedPortInfo != null)
            {
                SendAck();
            }
            else
            {
                SendNack(VDCP_NackError.Undefined);
            }
        }

        private void SendClosePortReply(sbyte portNumber)
        {
            _portList.ClosePort(portNumber);
            SendAck();
        }

        private void SendIdPresent(byte unitAddress, VDCP_Command command, byte[] data)
        {
            IdRequestEventArgs e = new IdRequestEventArgs(command, data, unitAddress);
            OnVDCPCommand(e);

            byte[] response = new byte[e.DiskHandleUsed ? 6 : 5];
            response[0] = VDCPUtils.GetReply1(command, unitAddress);
            response[1] = VDCPUtils.GetReply2(command);
            response[2] = (byte) ((ushort) e.IdRequestStatus & 0xFF);
            response[3] = (byte) (((ushort) e.IdRequestStatus >> 8) & 0xFF);
            response[4] = (byte) e.VideoCompresionType;
            if (e.DiskHandleUsed)
            {
                response[5] = e.DiskHandle;
            }
            SendData(response);
            //SendData(new byte[] {0xB0, 0x96, 0x01, 0x00, 0x00});
            //#warning always present, check if ID present, LATER !!!
        }

        private void SendIdSizeRequest(byte unitAddress, VDCP_Command command, byte[] data)
        {
            IdSizeRequestEventArgs e = new IdSizeRequestEventArgs(command, data, unitAddress);
            OnVDCPCommand(e);

            byte[] response = new byte[6];
            response[0] = VDCPUtils.GetReply1(command, unitAddress);
            response[1] = VDCPUtils.GetReply2(command);
            _videoUtils.FramesToTimeCode(e.Size).CopyTo(response, 2);
            SendData(response);
        }

        private byte[] FieldsToTimeCodeEx(long fields, bool extendedQuery)
        {
            byte[] result;
            if (extendedQuery)
            {
                result = new byte[6];
                int htot = (int) (fields/_videoUtils.FramesPerHour);
                int h2 = (htot%1000000)/10000;
                int h1 = (htot%10000)/100;
                result[4] = VideoUtils.DecToBCD(h1);
                result[5] = VideoUtils.DecToBCD(h2);
            }
            else
            {
                result = new byte[4];
            }
            int h, m, s, f;
            _videoUtils.DecodeFrames((int) (fields%(_videoUtils.FramesPerHour * 100)), out h, out m, out s, out f);
            result[0] = VideoUtils.DecToBCD(f);
            result[1] = VideoUtils.DecToBCD(s);
            result[2] = VideoUtils.DecToBCD(m);
            result[3] = VideoUtils.DecToBCD(h);
            return result;
        }

        private void SendSystemStatusRequest(byte unitAddress, SystemStatusBitmap systemStatusBitmap)
        {
            ArrayList reply = new ArrayList();
            reply.Add(VDCPUtils.GetReply1(VDCP_Command.SystemStatusRequest, unitAddress));
            reply.Add(VDCPUtils.GetReply2(VDCP_Command.SystemStatusRequest));
            reply.Add((byte) systemStatusBitmap);

            if ((systemStatusBitmap & SystemStatusBitmap.SystemStatus1) != 0)
            {
                bool extendedQuery = (systemStatusBitmap & SystemStatusBitmap.Extended_SS1_SS2) ==
                                     SystemStatusBitmap.Extended_SS1_SS2;
                reply.AddRange(FieldsToTimeCodeEx(_storageTimeRemaining, extendedQuery));
                reply.AddRange(FieldsToTimeCodeEx(_storageLargestBlock, extendedQuery));
            }
            else if ((systemStatusBitmap & SystemStatusBitmap.SystemStatus2) != 0)
            {
                int storedIdsCount = _idList.Count;
                if ((systemStatusBitmap & SystemStatusBitmap.Extended_SS1_SS2) == SystemStatusBitmap.Extended_SS1_SS2)
                {
                    reply.Add((byte) (storedIdsCount >> 24));
                    reply.Add((byte) (storedIdsCount >> 16));
                }
                reply.Add((byte) (storedIdsCount >> 8));
                reply.Add((byte) (storedIdsCount));
            }
            else if ((systemStatusBitmap & SystemStatusBitmap.SystemStatus3) != 0)
            {
                reply.Add((byte) _systemDiskStatus);
            }
            else if ((systemStatusBitmap & SystemStatusBitmap.SystemStatus4) != 0)
            {
                reply.Add((byte) (_subsytemStatus));
                reply.Add((byte) ((ushort) _subsytemStatus >> 8));
            }
            else if ((systemStatusBitmap & SystemStatusBitmap.SystemStatus5) != 0)
            {
                int stdTime = (int) (DateTime.Now.TimeOfDay.Ticks/10000000*_videoUtils.FramesPerSecond);
                reply.AddRange(_videoUtils.FramesToTimeCode(stdTime));
            }
            else if ((systemStatusBitmap & SystemStatusBitmap.SystemStatus6) != 0)
            {
                reply.Add(_percentToSignalLevel);
            }

            SendData((byte[]) reply.ToArray(typeof (byte)));
            //SendData(new byte[] {0x30, 0x90, 0x02, 0x00, 0x01});
        }

        private void ClearCRC()
        {
            _channel.Receive(1);
        }

        private bool RecvCommand(out byte unitAddress, out ushort command, out byte[] data)
        {
            byte rcvByte = 0;
            int rcvWord = 0;

            if (_channel == null)
            {
                Thread.Sleep(200); // Alternative: warten bis ein Channel gesetzt wird (Event im Channel-Setter mit _channelSet.Set() setzen)
                // (Feld: private readonly ManualResetEventSlim _channelSet = new ManualResetEventSlim(false);)
                // _channelSet.Wait(200);
            }
            else
            {
                if (_channel.ReadByte(ref rcvByte))
                {
                    if (rcvByte == VDCPConstants.STX)
                    {
                        // read the byte CNT and the CMDBytes(CMD1 & CMD2)
                        if (_channel.ReadByte(ref rcvByte))
                        {
                            if (_channel.ReadWord(ref rcvWord))
                            {
                                unitAddress = (byte) ((rcvWord & 0x0f00) >> 8);
                                command = (ushort) (rcvWord & 0xf0ff);

                                // read all the command data except CMD1, CMD2 and CheckSum
                                if (rcvByte > 2)
                                {
                                    data = _channel.Receive(rcvByte - 2);
                                }
                                else
                                {
                                    data = new byte[0];
                                }

                                // clear the Checksum;
                                ClearCRC();
                                ArrayList arrayList = new ArrayList();
                                arrayList.Add((byte) 2);
                                arrayList.Add(rcvByte);
                                arrayList.Add((byte) (rcvWord >> 8));
                                arrayList.Add((byte) (rcvWord & 0xff));
                                arrayList.AddRange(data);
                                LogBytes("RecvData", (byte[]) arrayList.ToArray(typeof (byte)), true);

								_lastCommunication = DateTime.Now;
                                return true;
                            }
                        }
                    }
                }
            }
            unitAddress = 0;
            command = 0;
            data = new byte[0];
            return false;
        }

        private void ProcessCommand(byte unitAddress, ushort command, byte[] data)
        {
            switch (command)
            {
                    // Imediate commands (VDCPEventArgs)
                case (ushort) VDCP_Command.LocalDisable:
                case (ushort) VDCP_Command.LocalEnable:
                case (ushort) VDCP_Command.Stop:
                case (ushort) VDCP_Command.Play:
                case (ushort) VDCP_Command.Record:
                case (ushort) VDCP_Command.Freeze:
                case (ushort) VDCP_Command.Still:
                case (ushort) VDCP_Command.Step:
                case (ushort) VDCP_Command.Continue:
                case (ushort) VDCP_Command.Unfreeze:
                    OnVDCPCommand(
                        new BasicVdcpEventArgs((VDCP_Command) command, data, unitAddress, _defaultReply, _channel));
                    break;

                case (ushort) VDCP_Command.DeleteFromArchive:
                case (ushort) VDCP_Command.DeleteFromArchive_W:
                    OnVDCPCommand(
                        new DeleteFromArchiveEventArgs((VDCP_Command) command, data, unitAddress, _defaultReply, _channel));
                    break;

                case (ushort) VDCP_Command.DeleteProtectedId:
                case (ushort) VDCP_Command.DeleteProtectedId_W:
                case (ushort) VDCP_Command.UndeleteProtectedId:
                case (ushort) VDCP_Command.UndeleteProtectedId_W:
                    OnVDCPCommand(new IdNameEventArgs((VDCP_Command) command, data, unitAddress, _defaultReply, _channel));
                    break;

                    // Jog
                case (ushort) VDCP_Command.Jog:
                    OnVDCPCommand(
                        new VdcpJogEventArgs((VDCP_Command) command, data, unitAddress, _defaultReply, _channel));
                    break;

                    // VariPlay
                case (ushort) VDCP_Command.VariPlay:
                    OnVDCPCommand(
                        new VariPlayEventArgs((VDCP_Command) command, data, unitAddress, _defaultReply, _channel));
                    break;

                    // EEMode
                case (ushort) VDCP_Command.EEMode:
                    OnVDCPCommand(new EEModeEventArgs((VDCP_Command) command, data, unitAddress, _defaultReply, _channel));
                    break;

                    // RenameID
                case (ushort) VDCP_Command.RenameID:
                case (ushort) VDCP_Command.RenameID_W:
                    OnVDCPCommand(
                        new RenameIdEventArgs((VDCP_Command) command, data, unitAddress, _defaultReply, _channel));
                    break;

                    // Preset Std Time
                case (ushort) VDCP_Command.PresetStdTime:
                    OnVDCPCommand(
                        new PresetStdTimeEventArgs((VDCP_Command) command, data, unitAddress, _defaultReply, _channel));
                    break;

                    // Cue Play (VDCPEventArgs_Cue)
                case (ushort) VDCP_Command.PlayCue:
                case (ushort) VDCP_Command.PlayCue_W:
                    OnVDCPCommand(new CueEventArgs((VDCP_Command) command, data, unitAddress, _defaultReply, _channel));
                    break;

                    // Cue Play With Data (VDCPEventArgs_CueWithData)
                case (ushort) VDCP_Command.PlayCueWithData:
                case (ushort) VDCP_Command.PlayCueWithData_W:
                    OnVDCPCommand(
                        new CueWithDataEventArgs((VDCP_Command) command, data, unitAddress, _defaultReply, _channel));
                    break;

                    // Get position
                case (ushort) VDCP_Command.PositionRequest:
                    if (data.Length == 1 && data[0] < 3)
                    {
                        SendTimeCode(data[0], unitAddress);
                    }
                    else
                    {
                        SendNack(VDCP_NackError.Undefined);
                    }
                    break;

                    // Get port Status
                case (ushort) VDCP_Command.PortStatusRequest:
                    if (data.Length == 1)
                    {
                        SendPortStatus((PortStatusBitmap) data[0], unitAddress);
                    }
                    else
                    {
                        SendNack(VDCP_NackError.Undefined);
                    }
                    break;

                    // ID Size Request
                case (ushort) VDCP_Command.IDSizeRequest:
                case (ushort) VDCP_Command.IDSizeRequest_W:
                    SendIdSizeRequest(unitAddress, (VDCP_Command) command, data);
                    break;

                    // Get Current ID
                case (ushort) VDCP_Command.ActiveIdRequest:
                case (ushort) VDCP_Command.ActiveIdRequest_W:
                    SendCurrentID(unitAddress, (VDCP_Command) command);
                    break;

                    // Get List, AddedList, DeletedList
                case (ushort) VDCP_Command.IdList:
                case (ushort) VDCP_Command.IdList_W:
                case (ushort) VDCP_Command.IdsAddedList:
                case (ushort) VDCP_Command.IdsAddedList_W:
                case (ushort) VDCP_Command.IdsDeletedList:
                case (ushort) VDCP_Command.IdsDeletedList_W:
                    SendListItem(unitAddress, (VDCP_Command) command, true);
                    break;

                    // Next in list
                case (ushort) VDCP_Command.Next:
                case (ushort) VDCP_Command.Next_W:
                    SendListItem(unitAddress, (VDCP_Command) command, false);
                    break;

                    // Open Port
                case (ushort) VDCP_Command.OpenPort:
                    if (data.Length == 2)
                    {
                        SendOpenPortReply(unitAddress, (sbyte) data[0], (VdcpOpenMode) data[1]);
                    }
                    else
                    {
                        SendNack(VDCP_NackError.Undefined);
                    }
                    break;

                    //Select Port
                case (ushort) VDCP_Command.SelectPort:
                    if (data.Length == 1)
                    {
                        SendSelectPortReply((sbyte) data[0]);
                    }
                    else
                    {
                        SendNack(VDCP_NackError.Undefined);
                    }
                    break;

                    // Close Port
                case (ushort) VDCP_Command.ClosePort:
                    if (data.Length == 1)
                    {
                        SendClosePortReply((sbyte) data[0]);
                    }
                    else
                    {
                        SendNack(VDCP_NackError.Undefined);
                    }
                    break;

                    // ID Request
                case (ushort) VDCP_Command.IDRequest:
                case (ushort) VDCP_Command.IDRequest_W:
                    SendIdPresent(unitAddress, (VDCP_Command) command, data);
                    break;

                    // System Status Request
                case (ushort) VDCP_Command.SystemStatusRequest:
                    if (_pauseSystemStatusRequest)
                    {
                        SendNack(VDCP_NackError.Timeout);
                        break;
                    }
                    if (data.Length == 1)
                    {
                        SendSystemStatusRequest(unitAddress, (SystemStatusBitmap) data[0]);
                    }
                    else
                    {
                        SendNack(VDCP_NackError.Undefined);
                    }
                    break;

                default:
                    if (ReceiveUnknownCommands)
                    {
                        OnVDCPCommand(new CueEventArgs((VDCP_Command)command, data, unitAddress, _defaultReply, _channel));
                    }
                    else
                    {
                        if (_defaultReply == VDCP_Reply.ACK)
                        {
                            SendAck();
                        }
                        else
                        {
                            SendNack(VDCP_NackError.Undefined);
                        }
                    }
                    break;
            }
        }

        protected bool ReceiveUnknownCommands
        {
            get {
                return _receiveUnknownCommands;
            }
            set {
                _receiveUnknownCommands = value;
            }
        }

        private void ReadFnc()
        {
            while (_threadRunning)
            {
                byte[] data;
                byte unitAddress;
                ushort command;
                if (RecvCommand(out unitAddress, out command, out data))
                {
                    try
                    {
                        ProcessCommand(unitAddress, command, data);
                    }
                    catch (Exception e)
                    {
                        Log.Error("VdcpParser Error: "+e);
                    }
                }
                else
                {
                    if (ReadSleepTime>0)
                        Thread.Sleep(ReadSleepTime); // Alternative: auf Daten warten statt pollen, dann beendet Deactivate schneller
                        // _dataAvailable.Wait(ReadSleepTime); (Feld: ManualResetEventSlim, wird vom Channel beim Empfang gesetzt und beim Beenden)
                }
            }
        }

        #endregion

        #region Public Events

        public event BasicVdcpHandler VDCPCommand;

        #endregion

        #region Public Properties

        public string ComPort
        {
            get { return _comPort; }
            set { _comPort = value; }
        }

        public VDCP_Reply DefaultReply
        {
            get { return _defaultReply; }
            set { _defaultReply = value; }
        }

        public bool Active
        {
            get { return _active; }
            set
            {
                if (value == Active)
                {
                    return;
                }

                if (value)
                {
                    Activate();
                }
                else
                {
                    Deactivate();
                }
            }
        }

        public byte InputPortCount
        {
            get { return _portList.InputPortCount; }
            set { _portList.InputPortCount = value; }
        }

        public byte OutputPortCount
        {
            get { return _portList.OutputPortCount; }
            set { _portList.OutputPortCount = value; }
        }

        public int TcpPort
        {
            get { return _tcpPort; }
            set { _tcpPort = value; }
        }

        public CommunicationChannelKind CommunicationChannelKind
        {
            get { return _communicationChannelKind; }
            set { _communicationChannelKind = value; }
        }

        
        public int ReadSleepTime
        {
            get { return _readSleepTime; }
            set { _readSleepTime = value; }
        }

        #endregion

        public VDCPPortInfo GetInputPort(byte index)
        {
            return _portList.GetInputPort(index);
        }

        public VDCPPortInfo GetOutputPort(byte index)
        {
            return _portList.GetOutputPort(index);
        }

        public void AddId(string idName)
        {
            _idList.AddId(idName);
            _portList.AddId(idName);
            _portList.SetPortHwMediaStatus(PortHwMediaStatus.IdsAdded, 0);
        }

        public void DeleteId(string idName)
        {
            _idList.DeleteId(idName);
            _portList.DeleteId(idName);
            _portList.SetPortHwMediaStatus(PortHwMediaStatus.IdsDeleted, 0);
        }

        public void AddIdRange(string[] idNames)
        {
            _idList.AddIdRange(idNames);
            _portList.AddIdRange(idNames);
            _portList.SetPortHwMediaStatus(PortHwMediaStatus.IdsAdded, 0);
        }

        public void DeleteIdRange(string[] idNames)
        {
            _idList.DeleteIdRange(idNames);
            _portList.DeleteIdRange(idNames);
            _portList.SetPortHwMediaStatus(PortHwMediaStatus.IdsDeleted, 0);
        }

        #region IDisposable Members

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Deactivate();
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        ~VDCPParser()
        {
            Dispose(false);
        }


        #endregion

        public long StorageTimeRemaining
        {
            get { return _storageTimeRemaining; }
            set { _storageTimeRemaining = value; }
        }

        public long StorageLargestBlock
        {
            get { return _storageLargestBlock; }
            set { _storageLargestBlock = value; }
        }

        public DiskStatus SystemDiskStatus
        {
            get { return _systemDiskStatus; }
            set { _systemDiskStatus = value; }
        }

        public SubsytemStatus SubsytemStatus
        {
            get { return _subsytemStatus; }
            set { _subsytemStatus = value; }
        }

        public byte PercentToSignalLevel
        {
            get { return _percentToSignalLevel; }
            set { _percentToSignalLevel = value; }
        }

        public VDCPPortInfo SelectedPortInfo
        {
            get { return _portList.SelectedPortInfo; }
        }


    public DateTime? LastCommunication
    {
      get { return _lastCommunication; }
    }

    public bool PauseSystemStatusRequest
    {
        get { return _pauseSystemStatusRequest; }
        set { _pauseSystemStatusRequest = value; }
    }
    }
}