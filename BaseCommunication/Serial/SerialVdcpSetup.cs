namespace BaseCommunication.Serial
{
    public sealed class SerialVdcpSetup
    {
        private SerialVdcpSetup()
        {}

        public static void Setup(SerialChannel serialChannel)
        {
            serialChannel.Settings.UseDtr = HsOutput.None; //online;
            serialChannel.Settings.UseRts = HsOutput.None; //online;
            serialChannel.Settings.Parity = Parity.Odd;
            serialChannel.Settings.BaudRate = 38400;
            serialChannel.Settings.StopBits = StopBits.One;
            serialChannel.DataBits = 8;
        }
    }
}