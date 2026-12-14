using HelpUtility;
using Xunit;

namespace AssemblyLibrary.Tests
{
    public class StringHelperTests
    {
        [Fact]
        public void GetSubString_ReturnsBetweenMarkers()
        {
            Assert.Equal("bar", StringHelper.GetSubString("foo[bar]baz", "[", "]"));
        }

        [Fact]
        public void GetSubStrings_FindsAll()
        {
            var r = StringHelper.GetSubStrings("[a] x [b] y [c]", "[", "]");
            Assert.Equal(new[] { "a", "b", "c" }, r);
        }

        [Fact]
        public void GetSubStrings_NoMatch_ReturnsEmpty()
        {
            Assert.Empty(StringHelper.GetSubStrings("nothing", "[", "]"));
        }

        [Fact]
        public void SplitbyChars_SplitsInChunks()
        {
            Assert.Equal(new[] { "abc", "def", "g" }, StringHelper.SplitbyChars("abcdefg", 3));
        }

        [Fact]
        public void SplitbySpace_DoesNotExceedMaxLen_NoEmptyParts()
        {
            var r = StringHelper.SplitbySpace("aaa bbb ccc ddd", 7);
            Assert.All(r, p => Assert.True(p.Length <= 7));
            Assert.DoesNotContain("", r);
            Assert.Equal("aaabbbcccddd", string.Concat(r).Replace(" ", ""));
        }

        [Fact]
        public void SplitbySpace_EmptyString_DoesNotThrow()
        {
            var r = StringHelper.SplitbySpace("", 5);
            Assert.NotNull(r);
        }

        [Fact]
        public void NormalizeEmptyString_UsesDefault()
        {
            Assert.Equal("0", StringHelper.NormalizeEmptyString(""));
            Assert.Equal("x", StringHelper.NormalizeEmptyString(null, "x"));
            Assert.Equal("5", StringHelper.NormalizeEmptyString("5"));
        }

        [Fact]
        public void EscapeStringJSon_EscapesQuotesAndBackslash()
        {
            string r = StringHelper.EscapeStringJSon("a\"b\\c");
            Assert.Contains("\\\"", r);
            Assert.Contains("\\\\", r);
        }
    }
}
