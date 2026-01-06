using FurManager.Core.Models;
using FurManager.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace FurManager.DataAccess.Repositories
{
    public class FurnituresRepositories : IFurnituresRepositories
    {
        private readonly FurManagerDbContext _context;

        public FurnituresRepositories(FurManagerDbContext context)
        {
            _context = context;
        }

        public async Task<List<Furniture>> Get()
        {
            var furnitureEntities = await _context.Furnitures.AsNoTracking().ToListAsync();

            var furnituries = furnitureEntities.Select(f => Furniture.Create(f.Id, f.Name, f.Description, f.Price).furniture).ToList();

            return furnituries;
        }

        public async Task<Guid> Create(Furniture furniture)
        {
            var furnitureEntity = new FurnitureEntity
            {
                Id = furniture.Id,
                Name = furniture.Name,
                Description = furniture.Description,
                Price = furniture.Price
            };

            await _context.Furnitures.AddAsync(furnitureEntity);
            await _context.SaveChangesAsync();

            return furnitureEntity.Id;
        }

        public async Task<Guid> Update(Guid id, string name, string description, decimal price)
        {
            await _context.Furnitures.Where(f => f.Id == id)
                                     .ExecuteUpdateAsync(s => s
                                     .SetProperty(b => b.Name, b => name)
                                     .SetProperty(b => b.Description, b => description)
                                     .SetProperty(b => b.Price, b => price));
            await _context.SaveChangesAsync();

            return id;
        }


        public async Task<Guid> Delete(Guid id)
        {
            await _context.Furnitures.Where(f => f.Id == id).ExecuteDeleteAsync();
            await _context.SaveChangesAsync();
            return id;
        }
    }
}
