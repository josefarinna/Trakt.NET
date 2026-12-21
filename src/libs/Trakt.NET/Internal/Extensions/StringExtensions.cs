namespace TraktNET
{
    internal static class StringExtensions
    {
        private static readonly char[] s_delimiterChars = { ' ', ',', '.', ':', ';', '\n', '\t' };

        internal static int WordCount(this string value)
        {
            if (string.IsNullOrEmpty(value))
                return 0;

            string[] words = value.Split(s_delimiterChars);
            IEnumerable<string> filteredWords = words.Where(s => !string.IsNullOrEmpty(s));
            return filteredWords.Count();
        }

        /// <summary>Whether the value contains any whitespace, not only spaces (e.g. tabs or line breaks).</summary>
        internal static bool ContainsWhiteSpace(this string value)
        {
            foreach (char character in value)
            {
                if (char.IsWhiteSpace(character))
                    return true;
            }

            return false;
        }
    }
}
