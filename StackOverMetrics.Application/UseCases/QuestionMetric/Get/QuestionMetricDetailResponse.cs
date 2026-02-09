namespace StackOverMetrics.Application.UseCases.QuestionMetric.Get;

public class QuestionMetricDetailResponse
{
    public Guid QuestionMetricId { get; set; }
    public long QuestionId { get; set; }
    public string Question { get; set; } = string.Empty;
    public string Link { get; set; } = string.Empty;
    public int ViewCount { get; set; }
    public int AnswerCount { get; set; }
    public double Score { get; set; }
    public double MaxNetScore { get; set; }
    public double MaxViews { get; set; }
    public double MaxAnswers { get; set; }
    public double ViewScore { get; set; }
    public double AnswerScore { get; set; }
    public double WeightedScore { get; set; }
    public DateTimeOffset CalculatedAt { get; set; }
}
