using Logix.Application.Common;

namespace ProjectManagementSystem.Application.Interfaces.IRepositories
{
    public interface IProjectMangRepositoryManager
    {
        IProjectRepository Projects { get; }
        ITaskRepository Tasks { get; }
        IUnitOfWork UnitOfWork { get; }
    }
}
