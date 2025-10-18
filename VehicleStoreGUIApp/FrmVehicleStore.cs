using System;
using System.Drawing;
using System.Windows.Forms;
using VehicleClassLibrary;
using VehicleClassLibrary.Models;

namespace VehicleStoreGUIApp
{
    public partial class FrmVehicleStore : Form
    {
        private string currentVehicleType = ""; // Tracks which vehicle type is selected
        private StoreLogic storeLogic;

        public FrmVehicleStore()
        {
            InitializeComponent();
            storeLogic = new StoreLogic();

            // Hide all error labels initially
            lblMakeError.Visible = false;
            lblModelError.Visible = false;
            lblYearError.Visible = false;
            lblPriceError.Visible = false;
            lblWheelsError.Visible = false;
            lblSpecialtyBooleanError.Visible = false;
            lblSpecialtyDecimalError.Visible = false;
        }

        private void RdoCarClickEH(object sender, EventArgs e)
        {
            currentVehicleType = "Car";

            lblSpecialtyBoolean.Text = "Has Sunroof?";
            lblSpecialtyDecimal.Text = "Engine Size (L)";

            lblSpecialtyBoolean.Visible = true;
            rdoSpecialtyYes.Visible = true;
            rdoSpecialtyNo.Visible = true;
            lblSpecialtyDecimal.Visible = true;
            txtSpecialtyDecimal.Visible = true;
        }

        private void RdoMotorcycleClickEH(object sender, EventArgs e)
        {
            currentVehicleType = "Motorcycle";

            lblSpecialtyBoolean.Text = "Has Sidecar?";
            lblSpecialtyDecimal.Text = "Engine CC";

            lblSpecialtyBoolean.Visible = true;
            rdoSpecialtyYes.Visible = true;
            rdoSpecialtyNo.Visible = true;
            lblSpecialtyDecimal.Visible = true;
            txtSpecialtyDecimal.Visible = true;
        }

        private void RdoPickupClickEH(object sender, EventArgs e)
        {
            currentVehicleType = "Pickup";

            lblSpecialtyBoolean.Text = "Is 4x4?";
            lblSpecialtyDecimal.Text = "Bed Length (ft)";

            lblSpecialtyBoolean.Visible = true;
            rdoSpecialtyYes.Visible = true;
            rdoSpecialtyNo.Visible = true;
            lblSpecialtyDecimal.Visible = true;
            txtSpecialtyDecimal.Visible = true;
        }

        private void RdoGenericVehicleClickEH(object sender, EventArgs e)
        {
            currentVehicleType = "Vehicle";

            lblSpecialtyBoolean.Visible = false;
            rdoSpecialtyYes.Visible = false;
            rdoSpecialtyNo.Visible = false;
            lblSpecialtyDecimal.Visible = false;
            txtSpecialtyDecimal.Visible = false;
        }

        private void BtnCreateVehicleClickEH(object sender, EventArgs e)
        {
            // Reset error labels
            lblMakeError.Visible = false;
            lblModelError.Visible = false;
            lblYearError.Visible = false;
            lblPriceError.Visible = false;
            lblWheelsError.Visible = false;
            lblSpecialtyBooleanError.Visible = false;
            lblSpecialtyDecimalError.Visible = false;

            // Validate input
            bool valid = true;

            if (string.IsNullOrWhiteSpace(txtMake.Text))
            {
                lblMakeError.Visible = true;
                valid = false;
            }
            if (string.IsNullOrWhiteSpace(txtModel.Text))
            {
                lblModelError.Visible = true;
                valid = false;
            }
            if (!int.TryParse(txtYear.Text, out int year))
            {
                lblYearError.Visible = true;
                valid = false;
            }
            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                lblPriceError.Visible = true;
                valid = false;
            }
            if (!int.TryParse(txtWheels.Text, out int wheels))
            {
                lblWheelsError.Visible = true;
                valid = false;
            }
            if ((rdoSpecialtyYes.Visible || rdoSpecialtyNo.Visible) &&
                !(rdoSpecialtyYes.Checked || rdoSpecialtyNo.Checked))
            {
                lblSpecialtyBooleanError.Visible = true;
                valid = false;
            }
            decimal specialtyValue = 0;
            if (txtSpecialtyDecimal.Visible && !decimal.TryParse(txtSpecialtyDecimal.Text, out specialtyValue))
            {
                lblSpecialtyDecimalError.Visible = true;
                valid = false;
            }

            if (!valid) return;

            // Create vehicle
            bool specialtyBool = rdoSpecialtyYes.Checked;

            var vehicle = new VehicleModel(
                id: new Random().Next(1, 1000),
                make: txtMake.Text,
                model: txtModel.Text,
                year: year,
                price: price,
                numWheels: wheels,
                color: "N/A",
                isNew: true
            );

            storeLogic.AddVehicleToInventory(vehicle);
            MessageBox.Show($"{currentVehicleType} created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Reset form
            txtMake.Clear();
            txtModel.Clear();
            txtYear.Clear();
            txtPrice.Clear();
            txtWheels.Clear();
            txtSpecialtyDecimal.Clear();
            rdoSpecialtyYes.Checked = false;
            rdoSpecialtyNo.Checked = false;
        }
    }
}


