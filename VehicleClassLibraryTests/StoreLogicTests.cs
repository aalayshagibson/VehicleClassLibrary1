/*
 * Author: [AA'Laysha Gibson]
 * Class: CST-250
 * Date: [10-17-2025]
 * Project: VehicleClassLibrary.Services.BusinessLogicLayer
 */

using System;
using System.Collections.Generic;
using VehicleClassLibrary.Models;
using VehicleClassLibrary.Services.DataAccessLayer;

namespace VehicleClassLibrary.Services.BusinessLogicLayer
{
    public class StoreLogic
    {
        private readonly StoreDAO _storeDAO;

        public StoreLogic()
        {
            _storeDAO = new StoreDAO();

            // Load inventory if available
            var existingInventory = _storeDAO.ReadInventory();
            if (existingInventory.Count > 0)
            {
                foreach (var v in existingInventory)
                {
                    _storeDAO.AddVehicleToInventory(v);
                }
            }
        }

        // Adds a vehicle to inventory and returns its assigned ID
        public int AddVehicleToInventory(VehicleModel vehicle)
        {
            if (vehicle == null)
                throw new ArgumentNullException(nameof(vehicle));

            return _storeDAO.AddVehicleToInventory(vehicle);
        }

        // Adds a vehicle to the shopping cart by ID
        public int AddVehicleToCart(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Vehicle ID must be positive.");

            return _storeDAO.AddVehicleToCart(id);
        }

        // Returns the entire inventory list
        public List<VehicleModel> GetInventory()
        {
            return _storeDAO.GetInventory();
        }

        // Returns the current shopping cart
        public List<VehicleModel> GetShoppingCart()
        {
            return _storeDAO.GetShoppingCart();
        }

        // Processes checkout, calculates total, and clears cart
        public decimal Checkout()
        {
            return _storeDAO.Checkout();
        }

        // Saves current inventory to text file
        public bool SaveInventoryToFile()
        {
            return _storeDAO.WriteInventory();
        }
    }
}
