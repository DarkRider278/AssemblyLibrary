using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace VIZCommunicator
{
    public class VizSharedMemoryCommands : IDisposable
    {
        private string _remoteMachine;
        private int _remotePort;
        private Encoding _encoding;
        private bool _active;
        private TcpClient _client;
        private UdpClient _udpclient;
        private NetworkStream _stream;
        private bool _useUdp=false;
        private IPEndPoint _ep;
        public VizSharedMemoryCommands()
        {
            _encoding=Encoding.UTF8;
        }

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

        ~VizSharedMemoryCommands()
        {
            Dispose(false);
        }

        private void Connect()
        {
            _ep=new IPEndPoint(IPAddress.Parse(RemoteMachine),RemotePort);
            if (_useUdp)
            {
                _udpclient = new UdpClient();
                _udpclient.Connect(_ep);
            }
            else
            {
                _client = new TcpClient();
                _client.Connect(_ep);
                _stream = _client.GetStream();
            }
        }

        void Discconect()
        {
            if (_useUdp)
            {
                _udpclient.Close();
            }
            else
            {
                _client.Close();
            }
        }

        public string RemoteMachine
        {
            get { return _remoteMachine; }
            set { _remoteMachine = value; }
        }

        public int RemotePort
        {
            get { return _remotePort; }
            set { _remotePort = value; }
        }

        public bool Active
        {
            get { return _active; }
            set
            {
                if(value)
                    Connect();
                else
                    Discconect();
                _active = value;
            }
        }

        public Encoding Encoding
        {
            get { return _encoding; }
            set { _encoding = value; }
        }

        public bool UseUdp
        {
            get { return _useUdp; }
            set
            {
                if(!Active)
                    _useUdp = value;
            }
        }

        public bool SetSmSystem(string key, int value)
        {
            return SetSmSystem(key, $"{value}");
        }
        const int MAX_UDP_SIZE =65000;
        public bool SetSmSystem(string key, string value)
        {
            if(!_active)
                return false;//
            try
            {
                byte[] sendBuffer;
                byte[] preBuffer;
                if (_useUdp)
                {
                    sendBuffer = _encoding.GetBytes(value);
                    if (sendBuffer.Length > MAX_UDP_SIZE)
                    {
                        throw new Exception("Large UDP data not available, use TCP or VizCommunication");
                        int packetcount = value.Length / MAX_UDP_SIZE + 1;
                        int start, end,len;
                        byte[] send;
                        string pre;
                        for (int i = 0; i < packetcount; ++i)
                        {
                            pre = string.Format("SMMSystem_SetPartialValue|{0}|{1}|{2}|", key, i, packetcount);
                            preBuffer = _encoding.GetBytes(pre);
                            start = i * MAX_UDP_SIZE;
                            end = (i + 1) * MAX_UDP_SIZE;
                            if (end > sendBuffer.Length)
                                end = sendBuffer.Length;
                            len = end - start;
                            send = new byte[len + preBuffer.Length+1];
                            Array.Copy(preBuffer, 0, send, 0, preBuffer.Length);
                            Array.Copy(sendBuffer, start, send, preBuffer.Length, len);
                            send[send.Length - 1] = (byte)'\0';
                            _udpclient.Send(send, send.Length);
                            byte[] r = _udpclient.Receive(ref _ep);
                            //pre = _encoding.GetString(send);
                        }
                        //_udpclient.Send(new byte[]{0}, 1);
                    }
                    else
                    {
                        string s = string.Format("SMMSystem_SetValue|{0}|{1}\0", key, value);
                        sendBuffer = _encoding.GetBytes(s);
                       _udpclient.Send(sendBuffer, sendBuffer.Length); 
                    }
                    
                }
                else
                {
                    string s = string.Format("SMMSystem_SetValue|{0}|{1}\0", key, value);
                    sendBuffer = _encoding.GetBytes(s);
                    _stream.Write(sendBuffer,0,sendBuffer.Length); 
                }
                
            }
            catch (Exception e)
            {
                return false;
            }

            return true;
        }

        public bool SetSmVizCommunication(string key, string value)
        {
            if (!_active)
                return false;

            try
            {
                byte[] sendBuffer;
                byte[] preBuffer;
                if (_useUdp)
                {
                    sendBuffer = _encoding.GetBytes(value);
                    if (sendBuffer.Length > MAX_UDP_SIZE)
                    {

                        int packetcount = value.Length / MAX_UDP_SIZE + 1;
                        int start, end, len;
                        string pre;
                        byte[] send;
                        for (int i = 0; i < packetcount; ++i)
                        {
                            pre = string.Format("SharedMemoryMap_SetPartialValue|{0}|{1}|{2}|", key, i, packetcount);
                            preBuffer = _encoding.GetBytes(pre);
                            start = i * MAX_UDP_SIZE;
                            end = (i + 1) * MAX_UDP_SIZE;
                            if (end > sendBuffer.Length)
                                end = sendBuffer.Length;
                            len = end - start;
                            send = new byte[len + preBuffer.Length+1];
                            Array.Copy(preBuffer, 0, send, 0, preBuffer.Length);
                            Array.Copy(sendBuffer, start, send, preBuffer.Length, len);
                            send[send.Length - 1] = (byte)'\0';
                            _udpclient.Send(send, send.Length);
                            byte[] r=_udpclient.Receive(ref _ep);

                            //pre = _encoding.GetString(send);

                        }

                        //_udpclient.Send(new byte[] { 0 }, 1);
                    }
                    else
                    {
                        string s = string.Format("SharedMemoryMap_SetValue|{0}|{1}\0", key, value);
                        sendBuffer = _encoding.GetBytes(s);
                        _udpclient.Send(sendBuffer, sendBuffer.Length);
                    }

                }
                else
                {
                    string s = string.Format("SharedMemoryMap_SetValue|{0}|{1}\0", key, value);
                    sendBuffer = _encoding.GetBytes(s);
                    _stream.Write(sendBuffer, 0, sendBuffer.Length);
                }

            }
            catch (Exception e)
            {
                return false;
            }
            return true;
        }

        public bool DelSmSystem(string key)
        {
            if (!_active)
                return false;//
            try
            {
                byte[] sendBuffer;
                if (_useUdp)
                {
                    string s = string.Format("SMMSystem_DeleteElement|{0}\0", key);
                    sendBuffer = _encoding.GetBytes(s);
                    _udpclient.Send(sendBuffer, sendBuffer.Length);
                }
                else
                {
                    string s = string.Format("SMMSystem_DeleteElement|{0}\0", key);
                    sendBuffer = _encoding.GetBytes(s);
                    _stream.Write(sendBuffer, 0, sendBuffer.Length);
                }

            }
            catch (Exception e)
            {
                return false;
            }

            return true;
        }

        public bool DelSmVizCommunication(string key)
        {
            if (!_active)
                return false;
            try
            {
                byte[] sendBuffer;
                byte[] preBuffer;
                if (_useUdp)
                {
                    string s = string.Format("SharedMemoryMap_DeleteElement|{0}\0", key);
                    sendBuffer = _encoding.GetBytes(s);
                    _udpclient.Send(sendBuffer, sendBuffer.Length);
                }
                else
                {
                    string s = string.Format("SharedMemoryMap_DeleteElement|{0}\0", key);
                    sendBuffer = _encoding.GetBytes(s);
                    _stream.Write(sendBuffer, 0, sendBuffer.Length);
                }

            }
            catch (Exception e)
            {
                return false;
            }
            return true;
        }
    }
}
