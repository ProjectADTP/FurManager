using FurManager.Core.Models;

namespace FurManager.DataAccess.Repositories
{
    public interface IFurnituresRepositories
    {
        Task<Guid> Create(Furniture furniture);
        Task<Guid> Delete(Guid id);
        Task<List<Furniture>> Get();
        Task<Guid> Update(Guid id, string name, string description, decimal price);
    }
}