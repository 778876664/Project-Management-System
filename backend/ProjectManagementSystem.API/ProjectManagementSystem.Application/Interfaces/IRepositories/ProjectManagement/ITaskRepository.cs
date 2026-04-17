using ProjectManagementSystem.Application.Interfaces.IRepositories;

public interface ITaskRepository : IGenericRepository<Taske>
{
    Task<IEnumerable<Taske>> GetByProjectId(int projectId);
    Task<IEnumerable<Taske>> GetAllWithDetails();
}