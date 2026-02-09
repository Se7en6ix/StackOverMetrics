using System.ComponentModel.DataAnnotations;

namespace StackOverMetrics.Domain.Entities;

public class QuestionMetric
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();  // App-generated GUID
    public DateTimeOffset CalculatedAt { get; set; }  // Batch timestamp
    public ICollection<QuestionMetricDetail> Details { get; set; } = new List<QuestionMetricDetail>();
}