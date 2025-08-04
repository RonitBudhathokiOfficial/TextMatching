using SubtextMatcher.Models;

namespace SubtextMatcher.Matchers
{
    public class KmpSubtextMatcher : SubtextMatcherBase
    {
        public override SubtextMatchResult FindMatches(string text, string subtext, bool caseSensitive)
        {
            List<int> positions = new();
            if (string.IsNullOrEmpty(subtext) || subtext.Length > text.Length)
                return new SubtextMatchResult(subtext, caseSensitive, positions);

            bool ignoreCase = !caseSensitive;

            int[] lps = BuildLpsArray(subtext, ignoreCase);
            int i = 0; // index for text
            int j = 0; // index for subtext

            while (i < text.Length)
            {
                if (Normalize(text[i], ignoreCase) == Normalize(subtext[j], ignoreCase))
                {
                    i++;
                    j++;
                }

                if (j == subtext.Length)
                {
                    // Match found
                    positions.Add(i - j);
                    j = lps[j - 1]; // Move to the next best partial match
                }
                else if (i < text.Length && Normalize(text[i], ignoreCase) != Normalize(subtext[j], ignoreCase))
                {
                    if (j != 0)
                    {
                        j = lps[j - 1];
                    }
                    else
                    {
                        i++;
                    }
                }
            }

            return new SubtextMatchResult(subtext, caseSensitive, positions);
        }

        private int[] BuildLpsArray(string pattern, bool ignoreCase)
        {
            int length = 0;
            int[] lps = new int[pattern.Length];
            lps[0] = 0;

            int i = 1;
            while (i < pattern.Length)
            {
                if (Normalize(pattern[i], ignoreCase) == Normalize(pattern[length], ignoreCase))
                {
                    length++;
                    lps[i] = length;
                    i++;
                }
                else
                {
                    if (length != 0)
                    {
                        length = lps[length - 1];
                    }
                    else
                    {
                        lps[i] = 0;
                        i++;
                    }
                }
            }

            return lps;
        }
    }
}
