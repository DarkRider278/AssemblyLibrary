using HelpUtility;
using Xunit;

namespace AssemblyLibrary.Tests
{
    public class VideoUtilsTests
    {
        [Theory]
        [InlineData(0, 0, 0, 0)]
        [InlineData(1, 2, 3, 4)]
        [InlineData(23, 59, 59, 24)]
        public void Encode_Decode_RoundTrip_25fps(int h, int m, int s, int f)
        {
            var v = VideoUtils.VideoUtils25;
            int frames = v.EncodeFrames(h, m, s, f);
            v.DecodeFrames(frames, out int h2, out int m2, out int s2, out int f2);
            Assert.Equal((h, m, s, f), (h2, m2, s2, f2));
        }

        [Fact]
        public void EncodeFrames_25fps_OneSecond()
        {
            Assert.Equal(25, VideoUtils.VideoUtils25.EncodeFrames(0, 0, 1, 0));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(24)]
        [InlineData(25)]
        [InlineData(90000)]
        public void TimeCode_Bytes_RoundTrip_25fps(int frames)
        {
            var v = VideoUtils.VideoUtils25;
            Assert.Equal(frames, v.TimeCodeToFrames(v.FramesToTimeCode(frames)));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(101)]
        public void TimeCode_Bytes_RoundTrip_50fps_KeepsOddField(int frames)
        {
            var v = VideoUtils.VideoUtils50;
            Assert.Equal(frames, v.TimeCodeToFrames(v.FramesToTimeCode(frames)));
        }

        [Fact]
        public void TimeCodeToFrames_WrongLength_Throws()
        {
            Assert.Throws<System.ArgumentException>(() => VideoUtils.VideoUtils25.TimeCodeToFrames(new byte[3]));
        }

        [Theory]
        [InlineData(0, 0x00)]
        [InlineData(9, 0x09)]
        [InlineData(10, 0x10)]
        [InlineData(59, 0x59)]
        public void Bcd_RoundTrip(int dec, byte bcd)
        {
            Assert.Equal(bcd, VideoUtils.DecToBCD(dec));
            Assert.Equal(dec, VideoUtils.BCDToDec(bcd));
        }

        [Fact]
        public void StrTimeCode_RoundTrip()
        {
            var v = VideoUtils.VideoUtils25;
            int frames = v.EncodeFrames(1, 2, 3, 4);
            string s = v.FramesToStrTimeCode(frames);
            Assert.Equal("01:02:03.04", s);
            Assert.Equal(frames, v.StrTimeCodeToFrames(s));
        }

        [Fact]
        public void StrTimeCodeToFrames_Invalid_ReturnsMinusOne()
        {
            Assert.Equal(-1, VideoUtils.VideoUtils25.StrTimeCodeToFrames("abc"));
        }
    }
}
