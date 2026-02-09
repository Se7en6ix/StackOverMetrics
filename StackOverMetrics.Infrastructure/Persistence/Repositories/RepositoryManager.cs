using StackOverMetrics.Domain.Entities;
using StackOverMetrics.Domain.Repositories;
using StackOverMetrics.Infrastructure.Persistence.Data;

namespace StackOverMetrics.Infrastructure.Persistence.Repositories;

public class RepositoryManager : IRepositoryManager
{
    private readonly Lazy<IQuestionRepository> _questionRepository;
    private readonly Lazy<IOwnerRepository> _ownerRepository;

    private readonly Lazy<IMetricsRepository<QuestionMetric>> _questionMetricRepository;
    private readonly Lazy<IQuestionMetricDetailsRepository> _questionMetricDetailRepository;

    private readonly Lazy<IMetricsRepository<OwnerMetric>> _ownerMetricRepository;

    private readonly StackOverMetricsDbContext _dbContext;

    public RepositoryManager(StackOverMetricsDbContext dbContext)
    {
        _dbContext = dbContext;
        _questionRepository = new Lazy<IQuestionRepository>(() => new QuestionRepository(_dbContext));
        _ownerRepository = new Lazy<IOwnerRepository>(() => new OwnerRepository(_dbContext));

        //_questionMetricRepository = new Lazy<IRepositoryBase<QuestionMetric>>(() => new QuestionMericRepository(_dbContext));

        _questionMetricRepository = new Lazy<IMetricsRepository<QuestionMetric>>(() => new QuestionMericRepository(_dbContext));

        _questionMetricDetailRepository = new Lazy<IQuestionMetricDetailsRepository>(() => new QuestionMericDetailRepository(_dbContext));

        _ownerMetricRepository = new Lazy<IMetricsRepository<OwnerMetric>>(() => new OwnerMericRepository(_dbContext));
    }

    public IQuestionRepository Questions => _questionRepository.Value;
    public IOwnerRepository Owners => _ownerRepository.Value;
    public IMetricsRepository<QuestionMetric> QuestionMetrics => _questionMetricRepository.Value;
    public IQuestionMetricDetailsRepository QuestionMetricDetails => _questionMetricDetailRepository.Value;
    public IMetricsRepository<OwnerMetric> OwnerMetrics => _ownerMetricRepository.Value;


    public async Task SaveChangesAsync(CancellationToken ct = default) =>
        await _dbContext.SaveChangesAsync(ct);
    public async Task BeginTransactionAsync(CancellationToken ct = default) =>
        await _dbContext.Database.BeginTransactionAsync(ct);
    public async Task CommitTransactionAsync(CancellationToken ct = default) =>
        await _dbContext.Database.CommitTransactionAsync(ct);
    public async Task RollbackTransactionAsync(CancellationToken ct = default) =>
        await _dbContext.Database.RollbackTransactionAsync(ct);
}