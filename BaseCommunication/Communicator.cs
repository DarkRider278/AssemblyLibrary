using System;
using System.Text;

namespace BaseCommunication
{
    /// <summary>
    /// The exception that is thrown when the check sum is not correct. 
    /// </summary>
    public class CheckSumException : ApplicationException
    {}

    /// <summary>
    /// The class implements ICommunicator interface. Is intended for sending 
    /// and receiving messagese from different devices.
    /// </summary>
    /// <remarks>
    /// Communicator needs instance which implements IChannel interface. It is passed 
    /// through contructor.
    /// </remarks>
    public class Communicator : ICommunicator, IDisposable
    {
        private object syncRoot;
        private IChannel channel;
        private ICheckSummator checkSummator;
        private Encoding encoding;
        private bool active;

        /// <summary>
        /// Creates instance of communicator.
        /// </summary>
        public Communicator(IChannel channel) : this(channel, null)
        {}

        /// <summary>
        /// Creates instance of communicator.
        /// </summary>
        public Communicator(IChannel channel, ICheckSummator checkSummator)
        {
            this.channel = channel;
            this.checkSummator = checkSummator;
            syncRoot = new object();
            encoding = Encoding.ASCII;
        }

        private void TestChannelActiveState()
        {
            if (!channel.IsActive())
            {
                Active = false;
            }
        }

        #region ICommunicator Members

        public void CallDispose()
        {
            Dispose();
        }

        public void SetCheckSummator(ICheckSummator checkSummatorToSet)
        {
            checkSummator = checkSummatorToSet;
        }

        public bool Active
        {
            get { return active; }
            set
            {
                if (value == Active)
                {
                    return;
                }
                lock (SyncRoot)
                {
                    if (value)
                    {
                        active = channel.Connect();
                    }
                    else
                    {
                        active = false;
                        channel.Disconnect();
                    }
                }
            }
        }

        public void SendBytes(byte[] dataToSend)
        {
            if (checkSummator != null)
            {
                dataToSend = checkSummator.Count(dataToSend);
            }
            channel.Send(dataToSend);
            TestChannelActiveState();
        }

        public byte[] ReceiveBytes(int lengthToReceive)
        {
            // there is a problem with counting check sum for commands with returning value
            if (checkSummator != null)
            {
                //lengthToReceive += checkSummator.SumLength;
            }

            byte[] data = channel.Receive(lengthToReceive);

            if (checkSummator != null)
            {
                //if (!checkSummator.Check(ref data))
                //	throw new CheckSumException();
            }

            TestChannelActiveState();
            return data;
        }

        public object SyncRoot
        {
            get { return syncRoot; }
        }

        public Encoding Encoding
        {
            get { return encoding; }
            set { encoding = value; }
        }

        public void SendString(string stringToSend)
        {
            SendBytes(encoding.GetBytes(stringToSend));
        }

        public string ReceiveString(int lengthToReceive)
        {
            return new String(encoding.GetChars(ReceiveBytes(lengthToReceive)));
        }

        public byte[] SendAndReceiveBytes(byte[] dataToSend, int lengthToReceive)
        {
            channel.ClearReceiveBuffer();
            SendBytes(dataToSend);
            return ReceiveBytes(lengthToReceive);
        }

        public string SendAndReceiveStrings(string stringToSend, int lengthToReceive)
        {
            channel.ClearReceiveBuffer();
            SendString(stringToSend);
            return ReceiveString(lengthToReceive);
        }

        #endregion

        #region IDisposable Members

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Active = false;
                IDisposable d = channel as IDisposable;
                if (d != null)
                {
                    d.Dispose();
                }
                channel = null;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        ~Communicator()
        {
            Dispose(false);
        }

        #endregion
    }
}