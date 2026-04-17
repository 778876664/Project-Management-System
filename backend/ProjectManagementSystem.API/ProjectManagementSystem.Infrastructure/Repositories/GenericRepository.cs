using Microsoft.EntityFrameworkCore;
using ProjectManagementSystem.Application.Interfaces.IRepositories;
using ProjectManagementSystem.Infrastructure.DbContexts;
using System.Linq.Expressions;

namespace ProjectManagementSystem.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _context;

        public GenericRepository(ApplicationDbContext context)
        {
            _context = context;
        }



        public IQueryable<T> Entities => _context.Set<T>().AsNoTracking();

        public async Task<IEnumerable<T>> GetAll()
        {
            return await Entities.ToListAsync();
        }

        public async Task<IEnumerable<T>> Find(Expression<Func<T, bool>> expression)
        {
            return await Entities.Where(expression).ToListAsync();
        }

        public async Task<T?> GetById(int id)
        {
            return await _context.Set<T>().FindAsync(id);
        }

        public async Task<int> Count(Expression<Func<T, bool>>? expression = null)
        {
            if (expression == null)
                return await _context.Set<T>().CountAsync();

            return await _context.Set<T>().CountAsync(expression);
        }



        public async Task Add(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
        }

        public async Task AddRange(IEnumerable<T> entities)
        {
            await _context.Set<T>().AddRangeAsync(entities);
        }

        public void Update(T entity)
        {
            _context.Set<T>().Update(entity);
        }

        public void Remove(T entity)
        {
            _context.Set<T>().Remove(entity);
        }
    }
}