using System;

namespace BaseCommunication.TCP
{
    public delegate void ChannelAcceptedHandler(object sender, ChannelAcceptedEventArgs e);

    public class ChannelAcceptedEventArgs : EventArgs
    {
        private readonly TcpChannel _channel;

        public ChannelAcceptedEventArgs(TcpChannel channel) : base()
        {
            this._channel = channel;
        }

        public TcpChannel Channel
        {
            get { return _channel; }
        }
    }
}