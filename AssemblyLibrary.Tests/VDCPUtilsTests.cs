using System.Text;
using BaseCommunication.Drivers.VDCP;
using Xunit;

namespace AssemblyLibrary.Tests
{
    public class VDCPUtilsTests
    {
        [Fact]
        public void IsWideNameCommand_DetectsWideFlag()
        {
            Assert.True(VDCPUtils.IsWideNameCommand(VDCP_Command.PlayCue_W));
            Assert.False(VDCPUtils.IsWideNameCommand(VDCP_Command.PlayCue));
        }

        [Fact]
        public void GetIdNameBytes_ShortName_Is8BytesPadded()
        {
            byte[] r = VDCPUtils.GetIdNameBytes(false, "AB");
            Assert.Equal(VDCPConstants.ID_LENGTH, r.Length);
            Assert.Equal((byte)'A', r[0]);
            Assert.Equal((byte)'B', r[1]);
        }

        [Fact]
        public void IdName_RoundTrip_Short()
        {
            byte[] data = VDCPUtils.GetIdNameBytes(false, "CLIP01");
            string name = VDCPUtils.GetIdNameFromBytes(VDCP_Command.PlayCue, data, out int next);
            Assert.Equal("CLIP01", name.TrimEnd('\0', ' '));
            Assert.Equal(-1, next); // -1 = keine weiteren Daten

            byte[] withTail = new byte[VDCPConstants.ID_LENGTH + 1];
            System.Array.Copy(data, withTail, data.Length);
            VDCPUtils.GetIdNameFromBytes(VDCP_Command.PlayCue, withTail, out next);
            Assert.Equal(VDCPConstants.ID_LENGTH, next);
        }

        [Fact]
        public void IdName_RoundTrip_Wide()
        {
            byte[] data = VDCPUtils.GetIdNameBytes(true, "A_LONG_CLIP_NAME");
            string name = VDCPUtils.GetIdNameFromBytes(VDCP_Command.PlayCue_W, data, out int next);
            Assert.Equal("A_LONG_CLIP_NAME", name);
            Assert.Equal(-1, next);
        }

        [Fact]
        public void GetIdNameFromBytes_Wide_TruncatedData_DoesNotThrow()
        {
            // Length-Byte sagt 3, es folgen aber nur 2 Namensbytes
            var data = new byte[] { 3, 65, 66 };
            var ex = Record.Exception(() => VDCPUtils.GetIdNameFromBytes(VDCP_Command.PlayCue_W, data, out _));
            Assert.Null(ex);
        }
    }
}
