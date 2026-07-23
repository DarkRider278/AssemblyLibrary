// --------------------------------------------------------------------------------------------------------------------
// <copyright file="OxtelClient.cs" company="">
//   2020
// </copyright>
// <summary>
//   Oxtel protocol class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Text;

using BaseCommunication.Serial;
using BaseCommunication.TCP;

using log4net;

namespace ProtocolOxtel
{
    /// <summary>
    /// Oxtel protocol class.
    /// </summary>
    public partial class OxtelClient : IDisposable
    {
        /// <summary>
        /// The ack 0.
        /// </summary>
        private const byte Ack0 = 0x4;

        /// <summary>
        /// The ack 1.
        /// </summary>
        private const byte Ack1 = 0x5;

        /// <summary>
        /// The communication time out.
        /// </summary>
        private const int CommunicationTimeOut = 500;

        /// <summary>
        /// The nak.
        /// </summary>
        private const byte Nak = 0x7;

        /// <summary>
        /// The stx 0.
        /// </summary>
        private const byte Stx0 = 0x2;

        /// <summary>
        /// The stx 1.
        /// </summary>
        private const byte Stx1 = 0x3;

        /// <summary>
        /// The stx 2.
        /// </summary>
        private const byte Stx2 = 0x6;

        /// <summary>
        /// Log4Net object.
        /// </summary>
        public static ILog Log = LogManager.GetLogger("MAIN");

        /// <summary>
        /// The _lstab.
        /// </summary>
        private readonly uint[] _lstab = new uint[]
                                             {
                                                 0x0000, 0xc0c1, 0xc181, 0x0140, 0xc301, 0x03c0, 0x0280, 0xc241, 0xc601,
                                                 0x06c0, 0x0780, 0xc741, 0x0500, 0xc5c1, 0xc481, 0x0440
                                             };

        /// <summary>
        /// The _mstab.
        /// </summary>
        private readonly uint[] _mstab = new uint[]
                                             {
                                                 0x0000, 0xcc01, 0xd801, 0x1400, 0xf001, 0x3c00, 0x2800, 0xe401, 0xa001,
                                                 0x6c00, 0x7800, 0xb401, 0x5000, 0x9c01, 0x8801, 0x4400
                                             };

        /// <summary>
        /// The _serial channel.
        /// </summary>
        private readonly SerialChannel _serialChannel = new SerialChannel();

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
        /// The _baudrate.
        /// </summary>
        private int _baudrate = 19200;

        /// <summary>
        /// The _logging.
        /// </summary>
        private bool _logging = false;

        /// <summary>
        /// The _message id counter.
        /// </summary>
        private int _messageIDCounter = 1;

        /// <summary>
        /// The _mode.
        /// </summary>
        private int _mode; // 0 - OFF 1 - TCP 2 - Serial

        /// <summary>
        /// The _nextstartcode.
        /// </summary>
        private byte _nextstartcode;

        /// <summary>
        /// The _oxtelname.
        /// </summary>
        private string _oxtelname;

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
        /// The _serial port.
        /// </summary>
        private string _serialPort = string.Empty;

        /// <summary>
        /// The _tcpautomode.
        /// </summary>
        private bool _tcpautomode;

        /// <summary>
        /// Initializes a new instance of the <see cref="OxtelClient"/> class. 
        /// Constructor
        /// </summary>
        public OxtelClient()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OxtelClient"/> class.
        /// </summary>
        /// <param name="address">
        /// IP address.
        /// </param>
        /// <param name="port">
        /// TCP port.
        /// </param>
        /// <param name="tcpauto">
        /// Set Network Format on/off.
        /// </param>
        public OxtelClient(string address, int port, bool tcpauto = true)
        {
            _remoteMachine = address;
            _remotePort = port;
            _tcpautomode = tcpauto;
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
        /// Gets or sets the baudrate.
        /// </summary>
        public int Baudrate
        {
            get
            {
                return _baudrate;
            }

            set
            {
                _baudrate = value;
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
        /// Gets or sets the oxtelname.
        /// </summary>
        public string Oxtelname
        {
            get
            {
                return _oxtelname;
            }

            set
            {
                _oxtelname = value;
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

        /// <summary>
        /// Gets or sets the Serial Port
        /// </summary>
        public string SerialPort
        {
            get
            {
                return _serialPort;
            }

            set
            {
                _serialPort = value;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether TCP Network Format.
        /// </summary>
        public bool TcpAutomode
        {
            get
            {
                return _tcpautomode;
            }

            set
            {
                _tcpautomode = value;
            }
        }

        /// <summary>
        /// Replace special characters (: and ;). 
        /// </summary>
        /// <param name="str">
        /// String.
        /// </param>
        /// <returns>
        /// Result String.
        /// </returns>
        public static string ReplaceSpecial(string str)
        {
            str = str.Replace(";", "\\3B");
            str = str.Replace(":", "\\3A");
            return str;
        }

        /// <summary>
        /// Replace escaped characters (\\3B and  \\3A).
        /// </summary>
        /// <param name="str">
        /// The str.
        /// </param>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public static string ReplaceSpecialback(string str)
        {
            str = str.Replace("\\3B", ";");
            str = str.Replace("\\3A", ":");
            return str;
        }

        /// <summary>
        /// Dispose.
        /// </summary>
        public void Dispose()
        {
            Active = false;
            if (_tcpChannel != null) _tcpChannel.Dispose();
            if (_serialChannel != null) _serialChannel.Dispose();
        }

        /// <summary>
        /// Get Alive/Active State
        /// </summary>
        /// <returns>
        /// True or False>.
        /// </returns>
        public bool IsAlive()
        {
            {
                // lock (_sync_root)
                if (_mode == 1)
                {
                    _tcpChannel.WriteBytes(null, false);
                    if (Active && !_tcpChannel.IsActive())
                    {
                        Disconnect();
                    }
                }

                if (_mode == 2)
                {
                    // _serial_channel.ClearReceiveBuffer();
                    if (Active && !_serialChannel.IsActive())
                    {
                        Disconnect();
                    }
                }
            }

            return Active;
        }

        /// <summary>
        /// Send Command to Oxtel Device 
        /// </summary>
        /// <param name="smsg">
        /// Single/Multi Oxtel Command
        /// </param>
        /// <returns>
        /// True=Success
        /// False=Error
        /// </returns>
        public bool SendMessage(string smsg)
        {
            if (string.IsNullOrEmpty(smsg.Trim()))
                return true;
            bool ret = true;
            string[] msgs = smsg.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string s in msgs)
            {
                ret = ret && Send(s.Trim());
            }

            return ret;
        }

        /// <summary>
        /// Send Command to Oxtel Device
        /// </summary>
        /// <param name="smsg">
        /// Single Oxtel Command
        /// </param>
        /// <returns>
        /// Status Response from Oxtel Devices or empty string
        /// </returns>
        public string SendMessageEx(string smsg)
        {
            if (string.IsNullOrEmpty(smsg.Trim()))
                return string.Empty;
            int trysend = 0;
            byte[] msg = Buildmsg(smsg.Trim());
            byte[] response;
            string status;
            if (_mode == 1)
            {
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
                            Log.DebugFormat("Oxtel SENDEX: {0}", smsg);
                            _tcpChannel.ClearReceiveBuffer();

                            _tcpChannel.Send(msg);
                            _tcpChannel.Flush();
                            response = this.ReceivePacket();
                            if (response != null && response.Length > 0)
                            {
                                if (TcpAutomode)
                                {
                                    status = this.BuildResponse(response);

                                    // if (Logging)
                                    Log.DebugFormat("Oxtel REPLYEX: {0}", status);
                                    if (status != string.Empty)
                                    {
                                        // SetNextStartCode();
                                        return status;
                                    }
                                }

                                if (response[0] == _nextstartcode)
                                {
                                    status = this.BuildResponse(response);

                                    // if (Logging)
                                    Log.DebugFormat("Oxtel REPLYEX: {0}", status);
                                    if (status != string.Empty)
                                    {
                                        SetNextStartCode();
                                        return status;
                                    }
                                }

                                if (response[0] == Nak)
                                {
                                    // if (Logging)
                                    Log.DebugFormat("Oxtel SENDEX: NAK");
                                }
                            }
                        }
                        else
                        {
                            Log.Error("Oxtel SEND: No Active");
                            _active = false;
                        }
                    }
                }
            }
            else if (_mode == 2)
            {
                lock (_syncRoot)
                {
                    while (trysend < _sendtrys)
                    {
                        trysend++;
                        if (_serialChannel.IsActive())
                        {
                            _messageIDCounter++;
                            if (_messageIDCounter >= 0x7fff)
                            {
                                _messageIDCounter = 1;
                            }

                            // if (Logging)
                            Log.DebugFormat("Oxtel SENDEX: {0}", smsg);

                            _serialChannel.ClearReceiveBuffer();
                            _serialChannel.Send(msg);
                            _serialChannel.Flush();
                            response = this.ReceivePacket();
                            if (response != null)
                            {
                                if (response[0] == _nextstartcode)
                                {
                                    status = this.BuildResponse(response);

                                    // if (Logging)
                                    Log.DebugFormat("Oxtel REPLYEX: {0}", status);

                                    if (status != string.Empty)
                                    {
                                        SetNextStartCode();
                                        return status;
                                    }
                                }

                                if (response[0] == Nak)
                                {
                                    // if (Logging)
                                    Log.DebugFormat("Oxtel SENDEX: NAK");
                                }
                            }
                        }
                    }
                }
            }

            SetNextStartCode();
            return string.Empty;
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

        /// <summary>
        /// Generate Message.
        /// </summary>
        /// <param name="msg">
        /// Message.
        /// </param>
        /// <returns>
        /// Byte data.
        /// </returns>
        private byte[] Buildmsg(string msg)
        {
            // string tmp = ReplaceSpecial(msg);
            string tmp = msg;
            tmp = tmp + ":";
            byte[] bmsg = StringToByteArray(tmp);
            byte[] ret;
            int len = bmsg.Length;
            if (!TcpAutomode)
            {
                len = len + 3;
                ret = new byte[len];
                bmsg.CopyTo(ret, 1);
                ret[0] = _nextstartcode;
                ushort crc = GenerateCrc(ret);
                ret[ret.Length - 1] = (byte)(crc >> 8);
                ret[ret.Length - 2] = (byte)(crc & 0xff);
            }
            else
            {
                ret = new byte[len];
                bmsg.CopyTo(ret, 0);
            }

            return ret;
        }

        /// <summary>
        /// Build response.
        /// </summary>
        /// <param name="response">
        /// Response message.
        /// </param>
        /// <returns>
        /// Result.
        /// </returns>
        private string BuildResponse(byte[] response)
        {
            byte[] bmsg;
            try
            {
                if (TcpAutomode)
                {
                    bmsg = new byte[response.Length - 1];
                    Array.Copy(response, 0, bmsg, 0, response.Length - 1);
                }
                else
                {
                    if (response.Length < 5)
                        return string.Empty;
                    bmsg = new byte[response.Length - 4];
                    ushort refcrc = GenerateCrc(response);
                    ushort crc = (ushort)((response[response.Length - 1] << 8) | response[response.Length - 2]);
                    Array.Copy(response, 1, bmsg, 0, response.Length - 4);
                    if (crc != refcrc)
                    {
                        // if (Logging)
                        Log.DebugFormat("Oxtel CRC Response: {0} <-> {1}", crc, refcrc);
                        return string.Empty;
                    }
                }

                // return ReplaceSpecialback(ByteArrayToString(bmsg));
                return ByteArrayToString(bmsg);
            }
            catch (Exception e)
            {
                Log.ErrorFormat("EXC Oxtel:{0}", e.Message);
            }

            return string.Empty;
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
            if (_remoteMachine == string.Empty && _serialPort == string.Empty)
            {
                Log.Error("Oxtel No Remote Maschine or Serial Port");
                throw new InvalidOperationException("No Remote Maschine or Serial Port");
            }

            if (_serialPort != string.Empty)
            {
                lock (_syncRoot)
                {
                    _serialChannel.BaudRate = _baudrate;
                    _serialChannel.Port = _serialPort;
                    if (_serialChannel.Connect())
                    {
                        _active = true;
                        _mode = 2;
                        if (!_active)
                        {
                            Disconnect();
                        }
                    }
                }
            }
            else if (_remoteMachine != string.Empty)
            {
                if (_remotePort < 0)
                {
                    Log.Error("Oxtel Invalid Remote Port");
                    throw new InvalidOperationException("Invalid Remote Port");
                }

                lock (_syncRoot)
                {
                    _tcpChannel.RemoteMachine = _remoteMachine;
                    _tcpChannel.RemotePort = _remotePort;
                    if (_tcpChannel.Connect())
                    {
                        _active = true;

                        _mode = 1;
                        if (!_active)
                        {
                            Disconnect();
                        }
                    }
                }
            }

            _nextstartcode = Stx0;
        }

        /// <summary>
        /// Disconnect.
        /// </summary>
        private void Disconnect()
        {
            lock (_syncRoot)
            {
                _active = false;

                // SendDisconnectMessage();
                if (_mode == 1)
                {
                    // TcpAutomode = false;
                    _tcpChannel.Disconnect();
                }

                if (_mode == 2)
                {
                    _serialChannel.Disconnect();
                }

                _mode = 0;
            }
        }

        /// <summary>
        /// Generate CRC.
        /// </summary>
        /// <param name="msg">
        /// Message.
        /// </param>
        /// <returns>
        /// CRC.
        /// </returns>
        private ushort GenerateCrc(byte[] msg)
        {
            ushort crcptr = 0;
            for (int i = 1; i < (msg.Length - 2); i++)
            {
                ushort temp = (ushort)(crcptr ^ msg[i]);
                crcptr = (ushort)(_mstab[(temp >> 4) & 0xf] ^ _lstab[temp & 0xf] ^ (crcptr >> 8));
            }

            return crcptr;
        }

        /// <summary>
        /// Receive ACK.
        /// </summary>
        /// <returns>
        /// The <see cref="byte"/>.
        /// </returns>
        private byte ReceiveAck()
        {
            if (_mode == 1)
            {
                {
                    // lock (_sync_root)
                    if (!_tcpChannel.Active)
                    {
                        return 0;
                    }

                    DateTime timeOut = DateTime.Now.AddMilliseconds(CommunicationTimeOut);
                    while (timeOut > DateTime.Now)
                    {
                        byte[] s = _tcpChannel.ReadBytes(20, 1);
                        if (s != null && s.Length > 0)
                        {
                            // if(Logging)
                            Log.DebugFormat("Oxtel REPLYACK: {0}", s[0]);

                            if (s[0] == Nak || s[0] == Ack0 || s[0] == Ack1)
                                return s[0];
                        }
                    }
                }
            }
            else if (_mode == 2)
            {
                {
                    // lock (_sync_root)
                    if (!_serialChannel.IsActive())
                    {
                        return 0;
                    }

                    DateTime timeOut = DateTime.Now.AddMilliseconds(CommunicationTimeOut);
                    byte val = 0;
                    while (timeOut > DateTime.Now)
                    {
                        if (_serialChannel.ReadByte(ref val))
                        {
                            // if (Logging)
                            Log.DebugFormat("Oxtel REPLYACK: {0}", val);
                            if (val == Nak || val == Ack0 || val == Ack1)
                                return val;
                        }
                    }
                }
            }

            // if (Logging)
            Log.DebugFormat("Oxtel REPLYACK: TIMEOUT");

            return 0;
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
            bool crcl = false;
            bool crch = false;
            bool start = false;
            if (_mode == 1)
            {
                {
                    // lock (_sync_root)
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
                            if (s[0] == Stx0 || s[0] == Stx1 || TcpAutomode)
                            {
                                start = true;
                            }

                            if (start)
                            {
                                rbuffer[rcount++] = s[0];
                                if (crch)
                                {
                                    break;
                                }

                                if (crcl)
                                {
                                    crch = true;
                                }

                                if (s[0] == ':')
                                {
                                    crcl = true;
                                    if (TcpAutomode)
                                        break;
                                }
                            }
                        }
                    }
                }
            }
            else if (_mode == 2)
            {
                {
                    // lock (_sync_root)
                    if (!_serialChannel.IsActive())
                    {
                        return new byte[0];
                    }

                    DateTime timeOut = DateTime.Now.AddMilliseconds(CommunicationTimeOut);
                    byte val = 0;
                    while (timeOut > DateTime.Now)
                    {
                        if (_serialChannel.ReadByte(ref val))
                        {
                            if (val == Stx0 || val == Stx1)
                            {
                                start = true;
                            }

                            if (start)
                            {
                                rbuffer[rcount++] = val;
                                if (crch)
                                {
                                    break;
                                }

                                if (crcl)
                                {
                                    crch = true;
                                }

                                if (val == ':')
                                {
                                    crcl = true;
                                }
                            }
                        }
                    }
                }
            }

            if (rcount < 1)
            {
                // if (Logging)
                Log.DebugFormat("Oxtel REPLYRES: TIMEOUT");
                return null;
            }

            byte[] rert = new byte[rcount];
            Array.Copy(rbuffer, rert, rcount);
            return rert;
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
        private bool Send(string smsg)
        {
            int trysend = 0;
            byte[] msg = Buildmsg(smsg);
            byte ack;
            if (_mode == 1)
            {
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
                            Log.DebugFormat("Oxtel SEND: {0}", smsg);
                            _tcpChannel.ClearReceiveBuffer();

                            _tcpChannel.Send(msg);
                            _tcpChannel.Flush();
                            if (TcpAutomode)
                                return true;
                            ack = this.ReceiveAck();
                            if (ack != 0)
                            {
                                if ((ack == Ack0 && _nextstartcode == Stx0)
                                    || (ack == Ack1 && _nextstartcode == Stx1))
                                {
                                    SetNextStartCode();
                                    return true;
                                }

                                if (ack == Nak)
                                {
                                    // if (Logging)
                                    Log.DebugFormat("Oxtel SEND: NAK");
                                }
                            }
                        }
                        else
                        {
                            Log.Error("Oxtel SEND: No Active");
                            _active = false;
                        }
                    }
                }
            }
            else if (_mode == 2)
            {
                lock (_syncRoot)
                {
                    while (trysend < _sendtrys)
                    {
                        trysend++;
                        if (_serialChannel.IsActive())
                        {
                            _messageIDCounter++;
                            if (_messageIDCounter >= 0x7fff)
                            {
                                _messageIDCounter = 1;
                            }

                            // if (Logging)
                            Log.DebugFormat("Oxtel SEND: {0}", smsg);
                            _serialChannel.ClearReceiveBuffer();
                            _serialChannel.Send(msg);
                            _serialChannel.Flush();
                            ack = this.ReceiveAck();
                            if (ack != 0)
                            {
                                if ((ack == Ack0 && _nextstartcode == Stx0)
                                    || (ack == Ack1 && _nextstartcode == Stx1))
                                {
                                    SetNextStartCode();
                                    return true;
                                }

                                if (ack == Nak)
                                {
                                    // if (Logging)
                                    Log.DebugFormat("Oxtel SEND: NAK");
                                }
                            }
                        }
                    }
                }
            }

            SetNextStartCode();
            return false;
        }

        /// <summary>
        /// Set next start code.
        /// </summary>
        private void SetNextStartCode()
        {
            _nextstartcode = _nextstartcode == Stx0 ? Stx1 : Stx0;
        }
    }
}