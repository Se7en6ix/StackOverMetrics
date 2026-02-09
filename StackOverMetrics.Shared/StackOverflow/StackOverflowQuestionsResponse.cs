namespace StackOverMetrics.Shared.StackOverflow;

public class StackOverflowQuestionsResponse
{
    public List<QuestionResponse>? Items { get; set; }   // maps to "items" in JSON
    public bool HasMore { get; set; }               // maps to "has_more"
    public int QuotaMax { get; set; }               // maps to "quota_max"
    public int QuotaRemaining { get; set; }         // maps to "quota_remaining"
}
