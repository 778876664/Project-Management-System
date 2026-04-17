using AutoMapper;
using ProjectManagementSystem.Application.Interfaces.IRepositories;
using ProjectManagementSystem.Application.Interfaces.IServices;
using ProjectManagementSystem.Application.Wrapper;

namespace ProjectManagementSystem.Application.Services
{
    public class GenericQueryService<TModel, TDto>
        : IGenericQueryService<TDto>
        where TModel : class
        where TDto : class
    {
        protected readonly IQueryRepository<TModel> _repo;
        protected readonly IMapper _mapper;

        public GenericQueryService(IQueryRepository<TModel> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }


        public virtual async Task<IResult<IEnumerable<TDto>>> GetAll(CancellationToken cancellationToken = default)
        {
            try
            {
                var items = await _repo.GetAll();
                var data = _mapper.Map<IEnumerable<TDto>>(items);

                if (!data.Any())
                    return Result<IEnumerable<TDto>>.Fail("No Data Found", 404);

                return Result<IEnumerable<TDto>>.Success(data, "Records Retrieved", 200);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<TDto>>.Fail(ex.Message, 500);
            }
        }


        public async Task<IResult<TDto>> GetById(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = await _repo.GetById(id);

                if (entity == null)
                    return Result<TDto>.Fail($"No Data Found with Id: {id}", 404);

                var dto = _mapper.Map<TDto>(entity);

                return Result<TDto>.Success(dto, "Record Retrieved", 200);
            }
            catch (Exception ex)
            {
                return Result<TDto>.Fail(ex.Message, 500);
            }
        }
    }
}