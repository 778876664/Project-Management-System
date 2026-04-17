using ProjectManagementSystem.Application.Interfaces.IRepositories;

public interface IProjectRepository : IGenericRepository<Project>
{
    Task<int> GetTasksCount(int projectId);
}