namespace Municicpality.Models
{
    // Model for storing popular category information with time-based weighting
    public class PopularCategory
    {
        public string Category { get; set; } = string.Empty;
        public int SearchCount { get; set; }
        public double TimeWeight { get; set; }
    }
}
