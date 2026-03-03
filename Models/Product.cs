using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagementSystem.Models
{
    internal class Product
    {
        public int Id { get; set; }

        private static int _IdCounter = 1;
        public string Name { get; set; }
        public string Description { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public bool Available { get; set; }

        public Product() { }

        public static void SetIdCounter(int value)
        {
            _IdCounter = value;
        }
        public Product (string name, string description, int quantity, decimal price)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentNullException("Продуктът не може да няма име.");
            }

            if (quantity < 0)
            {
                throw new Exception("Количеството не може да бъде отрицателно число.");
            }

            if (price < 0)
            {
                throw new Exception("Цената не може да бъде отрицателно число.");
            }


            Name = name;
            Description = description;
            Quantity = quantity;
            Price = price;
            Id = _IdCounter++;
            Available = quantity > 0;
        }
    }
}
