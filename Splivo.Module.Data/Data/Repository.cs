using Microsoft.EntityFrameworkCore;
using Splivo.Infrastructure;
using Splivo.Module.Data.Models;

namespace Splivo.Module.Data.Data
{
    /// <summary>
    /// EF Core repository. All repositories in a request share the scoped DbContext, so
    /// <see cref="SaveChangesAsync"/> on any of them commits every pending change (unit of work).
    /// </summary>
    public class RepositoryWithTypedId<T, TId> : IRepositoryWithTypedId<T, TId> where T : class
    {
        public RepositoryWithTypedId(SplivoDbContext context)
        {
            Context = context;
            DbSet = context.Set<T>();
        }

        protected SplivoDbContext Context { get; }

        protected DbSet<T> DbSet { get; }

        public IQueryable<T> Query() => DbSet;

        public void Add(T entity) => DbSet.Add(entity);

        public void AddRange(IEnumerable<T> entity) => DbSet.AddRange(entity);

        public void Insert(T entity) => Add(entity);

        public void InsertRange(IEnumerable<T> entity) => AddRange(entity);

        public void Update(T entity) => DbSet.Update(entity);

        public void Remove(T entity) => DbSet.Remove(entity);

        public void RemoveRange(IEnumerable<T> entity) => DbSet.RemoveRange(entity);

        /// <summary>Soft-deletes <see cref="EntityBase"/> entities; hard-deletes anything else.</summary>
        public void Delete(T entity)
        {
            if (entity is EntityBase softDeletable)
            {
                softDeletable.IsDeleted = true;
                if (Context.Entry(entity).State == EntityState.Detached)
                {
                    DbSet.Update(entity);
                }
            }
            else
            {
                Remove(entity);
            }
        }

        public void SaveChanges() => Context.SaveChanges();

        public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
            Context.SaveChangesAsync(cancellationToken);
    }

    public class Repository<T> : RepositoryWithTypedId<T, long>, IRepository<T> where T : class
    {
        public Repository(SplivoDbContext context) : base(context)
        {
        }
    }
}
