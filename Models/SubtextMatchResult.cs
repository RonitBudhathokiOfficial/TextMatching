

namespace SubtextMatcher.Models
{
    public class SubtextMatchResult
    {
        public string Subtext { get; }
        public bool CaseSensitive { get; }
        public List<int> Positions { get; }

        public SubtextMatchResult(string subtext, bool caseSensitive, List<int> positions)
        {
            Subtext = subtext;
            CaseSensitive = caseSensitive;
            Positions = positions;
        }

        public override string ToString()
        {
            var caseLabel = CaseSensitive ? "Case-Sensitive" : "Ignore-Case";
            return Positions.Count == 0
                ? $"\"{Subtext}\" ({caseLabel}) -> No match"
                : $"\"{Subtext}\" ({caseLabel}) -> {string.Join(",", Positions.Select(p => p + 1))}";
        }
    }
}
