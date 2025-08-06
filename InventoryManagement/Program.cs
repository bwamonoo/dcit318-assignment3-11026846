using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Globalization;

namespace InventoryManagement
{
    internal class Program
    {
        public interface IInventoryItem
        {
            int Id { get; }
            string Name { get; }
            int Quantity { get; set; }
        }

        public class ElectronicItem : IInventoryItem
        {
            public int Id { get; }
            public string Name { get; }
            public int Quantity { get; set; }
            public string Brand { get; }
            public int WarrantyMonths { get; }

            public ElectronicItem(int id, string name, int quantity, string brand, int warrantyMonths)
            {
                Id = id;
                Name = name;
                Quantity = quantity;
                Brand = brand;
                WarrantyMonths = warrantyMonths;
            }

            public override string ToString() =>
                $"[{Id}] {Name} ({Brand}), Warranty: {WarrantyMonths} months, Stock: {Quantity}";
        }

        public class GroceryItem : IInventoryItem
        {
            public int Id { get; }
            public string Name { get; }
            public int Quantity { get; set; }
            public DateTime ExpiryDate { get; }

            public GroceryItem(int id, string name, int quantity, DateTime expiryDate)
            {
                Id = id;
                Name = name;
                Quantity = quantity;
                ExpiryDate = expiryDate;
            }

            public override string ToString() =>
                $"[{Id}] {Name}, Expires: {ExpiryDate:d}, Stock: {Quantity}";
        }

        public class DuplicateItemException : Exception
        {
            public DuplicateItemException(string message) : base(message) { }
        }

        public class ItemNotFoundException : Exception
        {
            public ItemNotFoundException(string message) : base(message) { }
        }

        public class InvalidQuantityException : Exception
        {
            public InvalidQuantityException(string message) : base(message) { }
        }

        public class InventoryRepository<T> where T : IInventoryItem
        {
            private readonly Dictionary<int, T> _items = new Dictionary<int, T>();

            public void AddItem(T item)
            {
                if (_items.ContainsKey(item.Id))
                    throw new DuplicateItemException($"Item ID {item.Id} already exists");

                _items.Add(item.Id, item);
            }

            public T GetItemById(int id)
            {
                if (!_items.TryGetValue(id, out T item))
                    throw new ItemNotFoundException($"Item ID {id} not found");

                return item;
            }

            public void RemoveItem(int id)
            {
                if (!_items.ContainsKey(id))
                    throw new ItemNotFoundException($"Item ID {id} not found");

                _items.Remove(id);
            }

            public List<T> GetAllItems() => _items.Values.ToList();

            public void UpdateQuantity(int id, int newQuantity)
            {
                if (newQuantity < 0)
                    throw new InvalidQuantityException("Quantity cannot be negative");

                var item = GetItemById(id);
                item.Quantity = newQuantity;
            }
        }

        public class WareHouseManager
        {
            public readonly InventoryRepository<ElectronicItem> _electronics =
                new InventoryRepository<ElectronicItem>();
            public readonly InventoryRepository<GroceryItem> _groceries =
                new InventoryRepository<GroceryItem>();

            public void SeedData()
            {
                // Add electronics
                _electronics.AddItem(new ElectronicItem(1, "Laptop", 10, "Dell", 24));
                _electronics.AddItem(new ElectronicItem(2, "Smartphone", 20, "Samsung", 12));
                _electronics.AddItem(new ElectronicItem(3, "Monitor", 15, "LG", 18));

                // Add groceries
                _groceries.AddItem(new GroceryItem(101, "Rice", 50, new DateTime(2024, 6, 30)));
                _groceries.AddItem(new GroceryItem(102, "Cooking Oil", 30, new DateTime(2024, 8, 15)));
                _groceries.AddItem(new GroceryItem(103, "Canned Beans", 40, new DateTime(2025, 1, 10)));
            }

            public void PrintAllItems<T>(InventoryRepository<T> repo) where T : IInventoryItem
            {
                foreach (var item in repo.GetAllItems())
                {
                    Console.WriteLine(item);
                }
            }

            public void IncreaseStock<T>(InventoryRepository<T> repo, int id, int quantity) where T : IInventoryItem
            {
                try
                {
                    var item = repo.GetItemById(id);
                    repo.UpdateQuantity(id, item.Quantity + quantity);
                    Console.WriteLine($"Stock updated: {item.Name} (+{quantity})");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }

            public void RemoveItemById<T>(InventoryRepository<T> repo, int id) where T : IInventoryItem
            {
                try
                {
                    var item = repo.GetItemById(id);
                    repo.RemoveItem(id);
                    Console.WriteLine($"Removed: {item.Name}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
        static void Main(string[] args)
        {
            var manager = new WareHouseManager();

            try
            {
                manager.SeedData();
            }
            catch (DuplicateItemException ex)
            {
                Console.WriteLine($"Seed error: {ex.Message}");
            }

            Console.WriteLine("\n--- GROCERY ITEMS ---");
            manager.PrintAllItems(manager._groceries);

            Console.WriteLine("\n--- ELECTRONIC ITEMS ---");
            manager.PrintAllItems(manager._electronics);

            Console.WriteLine("\n--- ERROR SIMULATION ---");

            // Try to add duplicate item
            try
            {
                manager._electronics.AddItem(new ElectronicItem(2, "Duplicate Phone", 5, "Nokia", 6));
            }
            catch (DuplicateItemException ex)
            {
                Console.WriteLine($"Expected error: {ex.Message}");
            }

            // Try to remove non-existent item
            manager.RemoveItemById(manager._groceries, 999);

            // Try to update with invalid quantity
            try
            {
                manager._electronics.UpdateQuantity(1, -5);
            }
            catch (InvalidQuantityException ex)
            {
                Console.WriteLine($"Expected error: {ex.Message}");
            }
        }
    }
}
