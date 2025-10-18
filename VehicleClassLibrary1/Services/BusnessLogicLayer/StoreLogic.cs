using System.Collections.Generic;
using VehicleClassLibrary.Models;

namespace VehicleClassLibrary
{
    public class StoreLogic
    {
        private List<VehicleModel> inventory = new List<VehicleModel>();
        private List<VehicleModel> cart = new List<VehicleModel>();

        // Public read-only properties
        public List<VehicleModel> Inventory => inventory;
        public List<VehicleModel> Cart => cart;

        // Methods for Program.cs
        public List<VehicleModel> GetInventoryList()
        {
            return new List<VehicleModel>(inventory);
        }

        public List<VehicleModel> GetCartList()
        {
            return new List<VehicleModel>(cart);
        }

        public void AddVehicleToInventory(VehicleModel vehicle)
        {
            inventory.Add(vehicle);
        }

        public void AddVehicleToCart(int vehicleId)
        {
            var vehicle = inventory.Find(v => v.Id == vehicleId);
            if (vehicle != null)
                cart.Add(vehicle);
        }

        public decimal Checkout()
        {
            decimal total = 0;
            foreach (var v in cart)
                total += v.Price;

            cart.Clear(); // Empty the cart after checkout
            return total;
        }
    }
}
