using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using BaseCommunication.TCP;
using log4net;

namespace ProtocolSCTE104
{
    public class SCTE104Cmd: IDisposable
    {
        /// <summary>
        /// The communication time out.
        /// </summary>
        private const int CommunicationTimeOut = 500;

        /// <summary>
        /// Log4Net object.
        /// </summary>
        public static ILog Log = LogManager.GetLogger("MAIN");

        /// <summary>
        /// The _sync root.
        /// </summary>
        private readonly object _syncRoot = new object();

        /// <summary>
        /// The _tcp channel.
        /// </summary>
        private readonly TcpChannel _tcpChannel = new TcpChannel(8192, Encoding.ASCII);

        /// <summary>
        /// The _active.
        /// </summary>
        private bool _active;

        /// <summary>
        /// The _remote machine.
        /// </summary>
        private string _remoteMachine = string.Empty;

        /// <summary>
        /// The _remote port.
        /// </summary>
        private int _remotePort = -1;

        /// <summary>
        /// The _sendtrys.
        /// </summary>
        private int _sendtrys = 2;

        /// <summary>
        /// The _logging.
        /// </summary>
        private bool _logging = false;

        /// <summary>
        /// The _message id counter.
        /// </summary>
        private int _messageIDCounter = 1;

        private ushort _leapSeconds = 27;

        /// <summary>
        /// Initializes a new instance of the <see cref="SCTECmd"/> class. 
        /// Constructor
        /// </summary>
        public SCTE104Cmd()
        {
            _tcpChannel.TimeOut = 10000;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SCTECmd"/> class.
        /// </summary>
        /// <param name="address">
        /// IP address.
        /// </param>
        /// <param name="port">
        /// TCP port.
        /// </param>
        public SCTE104Cmd(string address, int port)
        {
            _remoteMachine = address;
            _remotePort = port;
            _tcpChannel.TimeOut = 10000;
        }

        /// <summary>
        /// Gets or sets a value indicating whether active.
        /// </summary>
        public bool Active
        {
            get
            {
                return _active;
            }

            set
            {
                if (value != _active)
                {
                    if (value)
                    {
                        Connect();
                    }
                    else
                    {
                        Disconnect();
                    }
                }
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether logging.
        /// </summary>
        public bool Logging
        {
            get
            {
                return _logging;
            }

            set
            {
                _logging = value;
            }
        }

        /// <summary>
        /// Gets or sets the ip address.
        /// </summary>
        public string RemoteMachine
        {
            get
            {
                return _remoteMachine;
            }

            set
            {
                _remoteMachine = value;
            }
        }

        /// <summary>
        /// Gets or sets the Remote Port
        /// </summary>
        public int RemotePort
        {
            get
            {
                return _remotePort;
            }

            set
            {
                _remotePort = value;
            }
        }

        public byte AsIndex
        {
            get { return _asIndex; }
            set { _asIndex = value; }
        }

        public ushort DpiIndex
        {
            get { return _dpiIndex; }
            set { _dpiIndex = value; }
        }

        public string LastResult
        {
            get { return _lastResult; }
        }

        public ushort LeapSeconds
        {
            get { return _leapSeconds; }
            set { _leapSeconds = value; }
        }

        /// <summary>
        /// Dispose.
        /// </summary>
        public void Dispose()
        {
            Active = false;
            if (_tcpChannel != null) _tcpChannel.Dispose();

        }

        /// <summary>
        /// Get Alive/Active State
        /// </summary>
        /// <returns>
        /// True or False>.
        /// </returns>
        public bool IsAlive()
        {
            _tcpChannel.WriteBytes(null, false);
            if (Active && !_tcpChannel.IsActive())
            {
                Disconnect();
            }

            return Active;
        }

        /// <summary>
        /// Connect.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Connect Error
        /// </exception>
        private void Connect()
        {
            Disconnect();
            if (_remoteMachine == string.Empty)
            {
                Log.Error("SCTE104 No Remote Maschine");
                throw new InvalidOperationException("No Remote Maschine or Serial Port");
            }

            if (_remoteMachine != string.Empty)
            {
                if (_remotePort < 0)
                {
                    Log.Error("Invalid Remote Port");
                    throw new InvalidOperationException("Invalid Remote Port");
                }

                lock (_syncRoot)
                {
                    _tcpChannel.RemoteMachine = _remoteMachine;
                    _tcpChannel.RemotePort = _remotePort;
                    if (_tcpChannel.Connect())
                    {
                        _active = true;
                        if (!_active)
                        {
                            Disconnect();
                        }
                    }
                }
            }

        }

        /// <summary>
        /// Disconnect.
        /// </summary>
        private void Disconnect()
        {
            lock (_syncRoot)
            {
                _active = false;

                // SendDisconnectMessage();;
                _tcpChannel.Disconnect();

            }
        }

        /// <summary>
        /// Convert byte array to string.
        /// </summary>
        /// <param name="arr">
        /// Byte array.
        /// </param>
        /// <returns>
        /// Result.
        /// </returns>
        private static string ByteArrayToString(byte[] arr)
        {
            UTF8Encoding enc = new UTF8Encoding();
            return enc.GetString(arr);
        }

        /// <summary>
        /// Convert string to byte array.
        /// </summary>
        /// <param name="str">
        /// String.
        /// </param>
        /// <returns>
        /// Result.
        /// </returns>
        private static byte[] StringToByteArray(string str)
        {
            UTF8Encoding enc = new UTF8Encoding();
            return enc.GetBytes(str);
        }

        private static byte[] StringToByteArray32Fix(string str)
        {
            UTF8Encoding enc = new UTF8Encoding();
            
            byte[] d=enc.GetBytes(str);
            int c = d.Length;
            if (c > 31)
                c = 31;
            byte[] d2=new byte[32];
            for (int i = 0; i < c; i++)
            {
                d2[i] = d[i];
            }

            d2[c] = 0;

            return d2;
        }

        /// <summary>
        /// Send message.
        /// </summary>
        /// <param name="smsg">
        /// Message.
        /// </param>
        /// <returns>
        /// Success or Failed.
        /// </returns>
        private bool Send(byte[] msg)
        {
            int trysend = 0;
            byte ack;

            lock (_syncRoot)
            {
                while (trysend < _sendtrys)
                {
                    trysend++;
                    if (_tcpChannel.IsActive())
                    {
                        _messageIDCounter++;
                        if (_messageIDCounter >= 0x7fff)
                        {
                            _messageIDCounter = 1;
                        }

                        // if (Logging)
                        Log.DebugFormat("Oxtel SEND: {0}", ByteArrayToHexString(msg));
                        _tcpChannel.ClearReceiveBuffer();

                        _tcpChannel.Send(msg);
                        _tcpChannel.Flush();

                        return true;
                        
                    }
                    else
                    {
                        Log.Error("SEND: No Active");
                        _active = false;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Send Command to Oxtel Device
        /// </summary>
        /// <param name="msg">
        /// Single Oxtel Command
        /// </param>
        /// <returns>
        /// Status Response from Oxtel Devices or empty string
        /// </returns>
        public byte[] SendMessageEx(byte[] msg)
        {
            if (msg==null)
                return null;
            int trysend = 0;
            byte[] response;
            string status;

            lock (_syncRoot)
            {
                while (trysend < _sendtrys)
                {
                    trysend++;
                    if (_tcpChannel.Active)
                    {
                        _messageIDCounter++;
                        if (_messageIDCounter >= 0x7fff)
                        {
                            _messageIDCounter = 1;
                        }

                        // if (Logging)
                        Log.DebugFormat("SENDEX: {0}", ByteArrayToHexString(msg));
                        _tcpChannel.ClearReceiveBuffer();
                        _tcpChannel.Send(msg);
                        _tcpChannel.Flush();
                        response = this.ReceivePacket();
                        if (response != null && response.Length > 0)
                        {
                            return response;
                        }
                    }
                    else
                    {
                        Log.Error("SEND: No Active");
                        _active = false;
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Receive packet.
        /// </summary>
        /// <returns>
        /// Received bytes>.
        /// </returns>
        private byte[] ReceivePacket()
        {
            byte[] rbuffer = new byte[4096];
            int rcount = 0;
            int len = 255;

            if (!_tcpChannel.IsActive())
            {
                return new byte[0];
            }

            DateTime timeOut = DateTime.Now.AddMilliseconds(CommunicationTimeOut);
            while (timeOut > DateTime.Now)
            {
                byte[] s = _tcpChannel.ReadBytes(20, 1);
                if (s != null && s.Length > 0)
                {
                    rbuffer[rcount++] = s[0];
                    if (rcount == 4)
                        len = rbuffer[2]<<8|rbuffer[3];
                    if (rcount == len)
                        break;
                }
            }

            if (rcount < 1)
            {
                // if (Logging)
                Log.DebugFormat("REPLYRES: TIMEOUT");
                return null;
            }

            byte[] rert = new byte[rcount];
            Array.Copy(rbuffer, rert, rcount);
            return rert;
        }

        public static string ByteArrayToHexString(byte[] ba)
        {
            StringBuilder hex = new StringBuilder(ba.Length * 2);
            foreach (byte b in ba)
                hex.AppendFormat("{0:x2}", b);
            return hex.ToString();
        }

        private byte _asIndex = 1;
        private byte _msgNumber = 1;
        private ushort _dpiIndex = 101;

        private string _lastResult="";
        private string _lastHBTime = "";

        public enum SpliceInsertType
        {
            StartNormal=1,
            StartImmediate,
            EndNormal,
            EndImmediate,
            Cancle
        }

        public enum SegmentationType
        {
            ProgramStart = 0x10,
            ProgramEnd = 0x11,
            BreakStart = 0x22,
            BreakEnd = 0x23
        }

        private byte[] GetBytesBI(ushort value)
        {
            byte[] r = BitConverter.GetBytes(value);
            if (BitConverter.IsLittleEndian)
                r = r.Reverse().ToArray();
            return r;
        }

        private byte[] GetBytesBI(int value)
        {
            byte[] r = BitConverter.GetBytes(value);
            if (BitConverter.IsLittleEndian)
                r = r.Reverse().ToArray();
            return r;
        }
        private byte[] GetBytesBI(ulong value)
        {
            byte[] r = BitConverter.GetBytes(value);
            if (BitConverter.IsLittleEndian)
                r = r.Reverse().ToArray();
            return r;
        }
        private byte[] GetBytesBI(uint value)
        {
            byte[] r = BitConverter.GetBytes(value);
            if (BitConverter.IsLittleEndian)
                r = r.Reverse().ToArray();
            return r;
        }
        private byte[] GetBytesBI6(ulong value)
        {
            byte[] r = BitConverter.GetBytes(value);
            byte[] r2 = new byte[6];
            if (BitConverter.IsLittleEndian)
                r = r.Reverse().ToArray();

                for (int i = 0; i < 6; i++)
                r2[i] = r[i+2];
            return r2;
        }
        private byte[] GenerateMessageSingle(ushort opID, byte[] data)
        {
            ushort size = 13;
            ushort hexff =0xffff;
            if (data != null)
                size = (ushort)(data.Length + 13);
            List<byte> msg = new List<byte>();
            // opID 2
            msg.AddRange(GetBytesBI(opID));
            // Len 2
            msg.AddRange(GetBytesBI(size));
            // FIX 2x2
            msg.AddRange(GetBytesBI(hexff));
            msg.AddRange(GetBytesBI(hexff));
            // Protocoll version 1
            msg.Add(0);
            // AS Index 1
            msg.Add(_asIndex);
            // Msg Number 1
            msg.Add(_msgNumber++);
            // DPI Index 2
            msg.AddRange(GetBytesBI(_dpiIndex));
            // Data *
            if (data != null)
                msg.AddRange(data);
            return msg.ToArray();
        }

        private byte[] GenerateMessageMulti(byte msgcount, byte[] data)
        {
            ushort size = 12;
            ushort hexff = 0xffff;
            if (data != null)
                size = (ushort)(data.Length + 12);
            List<byte> msg = new List<byte>();
            // Start 2
            msg.AddRange(GetBytesBI(hexff));
            // Size 2
            msg.AddRange(GetBytesBI(size));
            //Protocoll version 1
            msg.Add(0);
            // AS Index 1
            msg.Add(_asIndex);
            // Msg Number 1
            msg.Add(_msgNumber++);
            // DPI Index 2
            msg.AddRange(GetBytesBI(_dpiIndex));
            // SCTE 35 Protocol 1
            msg.Add(0);
            // Timestamp 1-*
            msg.Add(0);
            // Msg Count 1
            msg.Add(msgcount);
            // Data *
            if (data != null)
                msg.AddRange(data);
            return msg.ToArray();
        }

        private byte[] GetTimeStanp()
        {
            List<byte> msg = new List<byte>();
            uint uTime = (uint)(DateTime.UtcNow - new DateTime(1980, 1, 6, 0, 0, 0)).TotalSeconds+LeapSeconds;
            uint uTimem = (uint)(DateTime.UtcNow.Millisecond*1000);
            msg.Add(1);
            // Second since 6.1.1980
            msg.AddRange(GetBytesBI(uTime));
            // ms
            msg.AddRange(GetBytesBI(uTimem));
            msg.RemoveRange(7,2);
            return msg.ToArray();
        }

        private void GetHBTime(byte[] data)
        {
            if (data.Length != 21)
            {
                _lastHBTime = "Unknow Time Response";
                return;
            }
            long t= data[13] << 24 | data[14]<<16| data[15] << 8 | data[16];
            DateTime d = new DateTime(1980, 1, 6, 0, 0, 0);
            d=d.AddSeconds(t);
            _lastHBTime = string.Format("Last HB Time: {0}", d);

            Log.Debug(_lastHBTime);
        }

        private bool CheckResultCode(byte[] data)
        {
            if (data.Length < 6)
            {
                _lastResult = "No Return Data";
                Log.Debug(_lastResult);
                return false;
            }
            int opid = 0;
            int resultcode = 0;
            opid = data[0] << 8 | data[1];
            resultcode = data[4] << 8 | data[5];
            if (resultcode == 100)
            {
                _lastResult = string.Format("Last Request {0} -> OK", opid);
                Log.Debug(_lastResult);
                return true;
            }
            else
            {
                _lastResult = string.Format("Last Request {0} -> Error:{1}", opid,resultcode);
                Log.Debug(_lastResult);
                return false;
            }
        }

        public bool InitRequestData()
        {
            try
            {
                byte[] ret = SendMessageEx(GenerateMessageSingle(1, null));
                return CheckResultCode(ret);
            }
            catch (Exception e)
            {
               Log.ErrorFormat("CMD Init Failed: {0}",e.Message);
            }

            return false;
        }

        public bool AliveRequestData()
        {
            try
            {
                byte[] ret = SendMessageEx(GenerateMessageSingle(3, GetTimeStanp()));
                if (ret == null)
                    return false;
                GetHBTime(ret);
                return CheckResultCode(ret);
            }
            catch (Exception e)
            {
                Log.ErrorFormat("CMD Alive Failed: {0}", e.Message);
            }

            return false;
            
        }
        #region Request Normal
        private List<byte> GenerateSpliceRequest(Scte104CmdConfig config)
        {
            List<byte> msg = new List<byte>();
            // opID 2
            ushort opID = 0x101;
            msg.AddRange(GetBytesBI(opID));
            // size 2
            ushort size = 14;
            msg.AddRange(GetBytesBI(size));
            // splice_insert_type 1
            msg.Add(config.SpliceInsertType);
            // splice_event_id 4
            msg.AddRange(GetBytesBI(config.EventID));
            // unique_program_id 2
            msg.AddRange(GetBytesBI((ushort)config.UniqueProgramID));
            // pre_roll_time 2
            msg.AddRange(GetBytesBI(config.PreRollTime));
            // break_duration 2
            msg.AddRange(GetBytesBI((ushort)config.GetDurationIn10ThSec()));
            // avail_num 1
            msg.Add(0);
            // vails_expected 1
            msg.Add(0);
            // auto_return_flag 1
            msg.Add((byte)(config.AutoReturnFlag ? 1 : 0));
            return msg;
        }

        private List<byte> GenerateSpliceNullRequest()
        {
            List<byte> msg = new List<byte>();
            // opID 2
            ushort opID = 0x102;
            msg.AddRange(GetBytesBI(opID));
            // size 2
            ushort size = 0;
            msg.AddRange(GetBytesBI(size));
            return msg;
        }

        private List<byte> GenerateTimeSignalRequest(Scte104CmdConfig config)
        {
            List<byte> msg = new List<byte>();
            //Time Signal
            // opID 2
            ushort opID = 0x0104;
            msg.AddRange(GetBytesBI(opID));
            // size 2
            ushort size = 2;
            msg.AddRange(GetBytesBI(size));
            // pre_roll_time 2
            msg.AddRange(GetBytesBI(config.PreRollTime));
            return msg;
        }

        private List<byte> GenerateComponentModeDpiRequest(List<byte> componettag,List<ushort> componentpreroll)
        {
            List<byte> msg = new List<byte>();
            int count = componettag.Count;
            if (componentpreroll.Count < count)
                count = componentpreroll.Count;
            // opID 2
            ushort opID = 0x0106;
            msg.AddRange(GetBytesBI(opID));
            // size 2
            ushort size = (ushort)(count*3);
            msg.AddRange(GetBytesBI(size));
            for (int i = 0; i < count; i++)
            {
                // component_tag 1
                msg.Add(componettag[i]);
                // component_preroll 2
                msg.AddRange(GetBytesBI(componentpreroll[i]));
            }
            
            return msg;
        }

        private List<byte> GenerateStartScheduleDownloadRequest(List<uint> provideravailid)
        {
            List<byte> msg = new List<byte>();
            int count = provideravailid.Count;
            // opID 2
            ushort opID = 0x0103;
            msg.AddRange(GetBytesBI(opID));
            // size 2
            ushort size = (ushort)(count * 4+1);
            msg.AddRange(GetBytesBI(size));
            // num_provider_avails 1
            msg.Add((byte)count);
            for (int i = 0; i < count; i++)
            {
                // provider_avail_id 4
                msg.AddRange(GetBytesBI(provideravailid[i]));
            }

            return msg;
        }

        #endregion
        #region Request Supplemental
        private List<byte> GenerateInsertSegmentationDescriptorRequest( Scte104CmdConfig config)
        {
            List<byte> msg = new List<byte>();
            //Segmentation
            // opID 2
            ushort opID = 0x010B;
            msg.AddRange(GetBytesBI(opID));
            // size 2
            ushort size = (ushort)(18 + config.SegmentationUpid.Count);
            msg.AddRange(GetBytesBI(size));
            // segmentation_event_id 4
            msg.AddRange(GetBytesBI(config.EventID));
            // segmentation_event_cancel_indicator 1
            msg.Add(config.SegmentationEventCancelIndicator);
            // break_duration 2
            msg.AddRange(GetBytesBI((ushort)config.GetDurationInSec()));
            // segmentation_upid_type 1
            msg.Add(config.SegmentationUpidType);
            if(config.SegmentationUpid.Count>0)
            {
                // segmentation_upid_length 1
                msg.Add((byte)config.SegmentationUpid.Count);
                // segmentation_upid *
                msg.AddRange(config.SegmentationUpid);
            }
            else
            {
                // segmentation_upid_length 1
                msg.Add(0);
            }
            // segmentation_type_id 1  
            msg.Add(config.SegmentationTypeID);
            // segment_num 1
            msg.Add(config.SegmentNum);
            // segments_expected 1
            msg.Add(config.SegmentsExpected);
            // duration_extension_frames 1
            msg.Add(config.DurationExtensionFrames);
            // delivery_not_restricted_flag 1
            msg.Add(config.DeliveryNotRestrictedFlag);
            // web_delivery_allowed_flag 1
            msg.Add(config.WebDeliveryAllowedFlag);
            // no_regional_blackout_flag 1
            msg.Add(config.NoRegionalBlackoutFlag);
            // archive_allowed_flag 1
            msg.Add(config.ArchiveAllowedFlag);
            // device_restrictions 1
            msg.Add(config.DeviceRestrictions);
            /* // insert_sub_segment_infog 1
            msg.Add(0);
            // sub_segment_num 1
            msg.Add(0);
            // sub_segments_expected 1
            msg.Add(0);*/
            return msg;
        }

        private List<byte> GenerateEnrytedDpiRequest(Scte104CmdConfig config)
        {
            List<byte> msg = new List<byte>();
            // opID 2
            ushort opID = 0x0107;
            msg.AddRange(GetBytesBI(opID));
            // size 2
            ushort size = 2;
            msg.AddRange(GetBytesBI(size));
            // encryption_algorithm 1
            msg.Add(0);
            // CW_index 1
            msg.Add(0);
            return msg;
        }

        private List<byte> GenerateInsertAvailDescriptorRequest(List<uint> provideravailid)
        {
            List<byte> msg = new List<byte>();
            int count = provideravailid.Count;
            // opID 2
            ushort opID = 0x010A;
            msg.AddRange(GetBytesBI(opID));
            // size 2
            ushort size = (ushort)(count * 4 + 1);
            msg.AddRange(GetBytesBI(size));
            // num_provider_avails 1
            msg.Add((byte)count);
            for (int i = 0; i < count; i++)
            {
                // provider_avail_id 4
                msg.AddRange(GetBytesBI(provideravailid[i]));
            }

            return msg;
        }

        private List<byte> GenerateInsertTierRequest(Scte104CmdConfig config)
        {
            List<byte> msg = new List<byte>();
            // opID 2
            ushort opID = 0x010F;
            msg.AddRange(GetBytesBI(opID));
            // size 2
            ushort size = 2;
            msg.AddRange(GetBytesBI(size));
            // num_provider_avails 1
            msg.AddRange(GetBytesBI(config.TierData));

            return msg;
        }

        private List<byte> GenerateInsertDtmfDescriptorRequest(byte preroll,List<byte> dtmfchar)
        {
            List<byte> msg = new List<byte>();
            int count = dtmfchar.Count;
            // opID 2
            ushort opID = 0x010A;
            msg.AddRange(GetBytesBI(opID));
            // size 2
            ushort size = (ushort)(count + 2);
            msg.AddRange(GetBytesBI(size));
            // pre-roll 1
            msg.Add((byte)preroll);
            // dtmf_length 1
            msg.Add((byte)count);
            // DTMF_char *
            msg.AddRange(dtmfchar.ToArray());

            return msg;
        }

        private List<byte> GenerateInsertTimefDescriptorRequest()
        {
            List<byte> msg = new List<byte>();
            // opID 2
            ushort opID = 0x0110;
            msg.AddRange(GetBytesBI(opID));
            // size 2
            ushort size = 12;
            msg.AddRange(GetBytesBI(size));

            ulong uTime = (uint)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0)).TotalSeconds-10-_leapSeconds;
            uint uTimem = (uint)(DateTime.UtcNow.Millisecond*1000000);

            // Second since 1.1.1970 
            // TAI_seconds 6
            msg.AddRange(GetBytesBI6(uTime));
            // TAI_ns 4
            msg.AddRange(GetBytesBI(uTimem));
            // UTC_offset 2
            ushort o = (ushort)(10 + LeapSeconds);
            msg.AddRange(GetBytesBI(o));
            return msg;
        }

        #endregion
            #region Request Control
            private List<byte> GenerateUpdateControlWordRequest(byte cwindex,ulong cwa,ulong cwb,ulong cwc)
        {
            List<byte> msg = new List<byte>();
            // opID 2
            ushort opID = 0x0301;
            msg.AddRange(GetBytesBI(opID));
            // size 2
            ushort size = 25;
            msg.AddRange(GetBytesBI(size));
            // CW_index 1
            msg.Add(cwindex);
            // CW_A 8
            msg.AddRange(GetBytesBI(cwa));
            // CW_B 8
            msg.AddRange(GetBytesBI(cwb));
            // CW_C 8
            msg.AddRange(GetBytesBI(cwc));
            return msg;
        }

        private List<byte> GenerateDeleteControlWordRequest(byte cwindex)
        {
            List<byte> msg = new List<byte>();
            // opID 2
            ushort opID = 0x0301;
            msg.AddRange(GetBytesBI(opID));
            // size 2
            ushort size = 1;
            msg.AddRange(GetBytesBI(size));
            // CW_index 1
            msg.Add(cwindex);

            return msg;
        }
        #endregion
        #region Send Commnds

        public bool GenerateMessage(Scte104CmdConfig config)
        {
            byte msgcount = 0;
            List<byte> msg = GenerateMessageI(out msgcount,config);
            byte[] ret = SendMessageEx(GenerateMessageMulti(msgcount, msg.ToArray()));
            return CheckResultCode(ret);
        }

        private List<byte> GenerateMessageI(out byte msgcount,Scte104CmdConfig config)
        {
            msgcount = 0;
            List<byte> msg = new List<byte>();
            try
            {
                if (config.CommandOrder.Contains("0x0102"))
                {
                    msg.AddRange(GenerateSpliceNullRequest());
                    msgcount++;
                }
                if (config.CommandOrder.Contains("0x0101"))
                {
                    msg.AddRange(GenerateSpliceRequest(config));
                    msgcount++;
                }
                if (config.CommandOrder.Contains("0x0104"))
                {
                    msg.AddRange(GenerateTimeSignalRequest(config));
                    msgcount++;
                }
                if (config.CommandOrder.Contains("0x010B"))
                {
                    msg.AddRange(GenerateInsertSegmentationDescriptorRequest(config));
                    msgcount++;
                }
                if (config.CommandOrder.Contains("0x0110"))
                {
                    msg.AddRange(GenerateInsertTimefDescriptorRequest());
                    msgcount++;
                }

                if (config.ExCmdConfig != null)
                {
                    byte msgcount2 = 0;
                    msg.AddRange(GenerateMessageI(out msgcount2, config.ExCmdConfig));
                    msgcount = (byte)(msgcount + msgcount2);
                }

                return msg;
            }
            catch (Exception e)
            {
                Log.ErrorFormat("CMD Generate Message Failed: {0}", e.Message);
            }
            return null;
        }

        public bool SendSpliceNullRequest()
        {
            try
            {
                List<byte> msg = GenerateSpliceNullRequest();
                byte[] ret = SendMessageEx(GenerateMessageMulti(1, msg.ToArray()));
                return CheckResultCode(ret);
            }
            catch (Exception e)
            {
                Log.ErrorFormat("CMD Splice Null Failed: {0}", e.Message);
            }

            return false;
        }

        
        public bool SendSpliceRequest(Scte104CmdConfig config)
        {
            try
            {
                List<byte> msg = GenerateSpliceRequest(config);
                byte[] ret = SendMessageEx(GenerateMessageMulti(1, msg.ToArray()));
                return CheckResultCode(ret);
            }
            catch (Exception e)
            {
                Log.ErrorFormat("CMD Splice Failed: {0}", e.Message);
            }

            return false;
        }

        public bool SendSpliceRequestTimeSegementation(Scte104CmdConfig config)
        {
            try
            {
                List<byte> msg = GenerateSpliceRequest(config);
                msg.AddRange(GenerateTimeSignalRequest(config));
                msg.AddRange(GenerateInsertSegmentationDescriptorRequest(config));
                byte[] ret = SendMessageEx(GenerateMessageMulti(3, msg.ToArray()));
                return CheckResultCode(ret);
            }
            catch (Exception e)
            {
                Log.ErrorFormat("CMD Splice Time Seq  Failed: {0}", e.Message);
            }

            return false;
        }

        public bool SendSpliceRequestSegementation(Scte104CmdConfig config )
        {
            try
            {
                List<byte> msg = GenerateSpliceRequest(config);
                msg.AddRange(GenerateInsertSegmentationDescriptorRequest(config));

                byte[] ret = SendMessageEx(GenerateMessageMulti(2, msg.ToArray()));
                return CheckResultCode(ret);
            }
            catch (Exception e)
            {
                Log.ErrorFormat("CMD Splice Seq  Failed: {0}", e.Message);
            }

            return false;
        }

        public bool SendTimeRequestSegementation(bool includesplicenull, Scte104CmdConfig config )
        {
            try
            {
                byte msgcount = 2;
                List<byte> msg = new List<byte>();
                if (includesplicenull)
                {
                    msg.AddRange(GenerateSpliceNullRequest());
                    msgcount = 3;
                }

                msg.AddRange(GenerateTimeSignalRequest(config));
                msg.AddRange(GenerateInsertSegmentationDescriptorRequest(config));
                byte[] ret = SendMessageEx(GenerateMessageMulti(msgcount, msg.ToArray()));
                return CheckResultCode(ret);
            }
            catch (Exception e)
            {
                Log.ErrorFormat("CMD Time Seq Failed: {0}", e.Message);
            }

            return false;
        }

        public bool SendSegementationRequest(Scte104CmdConfig config)
        {
            try
            {
                List<byte> msg = new List<byte>();
                msg.AddRange(GenerateSpliceNullRequest());
                msg.AddRange(GenerateInsertSegmentationDescriptorRequest(config));
                byte[] ret = SendMessageEx(GenerateMessageMulti(2, msg.ToArray()));
                return CheckResultCode(ret);
            }
            catch (Exception e)
            {
                Log.ErrorFormat("CMD Time Seq Failed: {0}", e.Message);
            }

            return false;
        }
#endregion
    }

    public class Scte104CmdConfig : ICloneable
    {
        private int _id=0;

        private string _description="Description";

        private string _commandOrder = "0x0102";
        
        // splice_event_id 4 / segmentation_event_id 4
        private uint _eventID = 0;

        // splice_insert_type 1
        private byte _spliceInsertType = 1;

        // unique_program_id 2
        private uint _uniqueProgramID = 1;

        // pre_roll_time 2
        private ushort _preRollTime = 4000;

        // auto_return_flag 1
        private bool _autoReturnFlag = true;

        // segmentation_event_cancel_indicator 1
        byte _segmentationEventCancelIndicator = 0;

        // break_duration 2
        private int _breakDuration = 0;

        // duration_extension_frames 1
        private byte _durationExtensionFrames;

        // segmentation_type_id 1 
        byte _segmentationTypeID = 0; 

        // segmentation_upid_type 1
        private byte _segmentationUpidType=0;

        // segmentation_upid *
        private List<byte> _segmentationUpid=new List<byte>();

        // segment_num 1
        private byte _segmentNum=0;

        // segments_expected 1
        private byte _segmentsExpected = 0;

        // delivery_not_restricted_flag 1
        private byte _deliveryNotRestrictedFlag = 1;

        // web_delivery_allowed_flag 1
        private byte _webDeliveryAllowedFlag = 1;

        // no_regional_blackout_flag 1
        private byte _noRegionalBlackoutFlag = 1;

        // archive_allowed_flag 1
        private byte _archiveAllowedFlag = 1;

        // device_restrictions 1
        private byte _deviceRestrictions = 3;

        // tier_data 2
        private ushort _tierData = 0xfff;

        private Scte104CmdConfig _exCmdConfig=null;

        public Scte104CmdConfig()
        {

        }

        public object Clone()
        {
            return MemberwiseClone();
        }

        public int ID
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }

        public string CommandOrder
        {
            get { return _commandOrder; }
            set { _commandOrder = value; }
        }

        public uint EventID
        {
            get { return _eventID; }
            set { _eventID = value; }
        }

        public int BreakDuration
        {
            get { return _breakDuration; }
            set { _breakDuration = value; }
        }

        public byte DurationExtensionFrames
        {
            get { return _durationExtensionFrames; }
            set { _durationExtensionFrames = value; }
        }

        //Splice Request
        public byte SpliceInsertType
        {
            get { return _spliceInsertType; }
            set { _spliceInsertType = value; }
        }

        public uint UniqueProgramID
        {
            get { return _uniqueProgramID; }
            set { _uniqueProgramID = value; }
        }

        public bool AutoReturnFlag
        {
            get { return _autoReturnFlag; }
            set { _autoReturnFlag = value; }
        }

        //Time Request
        public ushort PreRollTime
        {
            get { return _preRollTime; }
            set { _preRollTime = value; }
        }

        // Insert Segmentation
        public byte SegmentationTypeID
        {
            get { return _segmentationTypeID; }
            set { _segmentationTypeID = value; }
        }

        public byte SegmentationEventCancelIndicator
        {
            get { return _segmentationEventCancelIndicator; }
            set { _segmentationEventCancelIndicator = value; }
        }

        

        public byte SegmentationUpidType
        {
            get { return _segmentationUpidType; }
            set { _segmentationUpidType = value; }
        }

        public List<byte> SegmentationUpid
        {
            get { return _segmentationUpid; }
            set { _segmentationUpid = value; }
        }

        public byte SegmentNum
        {
            get { return _segmentNum; }
            set { _segmentNum = value; }
        }

        public byte SegmentsExpected
        {
            get { return _segmentsExpected; }
            set { _segmentsExpected = value; }
        }

        public byte DeliveryNotRestrictedFlag
        {
            get { return _deliveryNotRestrictedFlag; }
            set { _deliveryNotRestrictedFlag = value; }
        }

        public byte WebDeliveryAllowedFlag
        {
            get { return _webDeliveryAllowedFlag; }
            set { _webDeliveryAllowedFlag = value; }
        }

        public byte NoRegionalBlackoutFlag
        {
            get { return _noRegionalBlackoutFlag; }
            set { _noRegionalBlackoutFlag = value; }
        }

        public byte ArchiveAllowedFlag
        {
            get { return _archiveAllowedFlag; }
            set { _archiveAllowedFlag = value; }
        }

        public byte DeviceRestrictions
        {
            get { return _deviceRestrictions; }
            set { _deviceRestrictions = value; }
        }

        // Insert Tier Data
        public ushort TierData
        {
            get { return _tierData; }
            set { _tierData = value; }
        }

        public Scte104CmdConfig ExCmdConfig
        {
            get { return _exCmdConfig; }
            set { _exCmdConfig = value; }
        }

        public void SetDuration(int durationms, int framems = 40)
        {
            _breakDuration = durationms;
            int r = durationms - ((int)(durationms / 1000) * 1000);
            _durationExtensionFrames = (byte)(r / 40);
        }

        public int GetDurationInSec()
        {
            return _breakDuration / 1000;
        }

        public int GetDurationIn10ThSec()
        {
            return _breakDuration / 100;
        }

    }
}
