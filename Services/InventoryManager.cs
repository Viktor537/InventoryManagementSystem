using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryManagementSystem.Models;
using System.Text.Json;
using System.IO;
namespace InventoryManagementSystem.Services
{
    internal class InventoryManager
    {
        private List<Product> _ProductsList = new List<Product>();
        private string _filePath = "inventory.json";

        public void AddProduct(string name, string description, int quantity, decimal price)

        {
            Product product = new Product(name, description, quantity, price);

            try
            {
                _ProductsList.Add(product);
                Console.WriteLine($"Продуктът {name} беше добавен успешно.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Грешка при добавяне: {ex.Message}");
            }
        }

        public void RemoveProduct(int id)
        {
            try
            {
                Product productToRemove = null;

                foreach (var product in _ProductsList)
                {
                    if (id == product.Id)
                    {
                        productToRemove = product;
                        break;
                    }
                }

                if (productToRemove != null)
                {
                    _ProductsList.Remove(productToRemove);
                    Console.WriteLine($"Продуктът с:{id} беше премахнат успешно.");
                }

                else
                {
                    Console.WriteLine($"Не беше намерен продукт с ID: {id}.");
                }
            }

            catch (Exception ex) {
                Console.WriteLine($"Грешка при премахване: {ex.Message}");
            }

        }

        public void DisplayInventory()
        {
            try
            {
                if (_ProductsList.Count > 0)
                {
                    foreach (var product in _ProductsList)
                    {
                        if (product.Available)
                        {
                            Console.WriteLine($"{product.Name} | {product.Description} | {product.Price:F2}");
                        }
                        else {
                            Console.WriteLine($"Продуктът {product.Name} не е наличен в момента.");
                        }
                    }
                }

                else
                {
                    Console.WriteLine("Складът е празен.");
                }
            }
            catch (Exception ex) {
                Console.WriteLine($"Грешка при показване на продуктите: {ex.Message}");
            }
        }

        public void SaveToFile()
        {
            string jsonString = JsonSerializer.Serialize(_ProductsList, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, jsonString);
        }

        public void LoadFromFile()
        {
            if (!File.Exists(_filePath)) return;
                        
            string jsonString = File.ReadAllText(_filePath);
            _ProductsList = JsonSerializer.Deserialize<List<Product>>(jsonString);

            if (_ProductsList != null && _ProductsList.Count > 0)
            {
                int maxId = 0;

                foreach (var product in _ProductsList)
                {
                    if (product.Id > maxId) 
                    {
                        maxId = product.Id;
                    }
                }
                Product.SetIdCounter(maxId + 1);
            }

            else
            {
                Product.SetIdCounter(1);
            }
        }
    }
}
