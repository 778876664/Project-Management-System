using ProjectManagementSystem.Application.Wrapper;

namespace ProjectManagementSystem.Application.Interfaces.IServices
{
    public interface IGenericWriteService<TCreateDto, TUpdateDto>
        where TCreateDto : class
        where TUpdateDto : class
    {
        // ✅ Create
        Task<IResult> Create(TCreateDto dto, CancellationToken cancellationToken = default);

        // ✅ Update
        Task<IResult> Update(int id, TUpdateDto dto, CancellationToken cancellationToken = default);

        // ✅ Delete
        Task<IResult> Delete(int id, CancellationToken cancellationToken = default);
    }
}