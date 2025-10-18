namespace VehicleClassLibrary.Models
{
    public class MotorcycleModel : VehicleModel
    {
        public bool HasSidecar { get; set; }

        public MotorcycleModel() { }

        public MotorcycleModel(int id, string make, string model, int year, decimal price, int numWheels, string color, bool isNew, bool hasSidecar)
            : base(id, make, model, year, price, numWheels, color, isNew)
        {
            HasSidecar = hasSidecar;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Sidecar: {HasSidecar}";
        }
    }
}
