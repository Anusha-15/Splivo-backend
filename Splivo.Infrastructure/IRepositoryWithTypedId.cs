namespace Splivo.Infrastructure
{
    public interface IRepositoryWithTypedId<T, TId>
    {
        IQueryable<T> Query();

        void Add(T entity);

        void AddRange(IEnumerable<T> entity);
        void SaveChanges();

        Task SaveChangesAsync(CancellationToken cancellationToken = default);

        void Remove(T entity);
        void Delete(T entity);
        void RemoveRange(IEnumerable<T> entity);
        void Insert(T entity);
        void InsertRange(IEnumerable<T> entity);
        void Update(T entity);
    }
}
