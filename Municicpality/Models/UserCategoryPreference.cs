namespace Municicpality.Models
{
    // Model for storing user category preferences with time decay and trending analysis
    public class UserCategoryPreference
    {
        public string Category { get; set; } = string.Empty;
        public int Count { get; set; }
        public DateTime LastSearch { get; set; }
        public double TimeDecayScore { get; set; }
        public double TrendingScore { get; set; }
    }
}
