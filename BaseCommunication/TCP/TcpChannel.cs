using System;
using System.IO;
using System.Net.Sockets;
using System.Text;

namespace BaseCommunication.TCP
{
    /// <summary>
    /// Represent the method that will handle errors raised by TcpChannel.
    /// </summary>
    public delegate void TcpClientSenderErrorHandler(object sender, ErrorEventArgs args);

    /// <summary>
    /// Channel for TCP connection.
    /// </summary>
    public class TcpChannel : IDisposable, IChannel
    {
        #region internal class TcpClientEx

        internal class TcpClientEx : TcpClient
        {
            internal Socket GetSocket()
            {
                return Client;
            }
        }

        #endregion

        #region Private Members

        private char _mBopChar;
        private char _mEopChar;
        private NetworkStream _networkStream;
        private TcpClientEx _clientEx;
        private Socket _socket;
        private Encoding _encoding;
        private string _remoteMachine;
        private int _remotePort;
        private readonly int _receiveBufferSize;
        private int _timeOut;
        private bool _active;
        private const int DefaultRecieveBufferSize = 8192;
        private static readonly byte[] ZeroBytesArray = new byte[0];

        #endregion

        #region Private Methods

        private void MarkDisconnected()
        {
            _active = false;

            // close and null the socket
            if (_socket != null)
            {
                _socket.Close();
                _socket = null;
            }

            // close and null the network stream
            if (_networkStream != null)
            {
                _networkStream.Close();
                _networkStream = null;
            }

            // close the client
            if (_clientEx != null)
            {
                _clientEx.Close();
            }
            _clientEx = new TcpClientEx();
        }

        private void CheckConnectionError(Exception e)
        {
            MarkDisconnected();
            RaiseError?.Invoke(this, new ErrorEventArgs(e));
        }

        private void CheckNotActive(string errorMsg)
        {
            if (_active)
            {
                throw new InvalidOperationException(errorMsg);
            }
        }

        private bool TestConnected()
        {
            /*
			 The value of the Connected property reflects the state of the connection 
			 as of the most recent operation. If you need to determine the current 
			 state of the connection, make a nonblocking, zero-byte Send call. 
			 If the call returns successfully or throws a WAEWOULDBLOCK error 
			 code (10035), then the socket is still connected; otherwise, the 
			 socket is no longer connected
			 */
            if (!_active)
            {
                return false;
            }
            try
            {
                _networkStream.Write(ZeroBytesArray, 0, 0);
                return true;
            }
            catch (Exception e)
            {
                SocketException se = e as SocketException;
                if (se == null)
                {
                    se = e.InnerException as SocketException;
                }
                if (se != null && se.ErrorCode == 10035)
                {
                    return true;
                } // WAEWOULDBLOCK --> already connected
                /*DebugLog(String.Format("TestConnected - {0}", e));
				if (se != null)
				{
					DebugLog(String.Format("TestConnected - {0} - {1}", se.ErrorCode, se));
				}*/
            }
            MarkDisconnected();
            return false;
        }

        #endregion

        #region Public Properties

        public event TcpClientSenderErrorHandler RaiseError;

        /// <summary>
        /// Begin of protocol character.
        /// </summary>
        public char BopChar
        {
            get { return _mBopChar; }
            set { _mBopChar = value; }
        }

        /// <summary>
        /// End of protocol character.
        /// </summary>
        public char EopChar
        {
            get { return _mEopChar; }
            set { _mEopChar = value; }
        }

        /// <summary>
        /// Name of the server maching that the channel is connect to.
        /// </summary>
        public string RemoteMachine
        {
            get { return _remoteMachine; }
            set
            {
                CheckNotActive("TcpChannel_CAN_NOT_CHANGE");
                _remoteMachine = value;
            }
        }

        /// <summary>
        /// Number of port on the server maching that the channel is connect to.
        /// </summary>
        public int RemotePort
        {
            get { return _remotePort; }
            set
            {
                CheckNotActive("TcpChannel_CAN_NOT_CHANGE");
                _remotePort = value;
            }
        }

        public Encoding Encoding
        {
            get { return _encoding; }
            set { _encoding = value; }
        }

        /// <summary>
        /// Gets or sets if the instance is connected to RemoteMachine on the RemotePort or not.
        /// </summary>
        public bool Active
        {
            get { return _active; }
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
        /// Gets or Sets time out used by the TCP connection.
        /// </summary>
        public int TimeOut
        {
            get { return _timeOut; }
            set
            {
                _timeOut = value;
                SetSocketTimeOut(_timeOut);
            }
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Create a new instance of the TcpChannel.
        /// </summary>
        /// <param name="receiveBufferSize">Buffer size.</param>
        /// <param name="encoding">The used encoding.</param>
        public TcpChannel(int receiveBufferSize, Encoding encoding)
        {
            _receiveBufferSize = receiveBufferSize < DefaultRecieveBufferSize
                                         ? DefaultRecieveBufferSize
                                         : receiveBufferSize;
            _encoding = encoding;
            _clientEx = new TcpClientEx();
            MarkDisconnected();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TcpChannel"/> class.
        /// </summary>
        /// <param name="socket">The socket.</param>
        /// <param name="encoding">The encoding.</param>
        public TcpChannel(Socket socket, Encoding encoding) : this(0, encoding)
        {
            _clientEx = null;
            _socket = socket;
            if (socket.Connected)
            {
                AfterConnected();
            }
        }

        /// <summary>
        /// Send data string as protocol through the TCP connection.
        /// </summary>
        /// <remarks>
        /// The BOPCharacter is added to the begining and EOPCharacter to end.
        /// </remarks>
        /// <param name="data"></param>
        public void SendProtocol(string data)
        {
            WriteEncoded(BopChar + data + EopChar, true);
        }

        /// <summary>
        /// Send given string through the TCP connection.
        /// </summary>
        /// <param name="data">String to send.</param>
        public void SendString(string data)
        {
            WriteEncoded(data, true);
        }

        /// <summary>
        /// Read protocol and use given time out from the TCP connection.
        /// </summary>
        /// <returns>Readed string.</returns>
        public string ReadProtocol()
        {
            string data = String.Empty;
            byte rcvByte = 0;
            bool bofFound = false;
            while (true)
            {
                char ch;
                try
                {
                    if (!ReadByte(ref rcvByte))
                    {
                        return String.Empty;
                    }
                    else
                    {
                        ch = (char) rcvByte;
                    }
                }
                catch (IOException)
                {
                    return String.Empty;
                }
                catch (Exception e)
                {
                    CheckConnectionError(e);
                    return String.Empty;
                }

                if (!bofFound)
                {
                    bofFound = (ch == BopChar);
                }
                else
                {
                    if (ch == EopChar)
                    {
                        return data;
                    }
                    else
                    {
                        data += ch;
                    }
                }
            }
        }

        private void SetSocketTimeOut(int timeOutValue)
        {
            if (_socket != null)
            {
                _socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveTimeout, timeOutValue);
            }
        }

        /// <summary>
        /// Writes the given bytes to the TCP connection.
        /// </summary>
        private void WriteEncoded(string data, bool flush)
        {
            WriteBytes(_encoding.GetBytes(data), flush);
        }

        public void WriteBytes(byte[] bytes, bool flush)
        {
            if (!TestConnected())
            {
                return;
            }

            try
            {
                if (bytes != null)
                {
                    _networkStream.Write(bytes, 0, bytes.Length);
                }
                if (flush)
                {
                    _networkStream.Flush();
                }
            }
            catch (Exception e)
            {
                CheckConnectionError(e);
            }
        }

        /// <summary>
        /// Read bytes from TCP connection.
        /// </summary>
        /// <param name="readTimeOut">Used time out.</param>
        /// <param name="bytes">Byte count to send.</param>
        /// <returns>Received bytes.</returns>
        public byte[] ReadBytes(int readTimeOut, int bytes)
        {
            if (!TestConnected() || bytes == 0)
            {
                return ZeroBytesArray;
            }

            try
            {
                int totalCount = 0;
                DateTime finishTime = DateTime.Now.AddMilliseconds(readTimeOut);
                byte[] buffer = new byte[bytes];

                while (true)
                {
                    int avail = _socket.Available;
                    if (avail > 0)
                    {
                        int toRead = bytes - totalCount;
                        if (avail < toRead)
                        {
                            toRead = avail;
                        }
                        totalCount += _networkStream.Read(buffer, totalCount, toRead);
                    }
                    if (totalCount == bytes)
                    {
                        return buffer;
                    }
                    if (finishTime < DateTime.Now)
                    {
                        byte[] result = new byte[totalCount];
                        Array.Copy(buffer, result, totalCount);
                        return result;
                    }
                }
            }
            catch (IOException)
            {
                return ZeroBytesArray;
            }
            catch (Exception e)
            {
                CheckConnectionError(e);
                return ZeroBytesArray;
            }
        }

        /// <summary>
        /// Read stream from the TCP connection.
        /// </summary>
        /// <param name="readTimeOut">Used time out.</param>
        /// <param name="bytes">Number of bytes to read.</param>
        /// <returns>Received stream.</returns>
        public MemoryStream ReadStream(int readTimeOut, int bytes)
        {
            byte[] result = ReadBytes(readTimeOut, bytes);
            if (result != null)
            {
                return new MemoryStream(result);
            }
            return null;
        }

        /// <summary>
        /// Read string from the TCP connection.
        /// </summary>
        /// <param name="readTimeOut">Used time out.</param>
        /// <param name="bytes">Number of bytes to read.</param>
        /// <returns>Received string.</returns>
        public string ReadString(int readTimeOut, int bytes)
        {
            byte[] reply = ReadBytes(readTimeOut, bytes);

            if (reply == null)
            {
                return null;
            }

            return _encoding.GetString(reply);
        }

        public string ReadStringEx(int readTimeOut, byte endChar)
        {
            string dummy;
            return ReadStringEx(readTimeOut, endChar, out dummy);
        }

        public string ReadStringEx(int readTimeOut, byte endChar, out string fragment)
        {
            const int maxCount = 10000;
            byte[] reply = new byte[maxCount];
            fragment = "";
            int counter = 0;

            byte[] bytes = ReadBytes(readTimeOut, 1);
            while (bytes != null && bytes.Length > 0)
            {
                if (bytes[0] != endChar)
                {
                    reply[counter] = bytes[0];
                    counter++;
                    if (counter == maxCount)
                    {
                        fragment += _encoding.GetString(reply, 0, counter);
                        counter = 0;
                    }
                    bytes = ReadBytes(readTimeOut, 1);
                }
                else
                {
                    fragment += _encoding.GetString(reply, 0, counter);
                    return fragment;
                }
            }
            fragment += _encoding.GetString(reply, 0, counter);
            return null;
        }

        /// <summary>
        /// Send bytes and read the reply.
        /// </summary>
        /// <param name="command">The command to be send.</param>
        /// <param name="expectedReply">Expected reply.</param>
        /// <returns>True if the reply is same as expectedReply parameter.</returns>
        public bool SendCommand(byte[] command, byte[] expectedReply)
        {
            ClearReceiveBuffer();

            WriteBytes(command, true);

            int l = expectedReply.Length;

            byte[] reply = ReadBytes(_timeOut, l);

            if ((reply == null) || (reply.Length != l))
            {
                return false;
            }

            for (int i = 0; i < l; i++)
            {
                if (reply[i] != expectedReply[i])
                {
                    return false;
                }
            }

            return true;
        }

        public bool IsClientConnected()
        {
            try
            {
                bool part1 = _socket.Poll(1000, SelectMode.SelectRead);
                bool part2 = (_socket.Available == 0);
                if (part1 & part2)
                {
                    MarkDisconnected();
                    return false;
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Free TCP connection resources.
        /// </summary>
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Active = false;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        ~TcpChannel()
        {
            Dispose(false);
        }


        #endregion

        #region IChannel Members

        /// <summary>
        /// Connects to the device.
        /// </summary>
        /// <returns>False if the connection cound not be estabilished.</returns>
        public bool Connect()
        {
            if (_clientEx == null)
            {
                throw new InvalidOperationException("TcpChannel_UNABLE_TO_CONNECT_WasCra");
            } //**"Unable to connect. TcpChannel was crated with already connected socket.");

            if (_active)
            {
                throw new InvalidOperationException("TcpChannel_UNABLE_TO_CONNECT_AlACt");
            } //**"Unable to connect. Already active.");

            try
            {
                _clientEx.ReceiveBufferSize = _receiveBufferSize;
                _clientEx.Connect(_remoteMachine, _remotePort);
                _socket = _clientEx.GetSocket();
                AfterConnected();
                return true;
            }
            catch (Exception e)
            {
                CheckConnectionError(e);
                _active = false;
                return false;
            }
        }

        private void AfterConnected()
        {
            _networkStream = new NetworkStream(_socket, false);
            _active = true;
            SetSocketTimeOut(_timeOut);
        }

        /// <summary>
        /// Disconnect from the device.
        /// </summary>
        public void Disconnect()
        {
            ClearReceiveBuffer();
            MarkDisconnected();
        }

        /// <summary>
        /// Sends given data.
        /// </summary>
        /// <param name="dataToSend">Data for sending</param>
        public void Send(byte[] dataToSend)
        {
            WriteBytes(dataToSend, false);
            //ProceedSend();
        }

        public void Flush()
        {
            WriteBytes(null, true);
        }

        /// <summary>
        /// Receives data.
        /// </summary>
        /// <param name="lengthToReceive">Number of bytes to receive.</param>
        /// <returns>Received data.</returns>
        public byte[] Receive(int lengthToReceive)
        {
            return ReadBytes(_timeOut, lengthToReceive);
        }

        /// <summary>
        /// Clears the receive buffer.
        /// </summary>
        public void ClearReceiveBuffer()
        {
            if (!TestConnected())
            {
                return;
            }

            try
            {
                ReadBytes(0, _socket.Available);
            }
            catch (Exception e)
            {
                CheckConnectionError(e);
            }
        }

        public bool ReadByte(ref byte value)
        {
            byte[] result = ReadBytes(_timeOut, 1);
            if (result.Length == 1)
            {
                value = result[0];
                return true;
            }
            return false;
        }

        public bool ReadWord(ref int value)
        {
            byte[] result = ReadBytes(_timeOut, 2);
            if (result.Length == 2)
            {
                value = (ushort) ((result[0] << 8) | (result[1]));
                return true;
            }
            return false;
        }

        public bool IsActive()
        {
            return Active;
        }

        #endregion
    }
}