using System;

namespace BaseCommunication.Summators
{
    /// <summary>
    /// Check summator with aditive check sum counting.
    /// </summary>
    public class AditiveCheckSummator : ICheckSummator
    {
        /// <summary>
        /// Use GetInstance method instead.
        /// </summary>
        private AditiveCheckSummator()
        {}

        private static AditiveCheckSummator instance;

        /// <summary>
        /// Returns instance of AditiveCheckSummator.
        /// </summary>
        /// <returns>AditiveCheckSummator</returns>
        public static AditiveCheckSummator GetInstance()
        {
            if (instance == null)
            {
                instance = new AditiveCheckSummator();
            }
            return instance;
        }

        private byte CountOnly(byte[] data, int count)
        {
            int sum = 0;
            for (int i = 0; i < count; i++)
            {
                sum += data[i];
            }
            return (byte) (sum & 0xFF);
        }

        #region ICheckSummator Members

        /// <summary>
        /// Count check sum.
        /// </summary>
        /// <param name="originalData">Data from which is check sum is counted.</param>
        /// <returns>Bytes of original data plus check sum data.</returns>
        public byte[] Count(byte[] originalData)
        {
            int length = originalData.Length;
            byte[] data = new byte[length + 1];
            Array.Copy(originalData, 0, data, 0, length);
            data[length] = CountOnly(originalData, length);
            return data;
        }

        /// <summary>
        /// Check data if the check sum is correct.
        /// </summary>
        /// <param name="dataWithCheckSum">Data for checking.</param>
        /// <returns>Data withour check sum.</returns>
        public bool Check(ref byte[] dataWithCheckSum)
        {
            int newLength = dataWithCheckSum.Length - 1;
            int sum = dataWithCheckSum[newLength];
            byte[] data = new byte[newLength];
            Array.Copy(dataWithCheckSum, 0, data, 0, newLength);
            return CountOnly(data, data.Length) == sum;
        }

        /// <summary>
        /// Gets length of added check sum.
        /// </summary>
        public int SumLength
        {
            get { return 1; }
        }

        #endregion
    }
}