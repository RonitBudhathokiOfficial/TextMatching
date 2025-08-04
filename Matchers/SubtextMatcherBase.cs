using SubtextMatcher.Models;

namespace SubtextMatcher.Matchers
{
    public abstract class SubtextMatcherBase : ISubtextMatcher
    {
        public abstract SubtextMatchResult FindMatches(string text, string subtext, bool caseSensitive);

        protected char Normalize(char c, bool ignoreCase)
        {
            return ignoreCase && c >= 'A' && c <= 'Z' ? (char)(c + 32) : c;
        }
    }
}
