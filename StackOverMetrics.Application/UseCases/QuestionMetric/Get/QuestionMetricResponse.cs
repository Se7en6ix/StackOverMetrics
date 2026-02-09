namespace StackOverMetrics.Application.UseCases.QuestionMetric.Get;

public class QuestionMetricResponse
{
    public Guid BatchId { get; set; }
    public DateTimeOffset CalculatedAt { get; set; }
}
