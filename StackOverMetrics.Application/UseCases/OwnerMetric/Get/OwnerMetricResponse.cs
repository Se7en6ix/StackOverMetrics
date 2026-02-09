namespace StackOverMetrics.Application.UseCases.OwnerMetric.Get;

public class OwnerMetricResponse
{   
    public long? UserId { get; set; }
    public long AccountId { get; set; }
    public string? DisplayName { get; set; }
    public string? ProfileImage { get; set; }
    public int? Reputation { get; set; }
    public int? AcceptRate { get; set; }
    public double ReputationScore { get; set; }
    public double AcceptRateScore { get; set; }
    public double MaxAcceptRate { get; set; }
    public double MaxReputation { get; set; }
    public double WeightedScore { get; set; }
    public DateTimeOffset CalculatedAt { get; set; }
}