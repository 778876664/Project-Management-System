using Microsoft.EntityFrameworkCore;
using ProjectManagementSystem.Infrastructure.DbContexts;

namespace ProjectManagementSystem.Infrastructure.Repositories
{
    public class TaskRepository : GenericRepository<Taske>, ITaskRepository
    {
        private readonly ApplicationDbContext _context;

        public TaskRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }


        public async Task<IEnumerable<Taske>> GetByProjectId(int projectId)
        {
            return await _context.Taskes
             .Include(t => t.Project)
             .Include(t => t.StatusNavigation)
             .Include(t => t.PriorityNavigation)
             .AsNoTracking()
             .Where(t => t.ProjectId == projectId)
             .ToListAsync();





            //return await _context.Taskes
            //    .AsNoTracking()
            //    .Where(t => t.ProjectId == projectId)
            //    .ToListAsync();
        }

        public async Task<IEnumerable<Taske>> GetAllWithDetails()
        {
            return await _context.Taskes
                .Include(t => t.Project)
                .Include(t => t.StatusNavigation)
                .Include(t => t.PriorityNavigation)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}