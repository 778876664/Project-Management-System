using ProjectManagementSystem.Application.DTOs.ProjectManagement;
using ProjectManagementSystem.Application.Wrapper;

namespace ProjectManagementSystem.Application.Interfaces.IServices.ProjectManagement
{
    public interface ITaskService
        : IGenericQueryService<TaskDTO>,
          IGenericWriteService<TaskCreateDTO, TaskUpdateDTO>
    {

        Task<IResult<IEnumerable<TaskDTO>>> GetByProjectId(int projectId, CancellationToken cancellationToken = default);
    }
}