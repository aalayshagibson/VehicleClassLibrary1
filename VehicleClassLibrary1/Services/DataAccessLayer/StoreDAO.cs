/*
 * Author: AA'Laysha Gibson
 * Class: CST-250
 * Date: 10-17-2025
 * Project: VehicleClassLibrary
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using VehicleClassLibrary.Models;

namespace VehicleClassLibrary.Services.DataAccessLayer
{
    public class StoreDAO
    {
        private readonly List<VehicleModel> _inventory;
        private readonly List<VehicleModel> _shoppingCart;
        private readonly string _directory;
        private readonly string _filePath;

        public StoreDAO()
        {
            _inventory = new List<VehicleModel>();
            _shoppingCart = new List<VehicleModel>();

            _directory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            _filePath = Path.Combine(_directory, "inventory.txt");

            // Load inventory from file automatically if it exists
            if (File.Exists(_filePath))
            {
                _inventory = ReadInventory();
            }
        }

        // --- Basic Accessors ---
        public List<VehicleModel> GetInventory() => _inventory;
        public List<VehicleModel> GetShoppingCart() => _shoppingCart;

        // --- Inventory Management ---
        public int AddVehicleToInventory(VehicleModel vehicle)
        {
            if (vehicle == null) return -1;

            vehicle.Id = _inventory.Count + 1;
            _inventory.Add(vehicle);
            return vehicle.Id;
        }

        public int AddVehicleToCart(int id)
        {
            var vehicle = _inventory.FirstOrDefault(v => v.Id == id);
            if (vehicle != null)
            {
                _shoppingCart.Add(vehicle);
            }
            else
            {
                Console.WriteLine($"❌ Vehicle with ID {id} not found.");
            }
            return _shoppingCart.Count;
        }

        // --- File Write ---
        public bool WriteInventory()
        {
            try
            {
                if (!Directory.Exists(_directory))
                    Directory.CreateDirectory(_directory);

                using (StreamWriter writer = new StreamWriter(_filePath, false))
                {
                    foreach (var vehicle in _inventory)
                    {
                        // Save all properties including new ones
                        writer.WriteLine($"{vehicle.Id},{vehicle.Make},{vehicle.Model},{vehicle.Year},{vehicle.Price},{vehicle.NumWheels},{vehicle.Color},{vehicle.IsNew}");
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error writing inventory file: {ex.Message}");
                return false;
            }
        }

        // --- File Read ---
        public List<VehicleModel> ReadInventory()
        {
            List<VehicleModel> readList = new List<VehicleModel>();

            if (!File.Exists(_filePath))
            {
                Console.WriteLine("ℹ️ No existing inventory file found.");
                return readList;
            }

            try
            {
                using (StreamReader reader = new StreamReader(_filePath))
                {
                    string? line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        var parts = line.Split(',');

                        if (parts.Length < 8)
                            continue; // skip invalid lines

                        int id = ParseInteger(parts[0]);
                        string make = parts[1];
                        string model = parts[2];
                        int year = ParseInteger(parts[3]);
                        decimal price = ParseDecimal(parts[4]);
                        int wheels = ParseInteger(parts[5]);
                        string color = parts[6];
                        bool isNew = ParseBoolean(parts[7]);

                        readList.Add(new VehicleModel(id, make, model, year, price, wheels, color, isNew));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error reading inventory file: {ex.Message}");
            }

            return readList;
        }

        // --- Checkout ---
        public decimal Checkout()
        {
            decimal total = _shoppingCart.Sum(v => v.Price);
            _shoppingCart.Clear();
            return total;
        }

        // --- Parsing Helpers ---
        private int ParseInteger(string value)
        {
            return int.TryParse(value, out int result) ? result : 0;
        }

        private decimal ParseDecimal(string value)
        {
            return decimal.TryParse(value, out decimal result) ? result : 0m;
        }

        private bool ParseBoolean(string value)
        {
            return bool.TryParse(value, out bool result) ? result : false;
        }
    }
}

