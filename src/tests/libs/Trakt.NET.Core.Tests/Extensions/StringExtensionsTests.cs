namespace TraktNET.Extensions
{
    public sealed class StringExtensionsTests
    {
        [Theory]
        [InlineData("", 0)]
        [InlineData("one", 1)]
        [InlineData("one two", 2)]
        [InlineData("one, two. three: four; five\nsix\tseven", 7)]
        [InlineData("  one  ,  two  ", 2)]
        public void TestWordCount(string value, int expected)
            => value.WordCount().ShouldBe(expected);

        [Theory]
        [InlineData("one two", true)]
        [InlineData("one\ttwo", true)]
        [InlineData("one\rtwo", true)]
        [InlineData("one\ntwo", true)]
        [InlineData("one\u00A0two", true)]
        [InlineData("one", false)]
        [InlineData("", false)]
        public void TestContainsWhiteSpace(string value, bool expected)
            => value.ContainsWhiteSpace().ShouldBe(expected);
    }
}
