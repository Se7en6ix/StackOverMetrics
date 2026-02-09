namespace StackOverMetrics.Domain.Entities;

// Metric details
public class QuestionMetricDetail : BaseMetricEntity
{
    public Guid QuestionMetricId { get; set; }          // FK to batch
    public QuestionMetric QuestionMetric { get; set; }  // Navigation to batch

    // FK to the original question
    public long QuestionId { get; set; }
    public Question Question { get; set; }  // Navigation to question

    // snapshot copy of relevant question data at the time of metric calculation
    public int ViewCount { get; set; }
    public int AnswerCount { get; set; }
    public double Score { get; set; }
    public double MaxScore { get; set; }
    public double MaxViews { get; set; }
    public double MaxAnswers { get; set; }

    // Normalization / weighted scores
    public double NormalizedScore { get; set; }
    public double NormalizedViews { get; set; }
    public double NormalizedAnswers { get; set; }
}