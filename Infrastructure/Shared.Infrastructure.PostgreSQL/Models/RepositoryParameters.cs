using Microsoft.EntityFrameworkCore;
using YHMIS.Shared.Abstractions;

namespace Shared.Infrastructure.PostgreSQL.Models;

public sealed record RepositoryParameters<TKey, TEntity, TDbContext>(DbSet<TEntity> DbSet, TDbContext Context)
where TEntity : class, IEntity<TKey>;