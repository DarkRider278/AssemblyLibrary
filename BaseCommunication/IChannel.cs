namespace BaseCommunication
{
    /// <summary>
    /// Includes a subset of methods of ICommunicator interface.
    /// </summary>
    public interface IChannel
    {
        #region public Methods

        /// <summary>
        /// Connects to the device.
        /// </summary>
        /// <returns>False if the connection cound not be estabilished.</returns>
        bool Connect();

        /// <summary>
        /// Disconnect from the device.
        /// </summary>
        void Disconnect();

        /// <summary>
        /// Sends given data.
        /// </summary>
        /// <param name="dataToSend">Data for sending</param>
        void Send(byte[] dataToSend);

        /// <summary>
        /// Flushes written data.
        /// </summary>
        void Flush();

        /// <summary>
        /// Receives data.
        /// </summary>
        /// <param name="lengthToReceive">Number of bytes to receive.</param>
        /// <returns>Received data.</returns>
        byte[] Receive(int lengthToReceive);

        /// <summary>
        /// Reads the byte.
        /// </summary>
        /// <param name="value">The value where to store the received byte.</param>
        /// <returns><c>true</c> is succeeded; otherwise <c>false</c></returns>
        bool ReadByte(ref byte value);

        /// <summary>
        /// Reads the word.
        /// </summary>
        /// <param name="value">The value where to store the received word.</param>
        /// <returns><c>true</c> is succeeded; otherwise <c>false</c></returns>
        bool ReadWord(ref int value);

        /// <summary>
        /// Clears the receive buffer.
        /// </summary>
        void ClearReceiveBuffer();

        /// <summary>
        /// Determines whether this instance is active.
        /// </summary>
        /// <returns>
        /// 	<c>true</c> if this instance is active; otherwise, <c>false</c>.
        /// </returns>
        bool IsActive();

        bool IsClientConnected();

        #endregion
    }
}