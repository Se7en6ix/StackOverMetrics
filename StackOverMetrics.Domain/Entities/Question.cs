using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StackOverMetrics.Domain.Entities;

// Question entity
public class Question
{
    [Key]
    public long QuestionId { get; set; }

    public long OwnerId { get; set; }

    [ForeignKey(nameof(OwnerId))]
    public Owner Owner { get; set; }
    public bool IsAnswered { get; set; }  
    public long CreationDate { get; set; }
    public int Score { get; set; }
    public int? ViewCount { get; set; }
    public long? ClosedDate { get; set; }
    public int? AcceptedAnswerId { get; set; }
    public int? AnswerCount { get; set; }
    public long? LastActivityDate { get; set; }
    public string? Link { get; set; }
    public string? Title { get; set; }
    public string? ClosedReason { get; set; }
}
