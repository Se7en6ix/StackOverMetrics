using StackOverMetrics.Domain.Entities;

namespace StackOverMetrics.Domain.Repositories;

public interface IOwnerRepository
{
    Task<List<Owner>> GetAllOwnersAsync(bool trackChanges, CancellationToken ct = default);
    Task BulkImportAsync(IReadOnlyCollection<Owner> owners, IEnumerable<string>? properties = null, bool updateDuplicate = false, CancellationToken ct = default);
}
