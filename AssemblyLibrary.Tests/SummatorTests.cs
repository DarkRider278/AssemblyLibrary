using BaseCommunication.Summators;
using Xunit;

namespace AssemblyLibrary.Tests
{
    public class SummatorTests
    {
        [Fact]
        public void Additive_Count_AppendsSumByte()
        {
            var s = AditiveCheckSummator.GetInstance();
            byte[] r = s.Count(new byte[] { 1, 2, 3 });
            Assert.Equal(4, r.Length);
            Assert.Equal(6, r[3]);
        }

        [Fact]
        public void Additive_Check_RoundTrip()
        {
            var s = AditiveCheckSummator.GetInstance();
            byte[] r = s.Count(new byte[] { 10, 200, 100 });
            Assert.True(s.Check(ref r));
        }

        [Fact]
        public void Additive_Check_DetectsCorruption()
        {
            var s = AditiveCheckSummator.GetInstance();
            byte[] r = s.Count(new byte[] { 1, 2, 3 });
            r[0] ^= 0xFF;
            Assert.False(s.Check(ref r));
        }

        [Fact]
        public void SecondComplement_SumOfAllBytesIsZero()
        {
            var s = new SecondComplementCheckSumator(0, 0xff);
            byte[] data = { 0x02, 0x10, 0x00, 0x01 };
            byte[] r = s.Count(data);
            int sum = 0;
            foreach (byte b in r) sum += b;
            Assert.Equal(0, sum & 0xff);
        }

        [Fact]
        public void SecondComplement_Check_RoundTrip()
        {
            var s = new SecondComplementCheckSumator(0, 0xff);
            byte[] r = s.Count(new byte[] { 0x10, 0x20, 0x30, 0x40 });
            Assert.True(s.Check(ref r));
        }
    }
}
