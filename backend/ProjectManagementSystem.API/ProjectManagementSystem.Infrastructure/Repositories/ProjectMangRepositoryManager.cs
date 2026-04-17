using Logix.Application.Common;
using ProjectManagementSystem.Application.Interfaces.IRepositories;

namespace ProjectManagementSystem.Infrastructure.Repositories
{
    public class ProjectMangRepositoryManager : IProjectMangRepositoryManager
    {
        private readonly IProjectRepository projectRepository;
        private readonly ITaskRepository taskRepository;
        private readonly IUnitOfWork unitOfWork;

        public ProjectMangRepositoryManager(
            IProjectRepository projectRepository,
            ITaskRepository taskRepository,
            IUnitOfWork unitOfWork)
        {
            this.projectRepository = projectRepository;
            this.taskRepository = taskRepository;
            this.unitOfWork = unitOfWork;
        }



        public IProjectRepository Projects => projectRepository;

        public ITaskRepository Tasks => taskRepository;

        public IUnitOfWork UnitOfWork => unitOfWork;
    }
}