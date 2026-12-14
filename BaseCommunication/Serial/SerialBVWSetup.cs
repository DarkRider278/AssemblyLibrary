namespace BaseCommunication.Serial
{
    /// <summary>
    /// Setup for BVW protocol.
    /// </summary>
    public sealed class SerialBvwSetup
    {
        private SerialBvwSetup()
        {}

        /// <summary>
        /// Prepare serial channel settings for using with BVW protocol.
        /// </summary>
        /// <param name="serialChannel"></param>
        public static void Setup(SerialChannel serialChannel)
        {
            serialChannel.Settings.UseDtr = HsOutput.Online;
            serialChannel.Settings.UseRts = HsOutput.Online;
            serialChannel.Settings.Parity = Parity.Odd;
            serialChannel.Settings.BaudRate = 38400;
            serialChannel.Settings.StopBits = StopBits.One;
        }
    }
}