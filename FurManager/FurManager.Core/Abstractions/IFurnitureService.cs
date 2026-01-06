using FurManager.Core.Models;

namespace FurManager.Application.Services
{
    public interface IFurnitureService
    {
        Task<Guid> CreateFurniture(Furniture furniture);
        Task<Guid> DeleteFurniture(Guid id);
        Task<List<Furniture>> GetAllFurniture();
        Task<Guid> UpdateFurniture(Guid id, string name, string description, decimal price);
    }
}