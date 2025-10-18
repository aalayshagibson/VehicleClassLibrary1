using System;
using System.Drawing;
using System.Windows.Forms;

namespace VehicleStoreGUIApp
{
    partial class FrmVehicleStore : Form
    {
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            // --- GroupBox: Vehicle Creation ---
            this.groupBoxVehicle = new GroupBox();
            this.lblVehicleTypeError = new Label();
            this.lblMakeError = new Label();
            this.lblModelError = new Label();
            this.lblYearError = new Label();
            this.lblPriceError = new Label();
            this.lblWheelsError = new Label();

            this.txtMake = new TextBox();
            this.txtModel = new TextBox();
            this.txtYear = new TextBox();
            this.txtPrice = new TextBox();
            this.txtWheels = new TextBox();
            this.btnCreateVehicle = new Button();

            this.rdoCar = new RadioButton();
            this.rdoMotorcycle = new RadioButton();
            this.rdoPickup = new RadioButton();
            this.rdoGenericVehicle = new RadioButton();

            // --- GroupBox: Specialty Properties ---
            this.groupBoxSpecialty = new GroupBox();
            this.lblSpecialtyBooleanError = new Label();
            this.lblSpecialtyDecimalError = new Label();
            this.rdoSpecialtyYes = new RadioButton();
            this.rdoSpecialtyNo = new RadioButton();
            this.txtSpecialtyDecimal = new TextBox();
            this.lblSpecialtyBoolean = new Label();
            this.lblSpecialtyDecimal = new Label();

            // --- GroupBox: Inventory ---
            this.groupBoxInventory = new GroupBox();
            this.lstInventory = new ListBox();

            // --- GroupBox: Shopping Cart ---
            this.groupBoxCart = new GroupBox();
            this.lstShoppingCart = new ListBox();
            this.btnAddToCart = new Button();
            this.btnCheckout = new Button();
            this.lblTotal = new Label();
            this.lblTotalAmount = new Label();

            // --- Form ---
            this.SuspendLayout();

            // ======================
            // groupBoxVehicle
            // ======================
            this.groupBoxVehicle.Text = "Create a Vehicle";
            this.groupBoxVehicle.Location = new Point(10, 10);
            this.groupBoxVehicle.Size = new Size(220, 320);

            // Vehicle radio buttons
            this.rdoCar.Text = "Car";
            this.rdoCar.Location = new Point(10, 20);

            this.rdoMotorcycle.Text = "Motorcycle";
            this.rdoMotorcycle.Location = new Point(80, 20);

            this.rdoPickup.Text = "Pickup";
            this.rdoPickup.Location = new Point(10, 50);

            this.rdoGenericVehicle.Text = "Vehicle";
            this.rdoGenericVehicle.Location = new Point(80, 50);

            this.groupBoxVehicle.Controls.AddRange(new Control[] {
                rdoCar, rdoMotorcycle, rdoPickup, rdoGenericVehicle
            });

            // Labels and TextBoxes
            this.txtMake.Location = new Point(60, 90);
            this.txtModel.Location = new Point(60, 120);
            this.txtYear.Location = new Point(60, 150);
            this.txtPrice.Location = new Point(60, 180);
            this.txtWheels.Location = new Point(60, 210);

            this.groupBoxVehicle.Controls.AddRange(new Control[] {
                txtMake, txtModel, txtYear, txtPrice, txtWheels
            });

            // Error Labels
            this.lblVehicleTypeError.Text = "Please select vehicle type";
            this.lblVehicleTypeError.ForeColor = Color.Red;
            this.lblVehicleTypeError.Location = new Point(10, 75);

            this.lblMakeError.Text = "Please enter a make";
            this.lblMakeError.ForeColor = Color.Red;
            this.lblMakeError.Location = new Point(60, 75);

            this.lblModelError.Text = "Please enter a model";
            this.lblModelError.ForeColor = Color.Red;
            this.lblModelError.Location = new Point(60, 105);

            this.lblYearError.Text = "Please enter a valid year";
            this.lblYearError.ForeColor = Color.Red;
            this.lblYearError.Location = new Point(60, 135);

            this.lblPriceError.Text = "Please enter a valid price";
            this.lblPriceError.ForeColor = Color.Red;
            this.lblPriceError.Location = new Point(60, 165);

            this.lblWheelsError.Text = "Please enter wheel count";
            this.lblWheelsError.ForeColor = Color.Red;
            this.lblWheelsError.Location = new Point(60, 195);

            this.groupBoxVehicle.Controls.AddRange(new Control[] {
                lblVehicleTypeError, lblMakeError, lblModelError, lblYearError, lblPriceError, lblWheelsError
            });

            // Button
            this.btnCreateVehicle.Text = "Create";
            this.btnCreateVehicle.Location = new Point(60, 240);
            this.groupBoxVehicle.Controls.Add(btnCreateVehicle);

            // ======================
            // groupBoxSpecialty
            // ======================
            this.groupBoxSpecialty.Text = "Specialty Properties";
            this.groupBoxSpecialty.Location = new Point(10, 340);
            this.groupBoxSpecialty.Size = new Size(220, 120);

            this.lblSpecialtyBoolean.Text = "Specialty Boolean";
            this.lblSpecialtyBoolean.Location = new Point(10, 20);

            this.rdoSpecialtyYes.Text = "Yes";
            this.rdoSpecialtyYes.Location = new Point(120, 20);

            this.rdoSpecialtyNo.Text = "No";
            this.rdoSpecialtyNo.Location = new Point(160, 20);

            this.lblSpecialtyBooleanError.Text = "Please select Yes or No";
            this.lblSpecialtyBooleanError.ForeColor = Color.Red;
            this.lblSpecialtyBooleanError.Location = new Point(10, 45);

            this.lblSpecialtyDecimal.Text = "Specialty Decimal";
            this.lblSpecialtyDecimal.Location = new Point(10, 70);

            this.txtSpecialtyDecimal.Location = new Point(120, 70);

            this.lblSpecialtyDecimalError.Text = "Enter a valid number";
            this.lblSpecialtyDecimalError.ForeColor = Color.Red;
            this.lblSpecialtyDecimalError.Location = new Point(10, 95);

            this.groupBoxSpecialty.Controls.AddRange(new Control[] {
                lblSpecialtyBoolean, rdoSpecialtyYes, rdoSpecialtyNo, lblSpecialtyBooleanError,
                lblSpecialtyDecimal, txtSpecialtyDecimal, lblSpecialtyDecimalError
            });

            // ======================
            // groupBoxInventory
            // ======================
            this.groupBoxInventory.Text = "Store Inventory";
            this.groupBoxInventory.Location = new Point(240, 10);
            this.groupBoxInventory.Size = new Size(220, 320);
            this.groupBoxInventory.Controls.Add(lstInventory);
            lstInventory.Location = new Point(10, 20);
            lstInventory.Size = new Size(200, 290);

            // ======================
            // groupBoxCart
            // ======================
            this.groupBoxCart.Text = "Shopping Cart";
            this.groupBoxCart.Location = new Point(470, 10);
            this.groupBoxCart.Size = new Size(220, 320);
            this.groupBoxCart.Controls.Add(lstShoppingCart);
            lstShoppingCart.Location = new Point(10, 20);
            lstShoppingCart.Size = new Size(200, 290);

            // Add To Cart Button
            this.btnAddToCart.Text = "Add To Cart";
            this.btnAddToCart.Location = new Point(470, 340);

            // Checkout Button
            this.btnCheckout.Text = "Checkout";
            this.btnCheckout.Location = new Point(570, 340);

            this.lblTotal.Text = "Total:";
            this.lblTotal.Location = new Point(470, 380);

            this.lblTotalAmount.Text = "$0";
            this.lblTotalAmount.Location = new Point(520, 380);

            // ======================
            // FrmVehicleStore
            // ======================
            this.ClientSize = new Size(710, 480);
            this.Controls.AddRange(new Control[] {
                groupBoxVehicle, groupBoxSpecialty, groupBoxInventory, groupBoxCart,
                btnAddToCart, btnCheckout, lblTotal, lblTotalAmount
            });

            this.Text = "Vehicle Store";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        // Controls
        private GroupBox groupBoxVehicle;
        private GroupBox groupBoxSpecialty;
        private GroupBox groupBoxInventory;
        private GroupBox groupBoxCart;

        private Label lblVehicleTypeError;
        private Label lblMakeError;
        private Label lblModelError;
        private Label lblYearError;
        private Label lblPriceError;
        private Label lblWheelsError;

        private TextBox txtMake;
        private TextBox txtModel;
        private TextBox txtYear;
        private TextBox txtPrice;
        private TextBox txtWheels;
        private Button btnCreateVehicle;

        private RadioButton rdoCar;
        private RadioButton rdoMotorcycle;
        private RadioButton rdoPickup;
        private RadioButton rdoGenericVehicle;

        private Label lblSpecialtyBoolean;
        private RadioButton rdoSpecialtyYes;
        private RadioButton rdoSpecialtyNo;
        private Label lblSpecialtyBooleanError;
        private Label lblSpecialtyDecimal;
        private TextBox txtSpecialtyDecimal;
        private Label lblSpecialtyDecimalError;

        private ListBox lstInventory;
        private ListBox lstShoppingCart;
        private Button btnAddToCart;
        private Button btnCheckout;
        private Label lblTotal;
        private Label lblTotalAmount;
    }
}
