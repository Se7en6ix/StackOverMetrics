
using StackOverMetrics.Application.UseCases.QuestionMetric.Calculate;

namespace StackOverMetrics.Models
{
    public class CalculateQuestionsMetricsRequest
    {
        public CalculateQuestionMetricsCommand ToCommand() => new();
    }
}
