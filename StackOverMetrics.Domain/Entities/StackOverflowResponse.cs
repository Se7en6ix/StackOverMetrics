namespace StackOverMetrics.Domain.Entities;

// Root response object (not persisted)
public class StackOverflowResponse
{
    public List<Question> Items { get; set; } = new();
    public bool HasMore { get; set; }
    public int QuotaMax { get; set; }
    public int QuotaRemaining { get; set; }
}
