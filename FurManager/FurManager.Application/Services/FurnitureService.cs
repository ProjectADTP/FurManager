using FurManager.Core.Models;
using FurManager.DataAccess.Repositories;


namespace FurManager.Application.Services
{
    public class FurnitureService : IFurnitureService
    {
        private readonly IFurnituresRepositories _furnitureRepository;

        public FurnitureService(IFurnituresRepositories furnitureRepository)
        {
            _furnitureRepository = furnitureRepository;
        }

        public async Task<List<Furniture>> GetAllFurniture()
        {
            return await _furnitureRepository.Get();
        }

        public async Task<Guid> CreateFurniture(Furniture furniture)
        {
            return await _furnitureRepository.Create(furniture);
        }

        public async Task<Guid> UpdateFurniture(Guid id, string name, string description, decimal price)
        {
            return await _furnitureRepository.Update(id, name, description, price);
        }

        public async Task<Guid> DeleteFurniture(Guid id)
        {
            return await _furnitureRepository.Delete(id);
        }
    }
}
