using Microsoft.EntityFrameworkCore;
using ProjectManagementSystem.Infrastructure.DbContexts;

namespace ProjectManagementSystem.Infrastructure.Repositories
{
    public class ProjectRepository : GenericRepository<Project>, IProjectRepository
    {
        private readonly ApplicationDbContext _context;

        public ProjectRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }


        public async Task<int> GetTasksCount(int projectId)
        {
            return await _context.Taskes
                .AsNoTracking()
                .CountAsync(t => t.ProjectId == projectId);
        }
    }
}