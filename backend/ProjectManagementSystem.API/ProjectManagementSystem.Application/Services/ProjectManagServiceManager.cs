using ProjectManagementSystem.Application.Interfaces.IServices;
using ProjectManagementSystem.Application.Interfaces.IServices.ProjectManagement;

namespace ProjectManagementSystem.Application.Services
{
    public class ProjectManagServiceManager : IProjectManagServiceManager
    {
        private readonly IProjectService projectService;
        private readonly ITaskService taskService;

        public ProjectManagServiceManager
            (
            IProjectService projectService,
            ITaskService taskService
            )
        {
            this.projectService = projectService;
            this.taskService = taskService;
        }

        public IProjectService ProjectService => projectService;
        public ITaskService TaskService => taskService;
    }
}
