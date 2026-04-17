using System.Linq.Expressions;

namespace ProjectManagementSystem.Application.Interfaces.IRepositories
{
    public interface IGenericRepository<T> where T : class
    {
        IQueryable<T> Entities { get; }


        Task<IEnumerable<T>> GetAll();
        Task<IEnumerable<T>> Find(Expression<Func<T, bool>> expression);
        Task<T?> GetById(int id);


        Task Add(T entity);
        Task AddRange(IEnumerable<T> entities);

        void Update(T entity);
        void Remove(T entity);


        Task<int> Count(Expression<Func<T, bool>>? expression = null);
    }
}