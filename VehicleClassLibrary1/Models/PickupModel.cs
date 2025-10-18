namespace VehicleClassLibrary.Models
{
    public class PickupModel : VehicleModel
    {
        public int BedLength { get; set; }

        public PickupModel() { }

        public PickupModel(int id, string make, string model, int year, decimal price, int numWheels, string color, bool isNew, int bedLength)
            : base(id, make, model, year, price, numWheels, color, isNew)
        {
            BedLength = bedLength;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Bed Length: {BedLength} ft";
        }
    }
}
