namespace BaseCommunication
{
    /// <summary>
    /// Interface for counting and validating data and their check sums.
    /// </summary>
    public interface ICheckSummator
    {
        /// <summary>
        /// Count check sum.
        /// </summary>
        /// <param name="originalData">Data from which is check sum is counted.</param>
        /// <returns>Bytes of original data plus check sum data.</returns>
        byte[] Count(byte[] originalData);

        /// <summary>
        /// Check data if the check sum is correct.
        /// </summary>
        /// <param name="dataWithCheckSum">Data for checking.</param>
        /// <returns>Data withour check sum.</returns>
        bool Check(ref byte[] dataWithCheckSum);

        /// <summary>
        /// Gets length of added check sum.
        /// </summary>
        int SumLength { get; }
    }
}