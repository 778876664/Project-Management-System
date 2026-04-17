using AutoMapper;
using ProjectManagementSystem.Application.DTOs.ProjectManagement;
using ProjectManagementSystem.Application.Interfaces.IRepositories;
using ProjectManagementSystem.Application.Interfaces.IServices.ProjectManagement;
using ProjectManagementSystem.Application.Services;
using ProjectManagementSystem.Application.Wrapper;

public class TaskService
    : GenericQueryService<Taske, TaskDTO>, ITaskService
{
    private readonly IProjectMangRepositoryManager _repoManager;
    private readonly IMapper _mapper;

    public TaskService(
        IQueryRepository<Taske> queryRepository,
        IProjectMangRepositoryManager repoManager,
        IMapper mapper)
        : base(queryRepository, mapper)
    {
        _repoManager = repoManager;
        _mapper = mapper;
    }

    public override async Task<IResult<IEnumerable<TaskDTO>>> GetAll(CancellationToken cancellationToken = default)
    {
        var tasks = await _repoManager.Tasks.GetAllWithDetails();

        var result = _mapper.Map<IEnumerable<TaskDTO>>(tasks);

        return Result<IEnumerable<TaskDTO>>.Success(result);
    }


    public async Task<IResult> Create(TaskCreateDTO dto, CancellationToken cancellationToken = default)
    {
        var entity = _mapper.Map<Taske>(dto);


        entity.CreatedAt = DateTime.UtcNow;
        entity.UpdatedAt = null;

        await _repoManager.Tasks.Add(entity);
        await _repoManager.UnitOfWork.CompleteAsync(cancellationToken);

        return Result.Success("Task created", 201);
    }

    public async Task<IResult> Update(int id, TaskUpdateDTO dto, CancellationToken cancellationToken = default)
    {
        var task = await _repoManager.Tasks.GetById(id);

        if (task == null)
            return Result.Fail("Task not found", 404);

        _mapper.Map(dto, task);

        task.UpdatedAt = DateTime.UtcNow;

        _repoManager.Tasks.Update(task);
        await _repoManager.UnitOfWork.CompleteAsync(cancellationToken);

        return Result.Success("Task updated");
    }


    public async Task<IResult> Delete(int id, CancellationToken cancellationToken = default)
    {
        var task = await _repoManager.Tasks.GetById(id);

        if (task == null)
            return Result.Fail("Task not found", 404);

        _repoManager.Tasks.Remove(task);
        await _repoManager.UnitOfWork.CompleteAsync(cancellationToken);

        return Result.Success("Task deleted");
    }


    public async Task<IResult<IEnumerable<TaskDTO>>> GetByProjectId(
      int projectId,
      CancellationToken cancellationToken = default)
    {
        var tasks = await _repoManager.Tasks.GetByProjectId(projectId);

        var result = _mapper.Map<IEnumerable<TaskDTO>>(tasks);

        return Result<IEnumerable<TaskDTO>>.Success(result);
    }
}