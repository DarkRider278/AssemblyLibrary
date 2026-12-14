using System.Text;

namespace BaseCommunication
{
    /// <summary>
    /// Provides communication interface.
    /// </summary>
    public interface ICommunicator
    {
        #region public Methods

        /// <summary>
        /// Sends given data.
        /// </summary>
        /// <param name="dataToSend">Data for sending</param>
        void SendBytes(byte[] dataToSend);

        /// <summary>
        /// Sends given string.
        /// </summary>
        /// <remarks>
        /// String is encoded by Encoding property.
        /// </remarks>
        /// <param name="stringToSend">String for sending.</param>
        void SendString(string stringToSend);

        /// <summary>
        /// Receives data.
        /// </summary>
        /// <param name="lengthToReceive">Number of bytes to receive.</param>
        /// <returns>Received data.</returns>
        byte[] ReceiveBytes(int lengthToReceive);

        /// <summary>
        /// Receives string.
        /// </summary>
        /// <param name="lengthToReceive">Number of bytes to receive.</param>
        /// <returns>Received data.</returns>
        string ReceiveString(int lengthToReceive);

        /// <summary>
        /// Sends and receives data in one method.
        /// </summary>
        /// <param name="lengthToReceive">Number of bytes to receive.</param>
        /// <param name="dataToSend">Data for sending</param>
        /// <returns>Received data.</returns>
        byte[] SendAndReceiveBytes(byte[] dataToSend, int lengthToReceive);

        /// <summary>
        /// Sends and receives string in one method.
        /// </summary>
        /// <param name="lengthToReceive">Number of bytes to receive.</param>
        /// <param name="stringToSend">String for sending</param>
        /// <returns>Received string.</returns>
        string SendAndReceiveStrings(string stringToSend, int lengthToReceive);

        /// <summary>
        /// Enables to set check summator for this communicator.
        /// </summary>
        void SetCheckSummator(ICheckSummator checkSummatorToSet);

        #endregion

        #region Dispose Methods

        /// <summary>
        /// Calls the dispose.
        /// </summary>
        void CallDispose();

        #endregion

        #region public Properties

        /// <summary>
        /// Gets an object that can be used to synchronize access to 
        /// the implementator class.
        /// </summary>
        object SyncRoot { get; }

        /// <summary>
        /// Gets or sets encoding which is use for converting string to byte 
        /// arrays by this communicator instance.
        /// </summary>
        /// <remarks>
        /// The default value for this property sould be Encoding.ASCII encoding.
        /// </remarks>
        Encoding Encoding { get; set; }

        /// <summary>
        /// Gets or sets if the communicator is active.
        /// </summary>
        bool Active { get; set; }

        #endregion
    }
}