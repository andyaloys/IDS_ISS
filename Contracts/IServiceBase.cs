using Entities.ExtendedModels;

namespace Contracts
{
    public interface IServiceBase<T>
    {
        IQueryable Query(string userName);
        Task<APISingleResponse<T>> GetById(string userName, string id, CancellationToken token);
        Task<APISingleResponse<T>> Create(string userName, T entity, CancellationToken token);
        Task<APISingleResponse<T>> Update(string userName, T entity, CancellationToken token);
        Task<APISingleResponse<T>> Delete(string userName, string id, CancellationToken token);
    }
}
