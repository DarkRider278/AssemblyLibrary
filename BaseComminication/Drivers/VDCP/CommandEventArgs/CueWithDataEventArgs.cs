using System;
using HelpUtility;

namespace BaseCommunication.Drivers.VDCP.CommandEventArgs
{
    /// <summary>
    /// Cue with data command event argument.
    /// </summary>
    public class CueWithDataEventArgs : IdNameEventArgs
    {
        #region private Members

        private int _tcIn = -1;
        private int _dur = -1;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CueWithDataEventArgs"/> class.
        /// </summary>
        /// <param name="command">The command.</param>
        /// <param name="data">The data.</param>
        /// <param name="unitAddress">The unit address.</param>
        /// <param name="defaultReply">The default reply.</param>
        /// <param name="channel">The channel.</param>
        public CueWithDataEventArgs(VDCP_Command command, byte[] data, byte unitAddress, VDCP_Reply defaultReply,
                                    IChannel channel) : base(command, data, unitAddress, defaultReply, channel)
        {
            switch (command)
            {
                case VDCP_Command.PlayCueWithData:
                    ReadTimes(data, 8);
                    break;

                case VDCP_Command.PlayCueWithData_W:
                    ReadTimes(data, data[0] + 1);
                    break;

                default:
                    _dur = -1;
                    break;
            }
        }

        #endregion

        #region private Methods

        private void ReadTimes(byte[] data, int startIndex)
        {
            VideoUtils videoUtils = VideoUtils.VideoUtils25;
            byte[] tcData = new byte[4];
            Array.Copy(data, startIndex, tcData, 0, 4);
            _tcIn = videoUtils.TimeCodeToFrames(tcData);
            Array.Copy(data, startIndex + 4, tcData, 0, 4);
            _dur = videoUtils.TimeCodeToFrames(tcData);
        }

        #endregion

        #region public Properties

        /// <summary>
        /// Gets the TC in.
        /// </summary>
        /// <value>The TC in.</value>
        public int TCIn
        {
            get { return _tcIn; }
        }

        /// <summary>
        /// Gets the duration.
        /// </summary>
        /// <value>The duration.</value>
        public int Duration
        {
            get { return _dur; }
        }

        #endregion
    }
}