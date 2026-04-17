using AutoMapper;
using ProjectManagementSystem.Application.DTOs.ProjectManagement;
using ProjectManagementSystem.Application.Interfaces.IRepositories;
using ProjectManagementSystem.Application.Interfaces.IServices.ProjectManagement;
using ProjectManagementSystem.Application.Wrapper;
using static ProjectManagementSystem.Application.DTOs.ProjectManagement.ProjectDTO;

namespace ProjectManagementSystem.Application.Services.ProjectManagement
{
    public class ProjectService
        : GenericQueryService<Project, ProjectDTO>, IProjectService
    {
        private readonly IProjectMangRepositoryManager _repoManager;
        private readonly IMapper _mapper;

        public ProjectService(
            IQueryRepository<Project> queryRepository,
            IProjectMangRepositoryManager repoManager,
            IMapper mapper)
            : base(queryRepository, mapper)
        {
            _repoManager = repoManager;
            _mapper = mapper;
        }

        public override async Task<IResult<IEnumerable<ProjectDTO>>> GetAll(CancellationToken cancellationToken = default)
        {
            var projects = await _repoManager.Projects.GetAll();

            var list = new List<ProjectDTO>();

            foreach (var project in projects)
            {
                var dto = _mapper.Map<ProjectDTO>(project);

                dto.TasksCount = await _repoManager.Tasks.Count(t => t.ProjectId == project.Id);

                list.Add(dto);
            }

            return Result<IEnumerable<ProjectDTO>>.Success(list);
        }



        public async Task<IResult> Create(ProjectCreateDTO dto, CancellationToken cancellationToken = default)
        {
            var entity = _mapper.Map<Project>(dto);

            await _repoManager.Projects.Add(entity);
            await _repoManager.UnitOfWork.CompleteAsync(cancellationToken);

            return Result.Success("Project created", 201);
        }


        public async Task<IResult> Update(int id, ProjectUpdateDTO dto, CancellationToken cancellationToken = default)
        {
            var project = await _repoManager.Projects.GetById(id);

            if (project == null)
                return Result.Fail("Project not found", 404);

            _mapper.Map(dto, project);

            _repoManager.Projects.Update(project);
            await _repoManager.UnitOfWork.CompleteAsync(cancellationToken);

            return Result.Success("Project updated");
        }


        public async Task<IResult> Delete(int id, CancellationToken cancellationToken = default)
        {
            var project = await _repoManager.Projects.GetById(id);

            if (project == null)
                return Result.Fail("Project not found", 404);

            _repoManager.Projects.Remove(project);
            await _repoManager.UnitOfWork.CompleteAsync(cancellationToken);

            return Result.Success("Project deleted");
        }

        public async Task<IResult<int>> GetTasksCount(int projectId, CancellationToken cancellationToken = default)
        {
            var project = await _repoManager.Projects.GetById(projectId);

            if (project == null)
                return Result<int>.Fail("Project not found", 404);

            var count = await _repoManager.Tasks.Count(t => t.ProjectId == projectId);

            return Result<int>.Success(count);
        }
    }
}