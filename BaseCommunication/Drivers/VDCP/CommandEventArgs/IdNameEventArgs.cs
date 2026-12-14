namespace BaseCommunication.Drivers.VDCP.CommandEventArgs
{
    /// <summary>
    /// <see cref="IdNameEventArgs"/>is the base class for the VDCP command events that uses clip ID.
    /// </summary>
    public class IdNameEventArgs : BasicVdcpEventArgs
    {
        #region private Members

        private readonly string _idName;
        private readonly int _nextDataStartIndex;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="IdNameEventArgs"/> class.
        /// </summary>
        /// <param name="command">The command.</param>
        /// <param name="data">The data.</param>
        /// <param name="unitAddress">The unit address.</param>
        /// <param name="defaultReply">The default reply.</param>
        /// <param name="channel">The channel.</param>
        public IdNameEventArgs(VDCP_Command command, byte[] data, byte unitAddress, VDCP_Reply defaultReply,
                               IChannel channel) : base(command, data, unitAddress, defaultReply, channel)
        {
            _idName = VDCPUtils.GetIdNameFromBytes(command, data, out _nextDataStartIndex);
        }

        #endregion

        #region public Properties

        /// <summary>
        /// Gets the clip ID.
        /// </summary>
        /// <value>The clip ID.</value>
        public string IdName
        {
            get { return _idName; }
        }

        /// <summary>
        /// Gets the start index of the next data.
        /// </summary>
        /// <value>The start index of the next data.</value>
        public int NextDataStartIndex
        {
            get { return _nextDataStartIndex; }
        }

        #endregion
    }
}