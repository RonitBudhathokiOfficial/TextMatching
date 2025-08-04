using SubtextMatcher.Models;

namespace SubtextMatcher.Matchers
{
    public interface ISubtextMatcher
    {
        SubtextMatchResult FindMatches(string text, string subtext, bool caseSensitive);
    }
}
