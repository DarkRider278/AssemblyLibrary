using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Xml.Serialization;

namespace BaseCommunication.Serial
{
    /// <summary>
    /// Parity settings
    /// </summary>
    public enum Parity
    {
        /// <summary>
        /// Characters do not have a parity bit.
        /// </summary>
        None = 0,
        /// <summary>
        /// If there are an odd number of 1s in the data bits, the parity bit is 1.
        /// </summary>
        Odd = 1,
        /// <summary>
        /// If there are an even number of 1s in the data bits, the parity bit is 1.
        /// </summary>
        Even = 2,
        /// <summary>
        /// The parity bit is always 1.
        /// </summary>
        Mark = 3,
        /// <summary>
        /// The parity bit is always 0.
        /// </summary>
        Space = 4
    } ;

    /// <summary>
    /// Stop bit settings
    /// </summary>
    public enum StopBits
    {
        /// <summary>
        /// Line is asserted for 1 bit duration at end of each character
        /// </summary>
        One = 0,
        /// <summary>
        /// Line is asserted for 1.5 bit duration at end of each character
        /// </summary>
        OnePointFive = 1,
        /// <summary>
        /// Line is asserted for 2 bit duration at end of each character
        /// </summary>
        Two = 2
    } ;

    /// <summary>
    /// Uses for RTS or DTR pins
    /// </summary>
    public enum HsOutput
    {
        /// <summary>
        /// Pin is asserted when this station is able to receive data.
        /// </summary>
        Handshake = 2,
        /// <summary>
        /// Pin is asserted when this station is transmitting data (RTS on NT, 2000 or XP only).
        /// </summary>
        Gate = 3,
        /// <summary>
        /// Pin is asserted when this station is online (port is open).
        /// </summary>
        Online = 1,
        /// <summary>
        /// Pin is never asserted.
        /// </summary>
        None = 0
    } ;

    /// <summary>
    /// Standard handshake methods
    /// </summary>
    public enum Handshake
    {
        /// <summary>
        /// No handshaking
        /// </summary>
        None,
        /// <summary>
        /// Software handshaking using Xon / Xoff
        /// </summary>
        XonXoff,
        /// <summary>
        /// Hardware handshaking using CTS / RTS
        /// </summary>
        CtsRts,
        /// <summary>
        /// Hardware handshaking using DSR / DTR
        /// </summary>
        DsrDtr
    }

    /// <summary>
    /// Lowest level Com driver handling all Win32 API calls and processing send and receive in terms of
    /// individual bytes. Used as a base class for higher level drivers.
    /// </summary>
    public abstract class CommBase : IDisposable
    {
        private IntPtr _hPort;
        private IntPtr _ptrUwo = IntPtr.Zero;
        private Thread _rxThread;
        private bool _online;
        private bool _auto;
        private bool _checkSends = true;
        private Exception _rxException;
        private bool _rxExceptionReported;
        private int _writeCount;
        private readonly ManualResetEvent _writeEvent = new ManualResetEvent(false);
        //JH 1.2: Added below to improve robustness of thread start-up.
        private readonly ManualResetEvent _startEvent = new ManualResetEvent(false);
        private int _stateRts = 2;
        private int _stateDtr = 2;
        private int _stateBrk = 2;
        //JH 1.3: Added to support the new congestion detection scheme (following two lines):
        private readonly bool[] _empty = new bool[1];
        private bool _dataQueued;

        /// <summary>
        /// Set the public fields to supply settings to CommBase.
        /// </summary>
        public class CommBaseSettings
        {
            /// <summary>
            /// Port Name (default: "COM1:")
            /// </summary>
            public string Port = "COM1:";

            /// <summary>
            /// Baud Rate (default: 2400) unsupported rates will throw "Bad settings"
            /// </summary>
            public int BaudRate = 2400;

            /// <summary>
            /// The parity checking scheme (default: none)
            /// </summary>
            public Parity Parity = Parity.None;

            /// <summary>
            /// Number of databits 1..8 (default: 8) unsupported values will throw "Bad settings"
            /// </summary>
            public int DataBits = 8;

            /// <summary>
            /// Number of stop bits (default: one)
            /// </summary>
            public StopBits StopBits = StopBits.One;

            /// <summary>
            /// If true, transmission is halted unless CTS is asserted by the remote station (default: false)
            /// </summary>
            public bool TxFlowCts;

            /// <summary>
            /// If true, transmission is halted unless DSR is asserted by the remote station (default: false)
            /// </summary>
            public bool TxFlowDsr;

            /// <summary>
            /// If true, transmission is halted when Xoff is received and restarted when Xon is received (default: false)
            /// </summary>
            public bool TxFlowX;

            /// <summary>
            /// If false, transmission is suspended when this station has sent Xoff to the remote station (default: true)
            /// Set false if the remote station treats any character as an Xon.
            /// </summary>
            public bool TxWhenRxXoff = true;

            /// <summary>
            /// If true, received characters are ignored unless DSR is asserted by the remote station (default: false)
            /// </summary>
            public bool RxGateDsr;

            /// <summary>
            /// If true, Xon and Xoff characters are sent to control the data flow from the remote station (default: false)
            /// </summary>
            public bool RxFlowX;

            /// <summary>
            /// Specifies the use to which the RTS output is put (default: none)
            /// </summary>
            public HsOutput UseRts = HsOutput.None;

            /// <summary>
            /// Specidies the use to which the DTR output is put (default: none)
            /// </summary>
            public HsOutput UseDtr = HsOutput.None;

            /// <summary>
            /// The character used to signal Xon for X flow control (default: DC1)
            /// </summary>
            public ASCII XonChar = ASCII.DC1;

            /// <summary>
            /// The character used to signal Xoff for X flow control (default: DC3)
            /// </summary>
            public ASCII XoffChar = ASCII.DC3;

            //JH 1.2: Next two defaults changed to 0 to use new defaulting mechanism dependant on queue size.
            /// <summary>
            /// The number of free bytes in the reception queue at which flow is disabled
            /// (Default: 0 = Set to 1/10th of actual rxQueue size)
            /// </summary>
            public readonly int RxHighWater = 0;

            /// <summary>
            /// The number of bytes in the reception queue at which flow is re-enabled
            /// (Default: 0 = Set to 1/10th of actual rxQueue size)
            /// </summary>
            public readonly int RxLowWater = 0;

            /// <summary>
            /// Multiplier. Max time for Send in ms = (Multiplier * Characters) + Constant
            /// (default: 0 = No timeout)
            /// </summary>
            public int SendTimeoutMultiplier = 0;

            /// <summary>
            /// Constant.  Max time for Send in ms = (Multiplier * Characters) + Constant (default: 0)
            /// </summary>
            public int SendTimeoutConstant = 0;

            /// <summary>
            /// Requested size for receive queue (default: 0 = use operating system default)
            /// </summary>
            public int RxQueue = 0;

            /// <summary>
            /// Requested size for transmit queue (default: 0 = use operating system default)
            /// </summary>
            public int TxQueue = 0;

            /// <summary>
            /// If true, the port will automatically re-open on next send if it was previously closed due
            /// to an error (default: false)
            /// </summary>
            public bool AutoReopen = false;

            /// <summary>
            /// If true, subsequent Send commands wait for completion of earlier ones enabling the results
            /// to be checked. If false, errors, including timeouts, may not be detected, but performance
            /// may be better.
            /// </summary>
            public bool CheckAllSends = true;

            /// <summary>
            /// Pre-configures settings for most modern devices: 8 databits, 1 stop bit, no parity and
            /// one of the common handshake protocols. Change individual settings later if necessary.
            /// </summary>
            /// <param name="port">The port to use (i.e. "COM1:")</param>
            /// <param name="baud">The baud rate</param>
            /// <param name="hs">The handshake protocol</param>
            public void SetStandard(string port, int baud, Handshake hs)
            {
                DataBits = 8;
                StopBits = StopBits.One;
                Parity = Parity.None;
                Port = port;
                BaudRate = baud;
                switch (hs)
                {
                    case Handshake.None:
                        TxFlowCts = false;
                        TxFlowDsr = false;
                        TxFlowX = false;
                        RxFlowX = false;
                        UseRts = HsOutput.Online;
                        UseDtr = HsOutput.Online;
                        TxWhenRxXoff = true;
                        RxGateDsr = false;
                        break;
                    case Handshake.XonXoff:
                        TxFlowCts = false;
                        TxFlowDsr = false;
                        TxFlowX = true;
                        RxFlowX = true;
                        UseRts = HsOutput.Online;
                        UseDtr = HsOutput.Online;
                        TxWhenRxXoff = true;
                        RxGateDsr = false;
                        XonChar = ASCII.DC1;
                        XoffChar = ASCII.DC3;
                        break;
                    case Handshake.CtsRts:
                        TxFlowCts = true;
                        TxFlowDsr = false;
                        TxFlowX = false;
                        RxFlowX = false;
                        UseRts = HsOutput.Handshake;
                        UseDtr = HsOutput.Online;
                        TxWhenRxXoff = true;
                        RxGateDsr = false;
                        break;
                    case Handshake.DsrDtr:
                        TxFlowCts = false;
                        TxFlowDsr = true;
                        TxFlowX = false;
                        RxFlowX = false;
                        UseRts = HsOutput.Online;
                        UseDtr = HsOutput.Handshake;
                        TxWhenRxXoff = true;
                        RxGateDsr = false;
                        break;
                }
            }

            /// <summary>
            /// Save the object in XML format to a stream
            /// </summary>
            /// <param name="s">Stream to save the object to</param>
            public void SaveAsXml(Stream s)
            {
                XmlSerializer sr = new XmlSerializer(GetType());
                sr.Serialize(s, this);
            }

            /// <summary>
            /// Create a new CommBaseSettings object initialised from XML data
            /// </summary>
            /// <param name="s">Stream to load the XML from</param>
            /// <returns>CommBaseSettings object</returns>
            public static CommBaseSettings LoadFromXml(Stream s)
            {
                return LoadFromXml(s, typeof (CommBaseSettings));
            }

            /// <summary>
            /// Create a new object loading members from the stream in XML format.
            /// Derived class should call this from a static method i.e.:
            /// return (ComDerivedSettings)LoadFromXML(s, typeof(ComDerivedSettings));
            /// </summary>
            /// <param name="s">Stream to load the object from</param>
            /// <param name="t">Type of the derived object</param>
            /// <returns></returns>
            protected static CommBaseSettings LoadFromXml(Stream s, Type t)
            {
                XmlSerializer sr = new XmlSerializer(t);
                try
                {
                    return (CommBaseSettings) sr.Deserialize(s);
                }
                catch
                {
                    return null;
                }
            }
        }

        //JH 1.3: Corrected STH -> STX (Thanks - Johan Thelin!)
        /// <summary>
        /// Byte type with enumeration constants for ASCII control codes.
        /// </summary>
        // ReSharper disable InconsistentNaming
        public enum ASCII : byte
        {
            NULL = 0x00,
            SOH = 0x01,
            STX = 0x02,
            ETX = 0x03,
            EOT = 0x04,
            ENQ = 0x05,
            ACK = 0x06,
            BELL = 0x07,
            BS = 0x08,
            HT = 0x09,
            LF = 0x0A,
            VT = 0x0B,
            FF = 0x0C,
            CR = 0x0D,
            SO = 0x0E,
            SI = 0x0F,
            DC1 = 0x11,
            DC2 = 0x12,
            DC3 = 0x13,
            DC4 = 0x14,
            NAK = 0x15,
            SYN = 0x16,
            ETB = 0x17,
            CAN = 0x18,
            EM = 0x19,
            SUB = 0x1A,
            ESC = 0x1B,
            FS = 0x1C,
            GS = 0x1D,
            RS = 0x1E,
            US = 0x1F,
            SP = 0x20,
            DEL = 0x7F
        }
        // ReSharper restore InconsistentNaming
        //JH 1.3: Added AltName function, PortStatus enum and IsPortAvailable function.

        /// <summary>
        /// Returns the alternative name of a com port i.e. \\.\COM1 for COM1:
        /// Some systems require this form for double or more digit com port numbers.
        /// </summary>
        /// <param name="s">Name in form COM1 or COM1:</param>
        /// <returns>Name in form \\.\COM1</returns>
        private string AltName(string s)
        {
            s = s.Trim();
            if (s.EndsWith(":"))
            {
                s = s.Substring(0, s.Length - 1);
            }
            if (s.StartsWith(@"\"))
            {
                return s;
            }
            return @"\\.\" + s;
        }

        /// <summary>
        /// Availability status of a port
        /// </summary>
        public enum PortStatus
        {
            /// <summary>
            /// Port exists but is unavailable (may be open to another program)
            /// </summary>
            Unavailable = 0,
            /// <summary>
            /// Available for use
            /// </summary>
            Available = 1,
            /// <summary>
            /// Port does not exist
            /// </summary>
            Absent = -1
        }

        /// <summary>
        /// Tests the availability of a named comm port.
        /// </summary>
        /// <param name="s">Name of port</param>
        /// <returns>Availability of port</returns>
        public PortStatus IsPortAvailable(string s)
        {
            IntPtr h;

            h =
                Win32Com.CreateFile(
                    s, Win32Com.GenericRead | Win32Com.GenericWrite, 0, IntPtr.Zero, Win32Com.OpenExisting,
                    Win32Com.FileFlagOverlapped, IntPtr.Zero);
            if (h == (IntPtr) Win32Com.InvalidHandleValue)
            {
                if (Marshal.GetLastWin32Error() == Win32Com.ErrorAccessDenied)
                {
                    return PortStatus.Unavailable;
                }
                else
                {
                    //JH 1.3: Automatically try AltName if supplied name fails:
                    h =
                        Win32Com.CreateFile(
                            AltName(s), Win32Com.GenericRead | Win32Com.GenericWrite, 0, IntPtr.Zero,
                            Win32Com.OpenExisting, Win32Com.FileFlagOverlapped, IntPtr.Zero);
                    if (h == (IntPtr) Win32Com.InvalidHandleValue)
                    {
                        if (Marshal.GetLastWin32Error() == Win32Com.ErrorAccessDenied)
                        {
                            return PortStatus.Unavailable;
                        }
                        else
                        {
                            return PortStatus.Absent;
                        }
                    }
                }
            }
            Win32Com.CloseHandle(h);
            return PortStatus.Available;
        }

        /// <summary>
        /// Opens the com port and configures it with the required settings
        /// </summary>
        /// <returns>false if the port could not be opened</returns>
        public bool Open()
        {
            Win32Com.Dcb portDcb = new Win32Com.Dcb();
            Win32Com.Commtimeouts commTimeouts = new Win32Com.Commtimeouts();
            Win32Com.Overlapped wo = new Win32Com.Overlapped();

            if (_online)
            {
                return false;
            }
            var cs = CommSettings();

            _hPort =
                Win32Com.CreateFile(
                    cs.Port, Win32Com.GenericRead | Win32Com.GenericWrite, 0, IntPtr.Zero, Win32Com.OpenExisting,
                    Win32Com.FileFlagOverlapped, IntPtr.Zero);
            if (_hPort == (IntPtr) Win32Com.InvalidHandleValue)
            {
                if (Marshal.GetLastWin32Error() == Win32Com.ErrorAccessDenied)
                {
                    return false;
                }
                else
                {
                    //JH 1.3: Try alternative name form if main one fails:
                    _hPort =
                        Win32Com.CreateFile(
                            AltName(cs.Port), Win32Com.GenericRead | Win32Com.GenericWrite, 0, IntPtr.Zero,
                            Win32Com.OpenExisting, Win32Com.FileFlagOverlapped, IntPtr.Zero);
                    if (_hPort == (IntPtr) Win32Com.InvalidHandleValue)
                    {
                        if (Marshal.GetLastWin32Error() == Win32Com.ErrorAccessDenied)
                        {
                            return false;
                        }
                        else
                        {
                            //**throw new CommPortException("Port Open Failure");
                            throw new CommPortException("CommBase_PortOpenFailure");
                        }
                    }
                }
            }

            _online = true;

            //JH1.1: Changed from 0 to "magic number" to give instant return on ReadFile:
            commTimeouts.ReadIntervalTimeout = Win32Com.Maxdword;
            commTimeouts.ReadTotalTimeoutConstant = 0;
            commTimeouts.ReadTotalTimeoutMultiplier = 0;

            //JH1.2: 0 does not seem to mean infinite on non-NT platforms, so default it to 10
            //seconds per byte which should be enough for anyone.
            if (cs.SendTimeoutMultiplier == 0)
            {
                if (Environment.OSVersion.Platform == PlatformID.Win32NT)
                {
                    commTimeouts.WriteTotalTimeoutMultiplier = 0;
                }
                else
                {
                    commTimeouts.WriteTotalTimeoutMultiplier = 10000;
                }
            }
            else
            {
                commTimeouts.WriteTotalTimeoutMultiplier = (uint) cs.SendTimeoutMultiplier;
            }
            commTimeouts.WriteTotalTimeoutConstant = (uint) cs.SendTimeoutConstant;

            portDcb.Init(
                ((cs.Parity == Parity.Odd) || (cs.Parity == Parity.Even)), cs.TxFlowCts, cs.TxFlowDsr, (int) cs.UseDtr,
                cs.RxGateDsr, !cs.TxWhenRxXoff, cs.TxFlowX, cs.RxFlowX, (int) cs.UseRts);
            portDcb.BaudRate = cs.BaudRate;
            portDcb.ByteSize = (byte) cs.DataBits;
            portDcb.Parity = (byte) cs.Parity;
            portDcb.StopBits = (byte) cs.StopBits;
            portDcb.XoffChar = (byte) cs.XoffChar;
            portDcb.XonChar = (byte) cs.XonChar;
            if ((cs.RxQueue != 0) || (cs.TxQueue != 0))
            {
                //**if (!Win32Com.SetupComm(hPort, (uint) cs.rxQueue, (uint) cs.txQueue)) ThrowException("Bad queue settings");
                if (!Win32Com.SetupComm(_hPort, (uint) cs.RxQueue, (uint) cs.TxQueue))
                {
                    ThrowException("CommBase_BadQueueSettings");
                }
            }

            //JH 1.2: Defaulting mechanism for handshake thresholds - prevents problems of setting specific
            //defaults which may violate the size of the actually granted queue. If the user specifically sets
            //these values, it's their problem!
            if ((cs.RxLowWater == 0) || (cs.RxHighWater == 0))
            {
                Win32Com.Commprop cp;
                if (!Win32Com.GetCommProperties(_hPort, out cp))
                {
                    cp.dwCurrentRxQueue = 0;
                }
                if (cp.dwCurrentRxQueue > 0)
                {
                    //If we can determine the queue size, default to 1/10th, 8/10ths, 1/10th.
                    //Note that HighWater is measured from top of queue.
                    portDcb.XoffLim = portDcb.XonLim = (short) ((int) cp.dwCurrentRxQueue/10);
                }
                else
                {
                    //If we do not know the queue size, set very low defaults for safety.
                    portDcb.XoffLim = portDcb.XonLim = 8;
                }
            }
            else
            {
                portDcb.XoffLim = (short) cs.RxHighWater;
                portDcb.XonLim = (short) cs.RxLowWater;
            }

            //**if (!Win32Com.SetCommState(hPort, ref PortDCB)) ThrowException("Bad com settings");
            //**if (!Win32Com.SetCommTimeouts(hPort, ref CommTimeouts)) ThrowException("Bad timeout settings");
            if (!Win32Com.SetCommState(_hPort, ref portDcb))
            {
                ThrowException("CommBase_BadComSettings");
            }
            if (!Win32Com.SetCommTimeouts(_hPort, ref commTimeouts))
            {
                ThrowException("CommBase_BadTimeoutSettings");
            }

            _stateBrk = 0;
            if (cs.UseDtr == HsOutput.None)
            {
                _stateDtr = 0;
            }
            if (cs.UseDtr == HsOutput.Online)
            {
                _stateDtr = 1;
            }
            if (cs.UseRts == HsOutput.None)
            {
                _stateRts = 0;
            }
            if (cs.UseRts == HsOutput.Online)
            {
                _stateRts = 1;
            }

            _checkSends = cs.CheckAllSends;
            wo.Offset = 0;
            wo.OffsetHigh = 0;
            if (_checkSends)
            {
#pragma warning disable 618
                wo.hEvent = _writeEvent.Handle;
#pragma warning restore 618
            }
            else
            {
                wo.hEvent = IntPtr.Zero;
            }

            _ptrUwo = Marshal.AllocHGlobal(Marshal.SizeOf(wo));

            Marshal.StructureToPtr(wo, _ptrUwo, true);
            _writeCount = 0;
            //JH1.3:
            lock (_empty)
            {
                _empty[0] = true;
            }
            _dataQueued = false;

            _rxException = null;
            _rxExceptionReported = false;
            _rxThread = new Thread(ReceiveThread)
            {
                Name = "CommBaseRx", Priority = ThreadPriority.AboveNormal
            };
            _rxThread.Start();

            //JH1.2: More robust thread start-up wait.
            _startEvent.WaitOne(500, false);

            _auto = false;
            if (AfterOpen())
            {
                _auto = cs.AutoReopen;
                return true;
            }
            else
            {
                Close();
                return false;
            }
        }

        /// <summary>
        /// Closes the com port.
        /// </summary>
        public void Close()
        {
            if (_online)
            {
                _auto = false;
                BeforeClose(false);
                InternalClose();
                _rxException = null;
            }
        }

        private void InternalClose()
        {
            Win32Com.CancelIo(_hPort);
            if (_rxThread != null)
            {
                _rxThread.Abort();
                //JH 1.3: Improve robustness of Close in case were followed by Open:
                _rxThread.Join(100);
                _rxThread = null;
            }
            Win32Com.CloseHandle(_hPort);
            if (_ptrUwo != IntPtr.Zero)
            {
                Marshal.FreeHGlobal(_ptrUwo);
            }
            _stateRts = 2;
            _stateDtr = 2;
            _stateBrk = 2;
            _online = false;
        }

        /// <summary>
        /// For IDisposable
        /// </summary>
        public void Dispose()
        {
            Close();
        }

        /// <summary>
        /// Destructor (just in case)
        /// </summary>
        ~CommBase()
        {
            Close();
        }

        /// <summary>
        /// True if online.
        /// </summary>
        public bool Online
        {
            get
            {
                if (!_online)
                {
                    return false;
                }
                else
                {
                    return CheckOnline();
                }
            }
        }

        /// <summary>
        /// Block until all bytes in the queue have been transmitted.
        /// </summary>
        public void Flush()
        {
            CheckOnline();
            CheckResult();
        }

        /// <summary>
        /// Use this to throw exceptions in derived classes. Correctly handles threading issues
        /// and closes the port if necessary.
        /// </summary>
        /// <param name="reason">Description of fault</param>
        protected void ThrowException(string reason)
        {
            if (Thread.CurrentThread == _rxThread)
            {
                throw new CommPortException(reason);
            }
            else
            {
                if (_online)
                {
                    BeforeClose(true);
                    InternalClose();
                }
                if (_rxException == null)
                {
                    throw new CommPortException(reason);
                }
                else
                {
                    throw new CommPortException(_rxException);
                }
            }
        }

        /// <summary>
        /// Queues bytes for transmission. 
        /// </summary>
        /// <param name="tosend">Array of bytes to be sent</param>
        protected void Send(byte[] tosend)
        {
            CheckOnline();
            CheckResult();
            _writeCount = tosend.GetLength(0);
            if (Win32Com.WriteFile(_hPort, tosend, (uint) _writeCount, out var sent, _ptrUwo))
            {
                _writeCount -= (int) sent;
            }
            else
            {
                //**if (Marshal.GetLastWin32Error() != Win32Com.ERROR_IO_PENDING) ThrowException("Send failed");
                if (Marshal.GetLastWin32Error() != Win32Com.ErrorIoPending)
                {
                    ThrowException("CommBase_SendFailed");
                }
                //JH1.3:
                _dataQueued = true;
            }
        }

        /// <summary>
        /// Queues a single byte for transmission.
        /// </summary>
        /// <param name="tosend">Byte to be sent</param>
        protected void Send(byte tosend)
        {
            byte[] b = new byte[1];
            b[0] = tosend;
            Send(b);
        }

        private void CheckResult()
        {
            //JH 1.3: Fixed a number of problems working with checkSends == false. Byte counting was unreliable because
            //occasionally GetOverlappedResult would return true with a completion having missed one or more previous
            //completions. The test for ERROR_IO_INCOMPLETE was incorrectly for ERROR_IO_PENDING instead.

            if (_writeCount > 0)
            {
                if (Win32Com.GetOverlappedResult(_hPort, _ptrUwo, out var sent, _checkSends))
                {
                    if (_checkSends)
                    {
                        _writeCount -= (int) sent;
                        //**if (writeCount != 0) ThrowException("Send Timeout");
                        if (_writeCount != 0)
                        {
                            ThrowException("CommBase_SendTimeout");
                        }
                        _writeCount = 0;
                    }
                }
                else
                {
                    //**if (Marshal.GetLastWin32Error() != Win32Com.ERROR_IO_INCOMPLETE) ThrowException("Write Error");
                    if (Marshal.GetLastWin32Error() != Win32Com.ErrorIoIncomplete)
                    {
                        ThrowException("CommBase_WriteError");
                    }
                }
            }
        }

        /// <summary>
        /// Sends a protocol byte immediately ahead of any queued bytes.
        /// </summary>
        /// <param name="tosend">Byte to send</param>
        protected void SendImmediate(byte tosend)
        {
            CheckOnline();
            //**if (!Win32Com.TransmitCommChar(hPort, tosend)) ThrowException("Transmission failure");
            if (!Win32Com.TransmitCommChar(_hPort, tosend))
            {
                ThrowException("CommBase_TransmissionFailure");
            }
        }

        /// <summary>
        /// Delay processing.
        /// </summary>
        /// <param name="milliseconds">Milliseconds to delay by</param>
        protected void Sleep(int milliseconds)
        {
            Thread.Sleep(milliseconds);
        }

        /// <summary>
        /// Represents the status of the modem control input signals.
        /// </summary>
        public struct ModemStatus
        {
            private readonly uint _status;

            internal ModemStatus(uint val)
            {
                _status = val;
            }

            /// <summary>
            /// Condition of the Clear To Send signal.
            /// </summary>
            public bool Cts
            {
                get { return ((_status & Win32Com.MsCtsOn) != 0); }
            }

            /// <summary>
            /// Condition of the Data Set Ready signal.
            /// </summary>
            public bool Dsr
            {
                get { return ((_status & Win32Com.MsDsrOn) != 0); }
            }

            /// <summary>
            /// Condition of the Receive Line Status Detection signal.
            /// </summary>
            public bool Rlsd
            {
                get { return ((_status & Win32Com.MsRlsdOn) != 0); }
            }

            /// <summary>
            /// Condition of the Ring Detection signal.
            /// </summary>
            public bool Ring
            {
                get { return ((_status & Win32Com.MsRingOn) != 0); }
            }
        }

        /// <summary>
        /// Gets the status of the modem control input signals.
        /// </summary>
        /// <returns>Modem status object</returns>
        protected ModemStatus GetModemStatus()
        {
            uint f;

            CheckOnline();
            //**if (!Win32Com.GetCommModemStatus(hPort, out f)) ThrowException("Unexpected failure");
            if (!Win32Com.GetCommModemStatus(_hPort, out f))
            {
                ThrowException("CommBase_UnexpectedFailure");
            }
            return new ModemStatus(f);
        }

        /// <summary>
        /// Represents the current condition of the port queues.
        /// </summary>
        public struct QueueStatus
        {
            private readonly uint _status;
            private readonly uint _inQueue;
            private readonly uint _outQueue;
            private readonly uint _inQueueSize;
            private readonly uint _outQueueSize;

            internal QueueStatus(uint stat, uint inQ, uint outQ, uint inQs, uint outQs)
            {
                _status = stat;
                _inQueue = inQ;
                _outQueue = outQ;
                _inQueueSize = inQs;
                _outQueueSize = outQs;
            }

            /// <summary>
            /// Output is blocked by CTS handshaking.
            /// </summary>
            public bool CtsHold
            {
                get { return ((_status & Win32Com.Comstat.FCtsHold) != 0); }
            }

            /// <summary>
            /// Output is blocked by DRS handshaking.
            /// </summary>
            public bool DsrHold
            {
                get { return ((_status & Win32Com.Comstat.FDsrHold) != 0); }
            }

            /// <summary>
            /// Output is blocked by RLSD handshaking.
            /// </summary>
            public bool RlsdHold
            {
                get { return ((_status & Win32Com.Comstat.FRlsdHold) != 0); }
            }

            /// <summary>
            /// Output is blocked because software handshaking is enabled and XOFF was received.
            /// </summary>
            public bool XoffHold
            {
                get { return ((_status & Win32Com.Comstat.FXoffHold) != 0); }
            }

            /// <summary>
            /// Output was blocked because XOFF was sent and this station is not yet ready to receive.
            /// </summary>
            public bool XoffSent
            {
                get { return ((_status & Win32Com.Comstat.FXoffSent) != 0); }
            }

            /// <summary>
            /// There is a character waiting for transmission in the immediate buffer.
            /// </summary>
            public bool ImmediateWaiting
            {
                get { return ((_status & Win32Com.Comstat.FTxim) != 0); }
            }

            /// <summary>
            /// Number of bytes waiting in the input queue.
            /// </summary>
            public long InQueue
            {
                get { return _inQueue; }
            }

            /// <summary>
            /// Number of bytes waiting for transmission.
            /// </summary>
            public long OutQueue
            {
                get { return _outQueue; }
            }

            /// <summary>
            /// Total size of input queue (0 means information unavailable)
            /// </summary>
            public long InQueueSize
            {
                get { return _inQueueSize; }
            }

            /// <summary>
            /// Total size of output queue (0 means information unavailable)
            /// </summary>
            public long OutQueueSize
            {
                get { return _outQueueSize; }
            }

            public override string ToString()
            {
                StringBuilder m = new StringBuilder("The reception queue is ", 60);
                if (_inQueueSize == 0)
                {
                    m.Append("of unknown size and ");
                }
                else
                {
                    m.Append(_inQueueSize.ToString() + " bytes long and ");
                }
                if (_inQueue == 0)
                {
                    m.Append("is empty.");
                }
                else if (_inQueue == 1)
                {
                    m.Append("contains 1 byte.");
                }
                else
                {
                    m.Append("contains ");
                    m.Append(_inQueue.ToString());
                    m.Append(" bytes.");
                }
                m.Append(" The transmission queue is ");
                if (_outQueueSize == 0)
                {
                    m.Append("of unknown size and ");
                }
                else
                {
                    m.Append(_outQueueSize.ToString() + " bytes long and ");
                }
                if (_outQueue == 0)
                {
                    m.Append("is empty");
                }
                else if (_outQueue == 1)
                {
                    m.Append("contains 1 byte. It is ");
                }
                else
                {
                    m.Append("contains ");
                    m.Append(_outQueue.ToString());
                    m.Append(" bytes. It is ");
                }
                if (_outQueue > 0)
                {
                    if (CtsHold || DsrHold || RlsdHold || XoffHold || XoffSent)
                    {
                        m.Append("holding on");
                        if (CtsHold)
                        {
                            m.Append(" CTS");
                        }
                        if (DsrHold)
                        {
                            m.Append(" DSR");
                        }
                        if (RlsdHold)
                        {
                            m.Append(" RLSD");
                        }
                        if (XoffHold)
                        {
                            m.Append(" Rx XOff");
                        }
                        if (XoffSent)
                        {
                            m.Append(" Tx XOff");
                        }
                    }
                    else
                    {
                        m.Append("pumping data");
                    }
                }
                m.Append(". The immediate buffer is ");
                if (ImmediateWaiting)
                {
                    m.Append("full.");
                }
                else
                {
                    m.Append("empty.");
                }
                return m.ToString();
            }
        }

        /// <summary>
        /// Get the status of the queues
        /// </summary>
        /// <returns>Queue status object</returns>
        protected QueueStatus GetQueueStatus()
        {
            CheckOnline();
            //**if (!Win32Com.ClearCommError(hPort, out er, out cs)) ThrowException("Unexpected failure");
            //**if (!Win32Com.GetCommProperties(hPort, out cp)) ThrowException("Unexpected failure");
            if (!Win32Com.ClearCommError(_hPort, out _, out var cs))
            {
                ThrowException("CommBase_UnexpectedFailure");
            }
            if (!Win32Com.GetCommProperties(_hPort, out var cp))
            {
                ThrowException("CommBase_UnexpectedFailure");
            }
            return new QueueStatus(cs.Flags, cs.cbInQue, cs.cbOutQue, cp.dwCurrentRxQueue, cp.dwCurrentTxQueue);
        }

        // JH 1.3. Added for this version.
        /// <summary>
        /// Test if the line is congested (data being queued for send faster than it is being dequeued)
        /// This detects if baud rate is too slow or if handshaking is not allowing enough transmission
        /// time. It should be called at reasonably long fixed intervals. If data has been sent during
        /// the interval, congestion is reported if the queue was never empty during the interval.
        /// </summary>
        /// <returns>True if congested</returns>
        protected bool IsCongested()
        {
            bool e;
            if (!_dataQueued)
            {
                return false;
            }
            lock (_empty)
            {
                e = _empty[0];
                _empty[0] = false;
            }
            _dataQueued = false;
            return !e;
        }

        /// <summary>
        /// True if the RTS pin is controllable via the RTS property
        /// </summary>
        protected bool RtSavailable
        {
            get { return (_stateRts < 2); }
        }

        /// <summary>
        /// Set the state of the RTS modem control output
        /// </summary>
        // ReSharper disable once InconsistentNaming
        protected bool RTS
        {
            set
            {
                if (_stateRts > 1)
                {
                    return;
                }
                CheckOnline();
                if (value)
                {
                    if (Win32Com.EscapeCommFunction(_hPort, Win32Com.Setrts))
                    {
                        _stateRts = 1;
                    }
                    else
                    {
                        //**ThrowException("Unexpected Failure");
                        ThrowException("CommBase_UnexpectedFailure");
                    }
                }
                else
                {
                    if (Win32Com.EscapeCommFunction(_hPort, Win32Com.Clrrts))
                    {
                        //JH 1.3: Was 1, should be 0:
                        _stateRts = 0;
                    }
                    else
                    {
                        //**ThrowException("Unexpected Failure");
                        ThrowException("CommBase_UnexpectedFailure");
                    }
                }
            }
            get { return (_stateRts == 1); }
        }

        /// <summary>
        /// True if the DTR pin is controllable via the DTR property
        /// </summary>
        // ReSharper disable once InconsistentNaming
        protected bool DTRAvailable
        {
            get { return (_stateDtr < 2); }
        }

        /// <summary>
        /// The state of the DTR modem control output
        /// </summary>
        // ReSharper disable once InconsistentNaming
        protected bool DTR
        {
            set
            {
                if (_stateDtr > 1)
                {
                    return;
                }
                CheckOnline();
                if (value)
                {
                    if (Win32Com.EscapeCommFunction(_hPort, Win32Com.Setdtr))
                    {
                        _stateDtr = 1;
                    }
                    else
                    {
                        //**ThrowException("Unexpected Failure");
                        ThrowException("CommBase_UnexpectedFailure");
                    }
                }
                else
                {
                    if (Win32Com.EscapeCommFunction(_hPort, Win32Com.Clrdtr))
                    {
                        _stateDtr = 0;
                    }
                    else
                    {
                        //**ThrowException("Unexpected Failure");
                        ThrowException("CommBase_UnexpectedFailure");
                    }
                }
            }
            get { return (_stateDtr == 1); }
        }

        /// <summary>
        /// Assert or remove a break condition from the transmission line
        /// </summary>
        protected bool Break
        {
            set
            {
                if (_stateBrk > 1)
                {
                    return;
                }
                CheckOnline();
                if (value)
                {
                    if (Win32Com.EscapeCommFunction(_hPort, Win32Com.Setbreak))
                    {
                        _stateBrk = 0;
                    }
                    else
                    {
                        //**ThrowException("Unexpected Failure");
                        ThrowException("CommBase_UnexpectedFailure");
                    }
                }
                else
                {
                    if (Win32Com.EscapeCommFunction(_hPort, Win32Com.Clrbreak))
                    {
                        _stateBrk = 0;
                    }
                    else
                    {
                        //**ThrowException("Unexpected Failure");
                        ThrowException("CommBase_UnexpectedFailure");
                    }
                }
            }
            get { return (_stateBrk == 1); }
        }

        /// <summary>
        /// Override this to provide settings. (NB this is called during Open method)
        /// </summary>
        /// <returns>CommBaseSettings, or derived object with required settings initialised</returns>
        protected virtual CommBaseSettings CommSettings()
        {
            return new CommBaseSettings();
        }

        /// <summary>
        /// Override this to provide processing after the port is openned (i.e. to configure remote
        /// device or just check presence).
        /// </summary>
        /// <returns>false to close the port again</returns>
        protected virtual bool AfterOpen()
        {
            return true;
        }

        /// <summary>
        /// Override this to provide processing prior to port closure.
        /// </summary>
        /// <param name="error">True if closing due to an error</param>
        protected virtual void BeforeClose(bool error)
        {}

        /// <summary>
        /// Override this to process received bytes.
        /// </summary>
        /// <param name="ch">The byte that was received</param>
        protected virtual void OnRxChar(byte ch)
        {}

        /// <summary>
        /// Override this to take action when transmission is complete (i.e. all bytes have actually
        /// been sent, not just queued).
        /// </summary>
        protected virtual void OnTxDone()
        {}

        /// <summary>
        /// Override this to take action when a break condition is detected on the input line.
        /// </summary>
        protected virtual void OnBreak()
        {}

        //JH 1.3: Deleted OnRing() which was never called: use OnStatusChange instead (Thanks Jim Foster)

        /// <summary>
        /// Override this to take action when one or more modem status inputs change state
        /// </summary>
        /// <param name="mask">The status inputs that have changed state</param>
        /// <param name="state">The state of the status inputs</param>
        protected virtual void OnStatusChange(ModemStatus mask, ModemStatus state)
        {}

        /// <summary>
        /// Override this to take action when the reception thread closes due to an exception being thrown.
        /// </summary>
        /// <param name="e">The exception which was thrown</param>
        protected virtual void OnRxException(Exception e)
        {}

        private void ReceiveThread()
        {
            byte[] buf = new Byte[1];
            uint gotbytes;
            bool starting;

            starting = true;
            AutoResetEvent sg = new AutoResetEvent(false);
            Win32Com.Overlapped ov = new Win32Com.Overlapped();

            IntPtr unmanagedOv;
            IntPtr uMask;
            uint eventMask = 0;
            unmanagedOv = Marshal.AllocHGlobal(Marshal.SizeOf(ov));
            uMask = Marshal.AllocHGlobal(Marshal.SizeOf(eventMask));

            ov.Offset = 0;
            ov.OffsetHigh = 0;

#pragma warning disable 618
            ov.hEvent = sg.Handle;
#pragma warning restore 618

            Marshal.StructureToPtr(ov, unmanagedOv, true);

            try
            {
                while (true)
                {
                    if (!
                        Win32Com.SetCommMask(
                            _hPort,
                            Win32Com.EvRxchar | Win32Com.EvTxempty | Win32Com.EvCts | Win32Com.EvDsr |
                            Win32Com.EvBreak | Win32Com.EvRlsd | Win32Com.EvRing | Win32Com.EvErr))
                    {
                        //**throw new CommPortException("IO Error [001]");
                        throw new CommPortException("CommBase_IOError(1)");
                    }
                    Marshal.WriteInt32(uMask, 0);
                    //JH 1.2: Tells the main thread that this thread is ready for action.
                    if (starting)
                    {
                        _startEvent.Set();
                        starting = false;
                    }
                    if (!Win32Com.WaitCommEvent(_hPort, uMask, unmanagedOv))
                    {
                        if (Marshal.GetLastWin32Error() == Win32Com.ErrorIoPending)
                        {
                            sg.WaitOne();
                        }
                        else
                        {
                            //**throw new CommPortException("IO Error [002]");
                            throw new CommPortException("CommBase_IOError(2)");
                        }
                    }
                    eventMask = (uint) Marshal.ReadInt32(uMask);
                    if ((eventMask & Win32Com.EvErr) != 0)
                    {
                        UInt32 errs;
                        if (Win32Com.ClearCommError(_hPort, out errs, IntPtr.Zero))
                        {
                            //JH 1.2: BREAK condition has an error flag and and an event flag. Not sure if both
                            //are always raised, so if CE_BREAK is only error flag ignore it and set the EV_BREAK
                            //flag for normal handling. Also made more robust by handling case were no recognised
                            //error was present in the flags. (Thanks to Fred Pittroff for finding this problem!)
                            int ec = 0;
                            StringBuilder s = new StringBuilder("UART Error: ", 40);
                            if ((errs & Win32Com.CeFrame) != 0)
                            {
                                s = s.Append("Framing,");
                                ec++;
                            }
                            if ((errs & Win32Com.CeIoe) != 0)
                            {
                                s = s.Append("IO,");
                                ec++;
                            }
                            if ((errs & Win32Com.CeOverrun) != 0)
                            {
                                s = s.Append("Overrun,");
                                ec++;
                            }
                            if ((errs & Win32Com.CeRxover) != 0)
                            {
                                s = s.Append("Receive Cverflow,");
                                ec++;
                            }
                            if ((errs & Win32Com.CeRxparity) != 0)
                            {
                                s = s.Append("Parity,");
                                ec++;
                            }
                            if ((errs & Win32Com.CeTxfull) != 0)
                            {
                                s = s.Append("Transmit Overflow,");
                                ec++;
                            }
                            if (ec > 0)
                            {
                                s.Length = s.Length - 1;
                                throw new CommPortException(s.ToString());
                            }
                            else
                            {
                                if (errs == Win32Com.CeBreak)
                                {
                                    eventMask |= Win32Com.EvBreak;
                                }
                                else
                                {
                                    //**throw new CommPortException("IO Error [003]");
                                    throw new CommPortException("CommBase_IOError(3)");
                                }
                            }
                        }
                        else
                        {
                            //**throw new CommPortException("IO Error [003]");
                            throw new CommPortException("CommBase_IOError(3)");
                        }
                    }
                    if ((eventMask & Win32Com.EvRxchar) != 0)
                    {
                        do
                        {
                            if (!Win32Com.ReadFile(_hPort, buf, 1, out gotbytes, unmanagedOv))
                            {
                                //JH 1.1: Removed ERROR_IO_PENDING handling as comm timeouts have now
                                //been set so ReadFile returns immediately. This avoids use of CancelIo
                                //which was causing loss of data. Thanks to Daniel Moth for suggesting this
                                //might be a problem, and to many others for reporting that it was!

                                Marshal.GetLastWin32Error();

                                //**throw new CommPortException("IO Error [004]");
                                throw new CommPortException("CommBase_IOError(4)");
                            }
                            if (gotbytes == 1)
                            {
                                OnRxChar(buf[0]);
                            }
                        } while (gotbytes > 0);
                    }
                    if ((eventMask & Win32Com.EvTxempty) != 0)
                    {
                        //JH1.3:
                        lock (_empty) _empty[0] = true;
                        OnTxDone();
                    }
                    if ((eventMask & Win32Com.EvBreak) != 0)
                    {
                        OnBreak();
                    }

                    uint i = 0;
                    if ((eventMask & Win32Com.EvCts) != 0)
                    {
                        i |= Win32Com.MsCtsOn;
                    }
                    if ((eventMask & Win32Com.EvDsr) != 0)
                    {
                        i |= Win32Com.MsDsrOn;
                    }
                    if ((eventMask & Win32Com.EvRlsd) != 0)
                    {
                        i |= Win32Com.MsRlsdOn;
                    }
                    if ((eventMask & Win32Com.EvRing) != 0)
                    {
                        i |= Win32Com.MsRingOn;
                    }
                    if (i != 0)
                    {
                        uint f;
                        //**if (!Win32Com.GetCommModemStatus(hPort, out f)) throw new CommPortException("IO Error [005]");
                        if (!Win32Com.GetCommModemStatus(_hPort, out f))
                        {
                            throw new CommPortException("CommBase_IOError(5)");
                        }
                        OnStatusChange(new ModemStatus(i), new ModemStatus(f));
                    }
                }
            }
            catch (Exception e)
            {
                //JH 1.3: Added for shutdown robustness (Thanks to Fred Pittroff, Mark Behner and Kevin Williamson!), .
                Win32Com.CancelIo(_hPort);
                if (uMask != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(uMask);
                }
                if (unmanagedOv != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(unmanagedOv);
                }

                if (!(e is ThreadAbortException))
                {
                    _rxException = e;
                    OnRxException(e);
                }

                if (e is ThreadAbortException)
                {
                    Thread.ResetAbort();
                }
            }
        }

        private bool CheckOnline()
        {
            if ((_rxException != null) && (!_rxExceptionReported))
            {
                _rxExceptionReported = true;
                //**ThrowException("rx");
                ThrowException("CommBase_Rx");
            }
            if (_online)
            {
                //JH 1.1: Avoid use of GetHandleInformation for W98 compatability.
                if (_hPort != (IntPtr) Win32Com.InvalidHandleValue)
                {
                    return true;
                }
                //**ThrowException("Offline");
                ThrowException("CommBase_Offline");
                return false;
            }
            else
            {
                if (_auto)
                {
                    if (Open())
                    {
                        return true;
                    }
                }
                //**ThrowException("Offline");
                ThrowException("CommBase_Offline");
                return false;
            }
        }
    }

    /// <summary>
    /// Overlays CommBase to provide line or packet oriented communications to derived classes. Strings
    /// are sent and received and the Transact method is added which transmits a string and then blocks until
    /// a reply string has been received (subject to a timeout).
    /// </summary>
    public abstract class CommLine : CommBase
    {
        private byte[] _rxBuffer;
        private uint _rxBufferP;
        private ASCII _rxTerm;
        private ASCII[] _txTerm;
        private ASCII[] _rxFilter;
        private string _rxString = "";
        private readonly ManualResetEvent _transFlag = new ManualResetEvent(true);
        private uint _transTimeout;

        /// <summary>
        /// Extends CommBaseSettings to add the settings used by CommLine.
        /// </summary>
        public class CommLineSettings : CommBaseSettings
        {
            /// <summary>
            /// Maximum size of received string (default: 256)
            /// </summary>
            public int RxStringBufferSize = 256;

            /// <summary>
            /// ASCII code that terminates a received string (default: CR)
            /// </summary>
            public ASCII RxTerminator = ASCII.CR;

            /// <summary>
            /// ASCII codes that will be ignored in received string (default: null)
            /// </summary>
            public ASCII[] RxFilter;

            /// <summary>
            /// Maximum time (ms) for the Transact method to complete (default: 500)
            /// </summary>
            public int TransactTimeout = 500;

            /// <summary>
            /// ASCII codes transmitted after each Send string (default: null)
            /// </summary>
            public ASCII[] TxTerminator;

            public new static CommLineSettings LoadFromXml(Stream s)
            {
                return (CommLineSettings) LoadFromXml(s, typeof (CommLineSettings));
            }
        }

        /// <summary>
        /// Queue the ASCII representation of a string and then the set terminator bytes for sending.
        /// </summary>
        /// <param name="toSend">String to be sent.</param>
        protected void Send(string toSend)
        {
            //JH 1.1: Use static encoder for efficiency. Thanks to Prof. Dr. Peter Jesorsky!
            uint l = (uint) Encoding.ASCII.GetByteCount(toSend);
            if (_txTerm != null)
            {
                l += (uint) _txTerm.GetLength(0);
            }
            byte[] b = new byte[l];
            byte[] s = Encoding.ASCII.GetBytes(toSend);
            int i;
            for (i = 0; (i <= s.GetUpperBound(0)); i++)
            {
                b[i] = s[i];
            }
            if (_txTerm != null)
            {
                for (int j = 0; (j <= _txTerm.GetUpperBound(0)); j++, i++)
                {
                    b[i] = (byte) _txTerm[j];
                }
            }
            Send(b);
        }

        /// <summary>
        /// Transmits the ASCII representation of a string followed by the set terminator bytes and then
        /// awaits a response string.
        /// </summary>
        /// <param name="toSend">The string to be sent.</param>
        /// <returns>The response string.</returns>
        protected string Transact(string toSend)
        {
            Send(toSend);
            _transFlag.Reset();
            //**if (!TransFlag.WaitOne((int) TransTimeout, false)) ThrowException("Timeout");
            if (!_transFlag.WaitOne((int) _transTimeout, false))
            {
                ThrowException("CommBase_Timeout");
            }
            string s;
            lock (_rxString)
            {
                s = _rxString;
            }
            return s;
        }

        /// <summary>
        /// If a derived class overrides ComSettings(), it must call this prior to returning the settings to
        /// the base class.
        /// </summary>
        /// <param name="s">Class containing the appropriate settings.</param>
        protected void Setup(CommLineSettings s)
        {
            _rxBuffer = new byte[s.RxStringBufferSize];
            _rxTerm = s.RxTerminator;
            _rxFilter = s.RxFilter;
            _transTimeout = (uint) s.TransactTimeout;
            _txTerm = s.TxTerminator;
        }

        /// <summary>
        /// Override this to process unsolicited input lines (not a result of Transact).
        /// </summary>
        /// <param name="s">String containing the received ASCII text.</param>
        protected virtual void OnRxLine(string s)
        {}

        protected override void OnRxChar(byte ch)
        {
            ASCII ca = (ASCII) ch;
            if ((ca == _rxTerm) || (_rxBufferP > _rxBuffer.GetUpperBound(0)))
            {
                //JH 1.1: Use static encoder for efficiency. Thanks to Prof. Dr. Peter Jesorsky!
                lock (_rxString)
                {
                    _rxString = Encoding.ASCII.GetString(_rxBuffer, 0, (int) _rxBufferP);
                }
                _rxBufferP = 0;
                if (_transFlag.WaitOne(0, false))
                {
                    OnRxLine(_rxString);
                }
                else
                {
                    _transFlag.Set();
                }
            }
            else
            {
                bool wr = true;
                if (_rxFilter != null)
                {
                    for (int i = 0; i <= _rxFilter.GetUpperBound(0); i++)
                    {
                        if (_rxFilter[i] == ca)
                        {
                            wr = false;
                        }
                    }
                }
                if (wr)
                {
                    _rxBuffer[_rxBufferP] = ch;
                    _rxBufferP++;
                }
            }
        }
    }

    /// <summary>
    /// Exception used for all errors.
    /// </summary>
    public class CommPortException : ApplicationException
    {
        /// <summary>
        /// Constructor for raising direct exceptions
        /// </summary>
        /// <param name="desc">Description of error</param>
        public CommPortException(string desc) : base(desc)
        {}

        /// <summary>
        /// Constructor for re-raising exceptions from receive thread
        /// </summary>
        /// <param name="e">Inner exception raised on receive thread</param>
        //**public CommPortException(Exception e) : base("Receive Thread Exception", e)
        public CommPortException(Exception e) : base("CommBase_ReceiveThreadException", e)
        {}
    }

    internal class Win32Com
    {
        /// <summary>
        /// Opening Testing and Closing the Port Handle.
        /// </summary>
        [DllImport("kernel32.dll", SetLastError=true)]
        internal static extern IntPtr CreateFile(
            String lpFileName, UInt32 dwDesiredAccess, UInt32 dwShareMode, IntPtr lpSecurityAttributes,
            UInt32 dwCreationDisposition, UInt32 dwFlagsAndAttributes, IntPtr hTemplateFile);

        //Constants for errors:
        internal const UInt32 ErrorFileNotFound = 2;
        internal const UInt32 ErrorInvalidName = 123;
        internal const UInt32 ErrorAccessDenied = 5;
        internal const UInt32 ErrorIoPending = 997;
        internal const UInt32 ErrorIoIncomplete = 996;

        //Constants for return value:
        internal const Int32 InvalidHandleValue = -1;

        //Constants for dwFlagsAndAttributes:
        internal const UInt32 FileFlagOverlapped = 0x40000000;

        //Constants for dwCreationDisposition:
        internal const UInt32 OpenExisting = 3;

        //Constants for dwDesiredAccess:
        internal const UInt32 GenericRead = 0x80000000;
        internal const UInt32 GenericWrite = 0x40000000;

        [DllImport("kernel32.dll")]
        internal static extern Boolean CloseHandle(IntPtr hObject);

        /// <summary>
        /// Manipulating the communications settings.
        /// </summary>
        [DllImport("kernel32.dll")]
        internal static extern Boolean GetCommState(IntPtr hFile, ref Dcb lpDcb);

        [DllImport("kernel32.dll")]
        internal static extern Boolean GetCommTimeouts(IntPtr hFile, out Commtimeouts lpCommTimeouts);

        [DllImport("kernel32.dll")]
        internal static extern Boolean BuildCommDCBAndTimeouts(
            String lpDef, ref Dcb lpDcb, ref Commtimeouts lpCommTimeouts);

        [DllImport("kernel32.dll")]
        internal static extern Boolean SetCommState(IntPtr hFile, [In] ref Dcb lpDcb);

        [DllImport("kernel32.dll")]
        internal static extern Boolean SetCommTimeouts(IntPtr hFile, [In] ref Commtimeouts lpCommTimeouts);

        [DllImport("kernel32.dll")]
        internal static extern Boolean SetupComm(IntPtr hFile, UInt32 dwInQueue, UInt32 dwOutQueue);

        [StructLayout(LayoutKind.Sequential)]
        internal struct Commtimeouts
        {
            //JH 1.1: Changed Int32 to UInt32 to allow setting to MAXDWORD
            internal UInt32 ReadIntervalTimeout;
            internal UInt32 ReadTotalTimeoutMultiplier;
            internal UInt32 ReadTotalTimeoutConstant;
            internal UInt32 WriteTotalTimeoutMultiplier;
            internal UInt32 WriteTotalTimeoutConstant;
        }

        //JH 1.1: Added to enable use of "return immediately" timeout.
        internal const UInt32 Maxdword = 0xffffffff;

        [StructLayout(LayoutKind.Sequential)]
        internal struct Dcb
        {
            internal Int32 DCBlength;
            internal Int32 BaudRate;
            internal Int32 PackedValues;
            internal Int16 wReserved;
            internal Int16 XonLim;
            internal Int16 XoffLim;
            internal Byte ByteSize;
            internal Byte Parity;
            internal Byte StopBits;
            internal Byte XonChar;
            internal Byte XoffChar;
            internal Byte ErrorChar;
            internal Byte EofChar;
            internal Byte EvtChar;
            internal Int16 wReserved1;

            internal void Init(
                bool parity, bool outCts, bool outDsr, int dtr, bool inDsr, bool txc, bool xOut, bool xIn, int rts)
            {
                //JH 1.3: Was 0x8001 ans so not setting fAbortOnError - Thanks Larry Delby!
                DCBlength = 28;
                //PackedValues = 0x4001;
                PackedValues = 0x0001;
                if (parity)
                {
                    PackedValues |= 0x0002;
                }
                if (outCts)
                {
                    PackedValues |= 0x0004;
                }
                if (outDsr)
                {
                    PackedValues |= 0x0008;
                }
                PackedValues |= ((dtr & 0x0003) << 4);
                if (inDsr)
                {
                    PackedValues |= 0x0040;
                }
                if (txc)
                {
                    PackedValues |= 0x0080;
                }
                if (xOut)
                {
                    PackedValues |= 0x0100;
                }
                if (xIn)
                {
                    PackedValues |= 0x0200;
                }
                PackedValues |= ((rts & 0x0003) << 12);
            }
        }

        /// <summary>
        /// Reading and writing.
        /// </summary>
        [DllImport("kernel32.dll", SetLastError=true)]
        internal static extern Boolean WriteFile(
            IntPtr fFile, Byte[] lpBuffer, UInt32 nNumberOfBytesToWrite, out UInt32 lpNumberOfBytesWritten,
            IntPtr lpOverlapped);

        [StructLayout(LayoutKind.Sequential)]
        internal struct Overlapped
        {
            internal UIntPtr Internal;
            internal UIntPtr InternalHigh;
            internal UInt32 Offset;
            internal UInt32 OffsetHigh;
            internal IntPtr hEvent;
        }

        [DllImport("kernel32.dll")]
        internal static extern Boolean SetCommMask(IntPtr hFile, UInt32 dwEvtMask);

        // Constants for dwEvtMask:
        internal const UInt32 EvRxchar = 0x0001;
        internal const UInt32 EvRxflag = 0x0002;
        internal const UInt32 EvTxempty = 0x0004;
        internal const UInt32 EvCts = 0x0008;
        internal const UInt32 EvDsr = 0x0010;
        internal const UInt32 EvRlsd = 0x0020;
        internal const UInt32 EvBreak = 0x0040;
        internal const UInt32 EvErr = 0x0080;
        internal const UInt32 EvRing = 0x0100;
        internal const UInt32 EvPerr = 0x0200;
        internal const UInt32 EvRx80Full = 0x0400;
        internal const UInt32 EvEvent1 = 0x0800;
        internal const UInt32 EvEvent2 = 0x1000;

        [DllImport("kernel32.dll", SetLastError=true)]
        internal static extern Boolean WaitCommEvent(IntPtr hFile, IntPtr lpEvtMask, IntPtr lpOverlapped);

        [DllImport("kernel32.dll")]
        internal static extern Boolean CancelIo(IntPtr hFile);

        [DllImport("kernel32.dll", SetLastError=true)]
        internal static extern Boolean ReadFile(
            IntPtr hFile, [Out] Byte[] lpBuffer, UInt32 nNumberOfBytesToRead, out UInt32 nNumberOfBytesRead,
            IntPtr lpOverlapped);

        [DllImport("kernel32.dll")]
        internal static extern Boolean TransmitCommChar(IntPtr hFile, Byte cChar);

        /// <summary>
        /// Control port functions.
        /// </summary>
        [DllImport("kernel32.dll")]
        internal static extern Boolean EscapeCommFunction(IntPtr hFile, UInt32 dwFunc);

        // Constants for dwFunc:
        internal const UInt32 Setxoff = 1;
        internal const UInt32 Setxon = 2;
        internal const UInt32 Setrts = 3;
        internal const UInt32 Clrrts = 4;
        internal const UInt32 Setdtr = 5;
        internal const UInt32 Clrdtr = 6;
        internal const UInt32 Resetdev = 7;
        internal const UInt32 Setbreak = 8;
        internal const UInt32 Clrbreak = 9;

        [DllImport("kernel32.dll")]
        internal static extern Boolean GetCommModemStatus(IntPtr hFile, out UInt32 lpModemStat);

        // Constants for lpModemStat:
        internal const UInt32 MsCtsOn = 0x0010;
        internal const UInt32 MsDsrOn = 0x0020;
        internal const UInt32 MsRingOn = 0x0040;
        internal const UInt32 MsRlsdOn = 0x0080;

        /// <summary>
        /// Status Functions.
        /// </summary>
        [DllImport("kernel32.dll", SetLastError=true)]
        internal static extern Boolean GetOverlappedResult(
            IntPtr hFile, IntPtr lpOverlapped, out UInt32 nNumberOfBytesTransferred, Boolean bWait);

        [DllImport("kernel32.dll")]
        internal static extern Boolean ClearCommError(IntPtr hFile, out UInt32 lpErrors, IntPtr lpStat);

        [DllImport("kernel32.dll")]
        internal static extern Boolean ClearCommError(IntPtr hFile, out UInt32 lpErrors, out Comstat cs);

        //Constants for lpErrors:
        internal const UInt32 CeRxover = 0x0001;
        internal const UInt32 CeOverrun = 0x0002;
        internal const UInt32 CeRxparity = 0x0004;
        internal const UInt32 CeFrame = 0x0008;
        internal const UInt32 CeBreak = 0x0010;
        internal const UInt32 CeTxfull = 0x0100;
        internal const UInt32 CePto = 0x0200;
        internal const UInt32 CeIoe = 0x0400;
        internal const UInt32 CeDns = 0x0800;
        internal const UInt32 CeOop = 0x1000;
        internal const UInt32 CeMode = 0x8000;

        [StructLayout(LayoutKind.Sequential)]
        internal struct Comstat
        {
            internal const uint FCtsHold = 0x1;
            internal const uint FDsrHold = 0x2;
            internal const uint FRlsdHold = 0x4;
            internal const uint FXoffHold = 0x8;
            internal const uint FXoffSent = 0x10;
            internal const uint FEof = 0x20;
            internal const uint FTxim = 0x40;
            internal UInt32 Flags;
            internal UInt32 cbInQue;
            internal UInt32 cbOutQue;
        }

        [DllImport("kernel32.dll")]
        internal static extern Boolean GetCommProperties(IntPtr hFile, out Commprop cp);

        [StructLayout(LayoutKind.Sequential)]
        internal struct Commprop
        {
            internal UInt16 wPacketLength;
            internal UInt16 wPacketVersion;
            internal UInt32 dwServiceMask;
            internal UInt32 dwReserved1;
            internal UInt32 dwMaxTxQueue;
            internal UInt32 dwMaxRxQueue;
            internal UInt32 dwMaxBaud;
            internal UInt32 dwProvSubType;
            internal UInt32 dwProvCapabilities;
            internal UInt32 dwSettableParams;
            internal UInt32 dwSettableBaud;
            internal UInt16 wSettableData;
            internal UInt16 wSettableStopParity;
            internal UInt32 dwCurrentTxQueue;
            internal UInt32 dwCurrentRxQueue;
            internal UInt32 dwProvSpec1;
            internal UInt32 dwProvSpec2;
            internal Byte wcProvChar;
        }
    }
}