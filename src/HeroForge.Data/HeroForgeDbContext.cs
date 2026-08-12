using HeroForge.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace HeroForge.Data;

public class HeroForgeDbContext : DbContext
{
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
}
