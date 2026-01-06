using FurManager.Core.Models;
using FurManager.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FurManager.DataAccess.Configurations
{
    public class FurnitureConfiguration : IEntityTypeConfiguration<FurnitureEntity>
    {
        public void Configure(EntityTypeBuilder<FurnitureEntity> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(b => b.Description).IsRequired();
            builder.Property(b => b.Price).IsRequired();

        }
    }
}
