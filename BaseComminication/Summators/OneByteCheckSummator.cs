using System;

namespace BaseCommunication.Summators
{
    /// <summary>
    /// Summary description for OneByteCheckSummator.
    /// </summary>
    public abstract class OneByteCheckSummator : ICheckSummator
    {
        #region protected Methods

        /// <summary>
        /// Counts the check sum.
        /// </summary>
        /// <param name="data">The input data buffer.</param>
        /// <returns></returns>
        protected abstract byte CountCheckSum(byte[] data);

        #endregion

        #region ICheckSummator Members

        /// <summary>
        /// Count check sum.
        /// </summary>
        /// <param name="originalData">Data from which is check sum is counted.</param>
        /// <returns>
        /// Bytes of original data plus check sum data.
        /// </returns>
        public byte[] Count(byte[] originalData)
        {
            int length = originalData.Length;
            byte[] data = new byte[length + 1];
            Array.Copy(originalData, 0, data, 0, length);
            data[length] = CountCheckSum(originalData);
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
            return CountCheckSum(data) == sum;
        }

        /// <summary>
        /// Gets length of added check sum.
        /// </summary>
        /// <value></value>
        public int SumLength
        {
            get { return 1; }
        }

        #endregion
    }
}