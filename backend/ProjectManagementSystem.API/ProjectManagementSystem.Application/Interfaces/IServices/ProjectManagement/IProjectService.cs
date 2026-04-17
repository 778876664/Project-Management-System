using ProjectManagementSystem.Application.DTOs.ProjectManagement;
using ProjectManagementSystem.Application.Wrapper;
using static ProjectManagementSystem.Application.DTOs.ProjectManagement.ProjectDTO;

namespace ProjectManagementSystem.Application.Interfaces.IServices.ProjectManagement
{
    public interface IProjectService
        : IGenericQueryService<ProjectDTO>,
          IGenericWriteService<ProjectCreateDTO, ProjectUpdateDTO>
    {

        Task<IResult<int>> GetTasksCount(int projectId, CancellationToken cancellationToken = default);
    }
}