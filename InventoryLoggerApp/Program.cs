using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Globalization;

namespace InventoryLoggerApp
{
    internal class Program
    {
        public interface IInventoryEntity
        {
            int Id { get; }
        }

        public record InventoryItem(int Id, string Name, int Quantity, DateTime DateAdded) : IInventoryEntity;

    public class InventoryLogger<T> where T : IInventoryEntity
        {
            private readonly List<T> _log = new List<T>();
            private readonly string _filePath = "inventory.txt";

            public void Add(T item) => _log.Add(item);

            public List<T> GetAll() => new List<T>(_log);

            public void SaveToFile()
            {
                using var writer = new StreamWriter(_filePath);
                foreach (var item in _log)
                {
                    if (item is InventoryItem invItem)
                    {
                        writer.WriteLine($"{invItem.Id},{invItem.Name},{invItem.Quantity},{invItem.DateAdded:o}");
                    }
                }
            }

            public void LoadFromFile()
            {
                _log.Clear();

                if (!File.Exists(_filePath)) return;

                using var reader = new StreamReader(_filePath);
                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var fields = line.Split(',');
                    if (fields.Length < 4) continue;

                    if (int.TryParse(fields[0], out int id) &&
                        int.TryParse(fields[2], out int quantity) &&
                        DateTime.TryParse(fields[3], null, DateTimeStyles.RoundtripKind, out DateTime dateAdded))
                    {
                        _log.Add((T)(object)new InventoryItem(id, fields[1], quantity, dateAdded));
                    }
                }
            }
        }

        public class InventoryApp
        {
            private readonly InventoryLogger<InventoryItem> _logger = new InventoryLogger<InventoryItem>();

            public void SeedSampleData()
            {
                _logger.Add(new InventoryItem(1, "Laptop", 15, DateTime.Now.AddDays(-30)));
                _logger.Add(new InventoryItem(2, "Monitor", 25, DateTime.Now.AddDays(-15)));
                _logger.Add(new InventoryItem(3, "Keyboard", 50, DateTime.Now.AddDays(-10)));
                _logger.Add(new InventoryItem(4, "Mouse", 60, DateTime.Now.AddDays(-5)));
                _logger.Add(new InventoryItem(5, "Headset", 35, DateTime.Now));
            }

            public void SaveData() => _logger.SaveToFile();

            public void LoadData() => _logger.LoadFromFile();

            public void PrintAllItems()
            {
                Console.WriteLine("\n--- INVENTORY ITEMS ---");
                foreach (var item in _logger.GetAll())
                {
                    Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, " +
                                    $"Quantity: {item.Quantity}, Added: {item.DateAdded:d}");
                }
            }
        }

        static void Main(string[] args)
        {
            var app = new InventoryApp();

            // Create and save data
            app.SeedSampleData();
            app.SaveData();

            // Clear memory and reload
            app = new InventoryApp();
            app.LoadData();
            app.PrintAllItems();
        }
    }
}
