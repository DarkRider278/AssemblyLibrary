using System;
using System.Collections;
using System.Threading;

namespace BaseCommunication.Serial
{
    /// <summary>
    /// Channel for serial port.
    /// </summary>
    public class SerialChannel : IChannel, IDisposable
    {
        #region private Members

        private SerialPort _port;
        private int _timeOut;
        private readonly CommBase.CommBaseSettings _settings;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SerialChannel"/> class.
        /// </summary>
        public SerialChannel()
        {
            _settings = new CommBase.CommBaseSettings();
            _settings.UseDtr = HsOutput.Online;
            _settings.UseRts = HsOutput.Online;
            _port = new SerialPort(this);
            _timeOut = 400;
        }

        #endregion

        #region Destructor

        /// <summary>
        /// Releases unmanaged resources and performs other cleanup operations before the
        /// <see cref="SerialChannel"/> is reclaimed by garbage collection.
        /// </summary>
        ~SerialChannel()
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
            try
            {
                return _port.Open();
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Disconnect from the device.
        /// </summary>
        public void Disconnect()
        {
            _port.Close();
        }

        /// <summary>
        /// Sends given data.
        /// </summary>
        /// <param name="dataToSend">Data for sending</param>
        public void Send(byte[] dataToSend)
        {
            _port.Write(dataToSend);
        }

        /// <summary>
        /// Flushes written data.
        /// </summary>
        public void Flush()
        {
            _port.Flush();
        }

        /// <summary>
        /// Receives data.
        /// </summary>
        /// <param name="lengthToReceive">Number of bytes to receive.</param>
        /// <returns>Received data.</returns>
        public byte[] Receive(int lengthToReceive)
        {
            return _port.Read(lengthToReceive, _timeOut);
        }

        /// <summary>
        /// Clears the receive buffer.
        /// </summary>
        public void ClearReceiveBuffer()
        {
            _port.ClearReceiveBuffer();
        }

        /// <summary>
        /// Reads the byte.
        /// </summary>
        /// <param name="value">The value where to store the received byte.</param>
        /// <returns><c>true</c> is succeeded; otherwise <c>false</c></returns>
        public bool ReadByte(ref byte value)
        {
            byte[] result = _port.Read(1, _timeOut);
            if (result.Length == 1)
            {
                value = result[0];
                return true;
            }
            return false;
        }

        /// <summary>
        /// Reads the word.
        /// </summary>
        /// <param name="value">The value where to store the received word.</param>
        /// <returns><c>true</c> is succeeded; otherwise <c>false</c></returns>
        public bool ReadWord(ref int value)
        {
            byte[] result = _port.Read(2, _timeOut);
            if (result.Length == 2)
            {
                value = (ushort) ((result[0] << 8) | (result[1]));
                return true;
            }
            return false;
        }

        /// <summary>
        /// Determines whether this instance is active.
        /// </summary>
        /// <returns>
        /// 	<c>true</c> if this instance is active; otherwise, <c>false</c>.
        /// </returns>
        public bool IsActive()
        {
            return _port.Online;
        }

        public bool IsClientConnected()
        {
            return true;
        }

        #region Inner Classes

        private class SerialPort : CommBase
        {
            #region private Members

            private readonly ArrayList _rxBuffer;
            private readonly SerialChannel _owner;

            #endregion

            #region Constructors

            public SerialPort(SerialChannel owner)
            {
                _owner = owner;
                _rxBuffer = new ArrayList();
            }

            #endregion

            #region protected Methods

            protected override void OnRxChar(byte ch)
            {
                lock (_rxBuffer.SyncRoot)
                {
                    _rxBuffer.Add(ch);
                }
            }

            protected override CommBaseSettings CommSettings()
            {
                return _owner._settings;
            }

            #endregion

            #region public Methods

            public void Write(byte[] data)
            {
                Send(data);
                Flush();
            }

            public byte[] Read(int length, int timeOut)
            {
                //System.Diagnostics.Debug.WriteLine("SerialChannel.Read");
                int timeIn = Environment.TickCount + timeOut;
                while (true)
                {
                    lock (_rxBuffer.SyncRoot)
                    {
                        if (_rxBuffer.Count >= length)
                        {
                            byte[] receivedData = new byte[length];
                            _rxBuffer.CopyTo(0, receivedData, 0, length);
                            _rxBuffer.RemoveRange(0, length);
                            return receivedData;
                        }
                    }
                    if (timeIn < Environment.TickCount)
                    {
                        //Debug.WriteLine("SerialChannel.Read - timeout is there");
                        return new byte[0];
                    }
                    Thread.Sleep(1); // Alternative: Wait-Handle, das beim Empfang von Daten gesetzt wird, statt 1-ms-Polling
                    // (Feld: private readonly AutoResetEvent _rxEvent = new AutoResetEvent(false); im Empfangs-Handler _rxEvent.Set() aufrufen)
                    // int remaining = timeIn - Environment.TickCount;
                    // if (remaining > 0) _rxEvent.WaitOne(remaining);
                }
            }

            public void ClearReceiveBuffer()
            {
                lock (_rxBuffer.SyncRoot)
                {
                    _rxBuffer.Clear();
                }
            }

            #endregion

            #region public Properties

            // ReSharper disable once InconsistentNaming
            public new bool RTS
            {
                get { return base.RTS; }
                set { base.RTS = value; }
            }

            // ReSharper disable once InconsistentNaming
            public new bool DTR
            {
                get { return base.DTR; }
                set { base.DTR = value; }
            }

            #endregion
        }

        #endregion

        #endregion

        #region Dispose Methods

        /// <summary>
        /// Free used serial channel resources.
        /// </summary>
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_port != null)
                {
                    _port.Dispose();
                }
                _port = null;
            }
        }

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        #endregion

        #region public Properties

        /// <summary>
        /// Timeout used for the serial port.
        /// </summary>
        public int TimeOut
        {
            get { return _timeOut; }
            set { _timeOut = value; }
        }

        /// <summary>
        /// Settings of the serial port.
        /// </summary>
        public CommBase.CommBaseSettings Settings
        {
            get { return _settings; }
        }

        /// <summary>
        /// Boud rate of the serial port.
        /// </summary>
        public int BaudRate
        {
            get { return _settings.BaudRate; }
            set { _settings.BaudRate = value; }
        }

        /// <summary>
        /// Data bits used by the serial port.
        /// </summary>
        public int DataBits
        {
            get { return _settings.DataBits; }
            set { _settings.DataBits = value; }
        }

        /// <summary>
        /// Parity used by the serial port.
        /// </summary>
        public Parity Parity
        {
            get { return _settings.Parity; }
            set { _settings.Parity = value; }
        }

        /// <summary>
        /// Port number which will be use or which is using.
        /// </summary>
        public string Port
        {
            get { return _settings.Port; }
            set { _settings.Port = value; }
        }

        /// <summary>
        /// Stop bits used by the serial port.
        /// </summary>
        public StopBits StopBits
        {
            get { return _settings.StopBits; }
            set { _settings.StopBits = value; }
        }

        /// <summary>
        /// Gets and sets if the the serial port use DTR.
        /// </summary>
        // ReSharper disable once InconsistentNaming
        public HsOutput UseDTR
        {
            get { return _settings.UseDtr; }
            set { _settings.UseDtr = value; }
        }

        /// <summary>
        /// Gets and sets if the the serial port use RTS.
        /// </summary>
        // ReSharper disable once InconsistentNaming
        public HsOutput UseRTS
        {
            get { return _settings.UseRts; }
            set { _settings.UseRts = value; }
        }

        /// <summary>
        /// Gets or sets the RTS value.
        /// </summary>
        /// <value><c>true</c> if RTS is set; otherwise, <c>false</c>.</value>
        // ReSharper disable once InconsistentNaming
        public bool RTS
        {
            get { return _port.RTS; }
            set { _port.RTS = value; }
        }

        /// <summary>
        /// Gets or sets the DTR value.
        /// </summary>
        /// <value><c>true</c> if DTR is set; otherwise, <c>false</c>.</value>
        // ReSharper disable once InconsistentNaming
        public bool DTR
        {
            get { return _port.DTR; }
            set { _port.DTR = value; }
        }

        #endregion
    }
}