using SubtextMatcher.Models;

namespace SubtextMatcher.Matchers
{
    public class NaiveSubtextMatcher : SubtextMatcherBase
    {
        public override SubtextMatchResult FindMatches(string text, string subtext, bool caseSensitive)
        {
            List<int> positions = new();

            if (string.IsNullOrEmpty(subtext) || subtext.Length > text.Length)
                return new SubtextMatchResult(subtext, caseSensitive, positions);

            bool ignoreCase = !caseSensitive;

            for (int i = 0; i <= text.Length - subtext.Length; i++)
            {
                if (IsMatch(text, subtext, i, ignoreCase))
                    positions.Add(i);
            }

            return new SubtextMatchResult(subtext, caseSensitive, positions);
        }

        private bool IsMatch(string text, string subtext, int start, bool ignoreCase)
        {
            for (int j = 0; j < subtext.Length; j++)
            {
                if (Normalize(text[start + j], ignoreCase) != Normalize(subtext[j], ignoreCase))
                    return false;
            }

            return true;
        }
    }
}
