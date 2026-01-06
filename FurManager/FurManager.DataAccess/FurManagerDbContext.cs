using FurManager.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace FurManager.DataAccess
{
    public class FurManagerDbContext: DbContext
    {
        public FurManagerDbContext(DbContextOptions<FurManagerDbContext> options) : base(options) 
        {
        
        }

        public DbSet<FurnitureEntity> Furnitures { get; set; }
    }
}
