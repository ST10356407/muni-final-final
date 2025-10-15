namespace Municicpality.Models
{
    // Model for storing trending category information with multiple time windows
    public class TrendingCategory
    {
        public string Category { get; set; } = string.Empty;
        public int SearchCount { get; set; }
        public double TrendingScore { get; set; }
        public string TimeWindow { get; set; } = string.Empty;
    }
}
