using ProjectManagementSystem.Application.Wrapper;

namespace ProjectManagementSystem.Application.Interfaces.IServices
{
    public interface IGenericQueryService<TDto> where TDto : class
    {

        Task<IResult<IEnumerable<TDto>>> GetAll(CancellationToken cancellationToken = default);


        Task<IResult<TDto>> GetById(int id, CancellationToken cancellationToken = default);


    }
}