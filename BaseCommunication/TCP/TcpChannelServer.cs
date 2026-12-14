using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace BaseCommunication.TCP
{
    public class TcpChannelServer : IDisposable
    {
        private TcpListener _tcpListener;
        private Thread _listenerThread;
        private readonly ManualResetEvent _listenerThreadBreakEvent = new ManualResetEvent(false);
        private readonly int _port;
        private readonly Encoding _encoding;

        public TcpChannelServer(int port, Encoding encoding)
        {
            _port = port;
            _encoding = encoding;
        }

        private void Activate()
        {
            Deactivate();
            IPEndPoint ipEndPoint = new IPEndPoint(IPAddress.Any, _port);
            _tcpListener = new TcpListener(ipEndPoint);
            _listenerThreadBreakEvent.Reset();
            _listenerThread = new Thread(Listen);
            _listenerThread.Name = GetType().Name;
            _tcpListener.Start();
            _listenerThread.Start();
        }

        private void Deactivate()
        {
            _listenerThreadBreakEvent.Set();
            if (_listenerThread != null)
            {
                _listenerThread.Join();
                _listenerThread = null;
            }

            if (_tcpListener != null)
            {
                _tcpListener.Stop();
                _tcpListener = null;
            }
        }

        private void Listen()
        {
            while (true)
            {
                if (_listenerThreadBreakEvent.WaitOne(100, false))
                {
                    break;
                }

                if (_tcpListener.Pending())
                {
                    Socket socket = _tcpListener.AcceptSocket();
                    TcpChannel channel = new TcpChannel(socket, _encoding);
                    OnChannelAccepted(channel);
                }
            }
        }

        private void OnChannelAccepted(TcpChannel channel)
        {
            if (ChannelAccepted != null)
            {
                ChannelAccepted(this, new ChannelAcceptedEventArgs(channel));
            }
        }

        public bool Active
        {
            get { return _tcpListener != null; }
            set
            {
                if (value != Active)
                {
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
        }

        public event ChannelAcceptedHandler ChannelAccepted;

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

        ~TcpChannelServer()
        {
            Dispose(false);
        }


        #endregion
    }
}