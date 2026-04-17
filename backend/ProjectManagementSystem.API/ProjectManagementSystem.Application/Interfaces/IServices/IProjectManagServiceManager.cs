using ProjectManagementSystem.Application.Interfaces.IServices.ProjectManagement;

namespace ProjectManagementSystem.Application.Interfaces.IServices
{
    public interface IProjectManagServiceManager
    {
        IProjectService ProjectService { get; }
        ITaskService TaskService { get; }
    }
}
