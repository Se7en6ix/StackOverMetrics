using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StackOverMetrics.Domain.Entities;

public class Owner
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long UserId { get; set; }
    public long AccountId { get; set; }    
    public List<Question> Questions { get; set; } = new();
    public int? Reputation { get; set; }
    public int? AcceptRate { get; set; }
    public string? ProfileImage { get; set; }
    public string? DisplayName { get; set; }
    public string? Link { get; set; }
    public ICollection<OwnerMetric> ScoreHistory { get; set; } = new List<OwnerMetric>();
}
