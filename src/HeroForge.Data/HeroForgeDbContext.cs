using HeroForge.Application.Common;
using HeroForge.Data.Entities;
using HeroForge.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace HeroForge.Data;

public class HeroForgeDbContext : DbContext, IUnitOfWork
{
    private readonly List<IDomainEvent> _pendingDomainEvents = new();

    public HeroForgeDbContext(DbContextOptions<HeroForgeDbContext> options) : base(options)
    {
    }

    public DbSet<CharacterEntity> Characters => Set<CharacterEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CharacterEntity>(builder =>
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Name).IsRequired().HasMaxLength(50);
        });
    }

    public void AddDomainEvents(IEnumerable<IDomainEvent> domainEvents) => _pendingDomainEvents.AddRange(domainEvents);

    public IReadOnlyList<IDomainEvent> CollectPendingDomainEvents()
    {
        var events = _pendingDomainEvents.ToList();
        _pendingDomainEvents.Clear();
        return events;
    }
}
