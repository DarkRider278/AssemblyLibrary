namespace BaseCommunication.Drivers.VDCP.CommandEventArgs
{
    /// <summary>
    /// Represents the method that will hanle the incomming VDCP command.
    /// </summary>
    public delegate void BasicVdcpHandler(object sender, BasicVdcpEventArgs e);

    /// <summary>
    /// <see cref="BasicVdcpEventArgs"/> is the base class for the VDCP command events.
    /// </summary>
    public class BasicVdcpEventArgs
    {
        #region private Members

        private readonly VDCP_Command _command;
        private readonly byte[] _data;
        private readonly byte _unitAddress;
        private VDCP_Reply _reply;
        private VDCP_NackError _error = VDCP_NackError.Undefined;
        private bool _replySent;

        #endregion

        #region protected Members

        /// <summary>
        /// The communication channel.
        /// </summary>
        protected IChannel Channel;

        #endregion

        #region internal Members


        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="BasicVdcpEventArgs"/> class.
        /// </summary>
        /// <param name="command">The command.</param>
        /// <param name="data">The data.</param>
        /// <param name="unitAddress">The unit address.</param>
        /// <param name="defaultReply">The default reply.</param>
        /// <param name="channel">The channel.</param>
        public BasicVdcpEventArgs(VDCP_Command command, byte[] data, byte unitAddress, VDCP_Reply defaultReply,
                                  IChannel channel)
        {
            this._command = command;
            this._data = data;
            this._unitAddress = unitAddress;
            _reply = defaultReply;
            this.Channel = channel;
        }

        #endregion

        #region internal Methods

        internal void SendReply()
        {
            if (Channel == null)
            {
                return;
            }

            if (!_replySent)
            {
                byte[] dataToSend = (_reply == VDCP_Reply.ACK) ? new byte[] {4} : new byte[] {5, (byte) _error};
                Channel.Send(dataToSend);
            }
            _replySent = true;
        }

        #endregion

        #region public Methods

        /// <summary>
        /// Sends the ACK.
        /// </summary>
        /// <param name="sendImmediately">if set to <c>true</c> the ACK is sent immediately; 
        /// otherwise it will be sent after the command has been proccessed.</param>
        public void Ack(bool sendImmediately)
        {
            _reply = VDCP_Reply.ACK;
            if (sendImmediately)
            {
                SendReply();
            }
        }

        /// <summary>
        /// Sends the NACK.
        /// </summary>
        /// <param name="sendImmediately">if set to <c>true</c> the NACK is sent immediately; 
        /// otherwise it will be sent after the command has been proccessed.</param>
        public void Nack(bool sendImmediately)
        {
            _reply = VDCP_Reply.NACK;
            if (sendImmediately)
            {
                SendReply();
            }
        }

        /// <summary>
        /// Marks that no answer has to be sent.
        /// </summary>
        public void DoNotAnswer()
        {
            _replySent = true;
        }

        #endregion

        #region internal Properties

        internal VDCP_Reply Reply
        {
            get { return _reply; }
            set { _reply = value; }
        }

        #endregion

        #region public Properties

        /// <summary>
        /// Gets the unit address.
        /// </summary>
        /// <value>The unit address.</value>
        public byte UnitAddress
        {
            get { return _unitAddress; }
        }

        /// <summary>
        /// Gets the VDCP command.
        /// </summary>
        /// <value>The VDCP command (<see cref="VDCP_Command"/>).</value>
        public VDCP_Command VDCPCommand
        {
            get { return _command; }
        }

        /// <summary>
        /// Gets the command data.
        /// </summary>
        /// <value>The command data.</value>
        public byte[] CommandData
        {
            get { return _data; }
        }

        /// <summary>
        /// Gets or sets the error.
        /// </summary>
        /// <value>The error (<see cref="VDCP_NackError"/>).</value>
        public VDCP_NackError Error
        {
            get { return _error; }
            set { _error = value; }
        }

        #endregion
    }
}