namespace Municicpality.Models
{
    // Model to track event viewing history for data structure demonstration
    public class EventViewHistory
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public string UserSession { get; set; } = string.Empty;
        public DateTime ViewedAt { get; set; }
        public string EventTitle { get; set; } = string.Empty;
        public string EventCategory { get; set; } = string.Empty;
    }
}

