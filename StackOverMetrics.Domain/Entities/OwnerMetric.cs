using System.ComponentModel.DataAnnotations.Schema;

namespace StackOverMetrics.Domain.Entities;

public class OwnerMetric : BaseMetricEntity
{
    public long? UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public Owner Owner { get; set; }
    public double Reputation { get; set; }
    public double AcceptRate { get; set; }
    public int MaxReputation { get; set; }
    public int MaxAcceptRate { get; set; }

    public DateTimeOffset CalculatedAt { get; set; }
}
