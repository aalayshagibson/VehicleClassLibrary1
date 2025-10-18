/*
 * Author: [AA'Laysha Gibson]
 * Class: CST-250
 * Date: [10-15-2025]
 * Project: VehicleClassLibrary
 */

namespace VehicleClassLibrary.Models
{
    public class CarModel : VehicleModel
    {
        public int NumDoors { get; set; }

        public CarModel() { }

        public CarModel(int id, string make, string model, int year, decimal price, int numWheels, string color, bool isNew, int numDoors)
            : base(id, make, model, year, price, numWheels, color, isNew)
        {
            NumDoors = numDoors;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Doors: {NumDoors}";
        }
    }
}
