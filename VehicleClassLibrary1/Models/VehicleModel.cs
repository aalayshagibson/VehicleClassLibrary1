using System;

namespace VehicleClassLibrary.Models
{
    public class VehicleModel
    {
        // Properties
        public int Id { get; set; }
        public string Make { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public decimal Price { get; set; }
        public int NumWheels { get; set; }
        public string Color { get; set; } = string.Empty;   // ✅ New property
        public bool IsNew { get; set; }                     // ✅ New property

        // Default constructor (for serialization or empty init)
        public VehicleModel() { }

        // Updated constructor
        public VehicleModel(int id, string make, string model, int year, decimal price, int numWheels, string color, bool isNew)
        {
            Id = id;
            Make = make;
            Model = model;
            Year = year;
            Price = price;
            NumWheels = numWheels;
            Color = color;
            IsNew = isNew;
        }

        public override string ToString()
        {
            return $"{Id}: {Year} {Make} {Model} - ${Price} | Wheels: {NumWheels} | Color: {Color} | New: {IsNew}";
        }
    }
}
