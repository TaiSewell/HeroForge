using HeroForge.Domain.Common;

namespace HeroForge.Application.Common;

public interface IUnitOfWork
{
    void AddDomainEvents(IEnumerable<IDomainEvent> domainEvents);

    IReadOnlyList<IDomainEvent> CollectPendingDomainEvents();

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
