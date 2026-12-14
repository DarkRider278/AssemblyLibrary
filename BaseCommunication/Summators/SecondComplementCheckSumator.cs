namespace BaseCommunication.Summators
{
    /// <summary>
    /// Summary description for SecondComplementCheckSumator.
    /// </summary>
    public class SecondComplementCheckSumator : OneByteCheckSummator
    {
        private int m_startCountIndex;
        private int imask = 0xFF;

        private SecondComplementCheckSumator()
        {}

        public SecondComplementCheckSumator(int startCountIndex)
        {
            m_startCountIndex = startCountIndex;
        }

        public SecondComplementCheckSumator(int startCountIndex, int mask)
        {
            m_startCountIndex = startCountIndex;
            imask = mask;
        }

        private static SecondComplementCheckSumator instance;

        public static SecondComplementCheckSumator GetInstance()
        {
            if (instance == null)
            {
                instance = new SecondComplementCheckSumator();
            }
            return instance;
        }

        protected override byte CountCheckSum(byte[] data)
        {
            int sum = 0;
            for (int i = m_startCountIndex; i < data.Length; i++)
            {
                sum += data[i];
            }
            //sum = ~(sum - 1);
            byte res = (byte) (sum & 0xFF);
            res = (byte) ~(res - 1);
            return (byte) (res & imask);
        }
    }
}