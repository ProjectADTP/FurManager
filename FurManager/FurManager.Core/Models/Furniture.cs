using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FurManager.Core.Models
{
    public class Furniture
    {
        public const int MAX_NAME_LENGTH = 100;

        private Furniture(Guid id, string name, string description, decimal price) 
        {
            Id = id;
            Name = name;
            Description = description;
            Price = price;
        }

        public Guid Id { get; }
        public string Name { get; } = String.Empty;
        public string Description { get; } = String.Empty;
        public decimal Price { get; }

        public static (Furniture furniture, string error) Create(Guid id, string name, string description, decimal price)
        { 
            var error = string.Empty;

            if (string.IsNullOrEmpty(name) || name.Length > MAX_NAME_LENGTH)
            {
                error = "Name can't be empty or have more then 100 symbols";
            }

            var furniture = new Furniture(id, name, description, price);

            return (furniture, error);
        }

    }
}
