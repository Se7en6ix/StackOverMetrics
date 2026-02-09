using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using StackOverMetrics.Domain.Entities;
using StackOverMetrics.Domain.Repositories;
using StackOverMetrics.Infrastructure.Persistence.Data;

namespace StackOverMetrics.Infrastructure.Persistence.Repositories;

public class OwnerRepository(StackOverMetricsDbContext dbContext) : 
    RepositoryBase<Owner>(dbContext), 
    IOwnerRepository
{
    public async Task<List<Owner>> GetAllOwnersAsync(bool trackChanges, CancellationToken ct = default)
    {
        return await FindAll(trackChanges).ToListAsync(ct);
    }

    public async Task BulkImportAsync(IReadOnlyCollection<Owner> owners,
        IEnumerable<string>? properties = null,
        bool updateDuplicate = false, 
        CancellationToken ct = default)
    {
        if (owners == null || !owners.Any())
            return;

        var defaultProperties = new[]
        {
            nameof(Owner.DisplayName),
            nameof(Owner.Reputation),
            nameof(Owner.AcceptRate),
            nameof(Owner.ProfileImage),
            nameof(Owner.Link),
            nameof(Owner.AccountId)
        };

        await BulkSaveAsync(owners,
                              properties ?? defaultProperties,
                              updateDuplicate,
                              new List<string> { nameof(Owner.UserId) },
                              ct);

    }
}