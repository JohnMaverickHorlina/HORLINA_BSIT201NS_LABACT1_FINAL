using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HORLINA_BSIT201NS_LABACT1_FINAL
{
    public partial class Form1 : Form
    {
        public class Vehicle
        {
            public string PlateNumber { get; set; }
            public string VehicleType { get; set; }
            public int HoursParked { get; set; }
            public string Slot { get; set; }

            private const double CarRate = 50.00;
            private const double MotorcycleRate = 30.00;
            private const double VanRate = 70.00;
            private const double ServiceCharge = 20.00;

            public Vehicle(string plate, string type, int hours, string slot)
            {
                PlateNumber = plate;
                VehicleType = type;
                HoursParked = hours;
                Slot = slot;
            }

            public double CalculateStandardFee()
            {
                double rate = VehicleType == "Car" ? CarRate :
                              VehicleType == "Motorcycle" ? MotorcycleRate : VanRate;
                return rate * HoursParked;
            }

            public double CalculateOvertime()
            {
                return HoursParked > 8 ? (HoursParked - 8) * 15.00 : 0.00;
            }

            public double GetTotal()
            {
                return CalculateStandardFee() + CalculateOvertime() + ServiceCharge;
            }
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void txtPlateNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string plate = txtPlateNumber.Text.Trim();
            string btnSlot = txtAssignedSlot.Text.Trim();
            string newSlot = "btn" + btnSlot;

            Vehicle currentVehicle = new Vehicle(
                txtPlateNumber.Text,
                cmbVehicleType.SelectedItem.ToString(),
                int.Parse(txtHoursParked.Text),
                txtAssignedSlot.Text
            );

            lblTransPlate.Text = currentVehicle.PlateNumber;
            lblTransInfo.Text = currentVehicle.VehicleType;
            lblTransDuration.Text = currentVehicle.HoursParked + " hrs";
            lblTransSlot.Text = currentVehicle.Slot;
            lblOverTime.Text = "P" + currentVehicle.CalculateOvertime();

            
            lblStandardFee.Text = "P" + currentVehicle.CalculateStandardFee();
            lblServiceCharge.Text = "P20";
            lblTotal.Text = "P" + currentVehicle.GetTotal();

            UpdateSlotStatus(currentVehicle.Slot, currentVehicle.PlateNumber);
            OccupySlot(newSlot);

            string targetSlot = txtAssignedSlot.Text.ToUpper();

            Control[] foundControls = this.Controls.Find(targetSlot, true);

            if (foundControls.Length > 0 && foundControls[0] is Button slotButton)
            {
                slotButton.BackColor = Color.Red;

                slotButton.Text = txtPlateNumber.Text;

                slotButton.ForeColor = Color.White;
            }
            else
            {
                MessageBox.Show("Slot not found! Please check the Slot ID.");
            }
        }
        private void UpdateSlotStatus(string slotName, string plate)
        {
            Control[] foundSlots = this.Controls.Find(slotName, true);
            if (foundSlots.Length > 0 && foundSlots[0] is Button slotBtn)
            {
                slotBtn.BackColor = Color.Red;
                slotBtn.Text = plate;
            }
        }

        private void lblDispSlot_Click(object sender, EventArgs e)
        {

        }

        private void btnProcessPayment_Click(object sender, EventArgs e)
        {
            double total = double.Parse(lblTotal.Text.Replace("P", ""));
            double discount = 0;

            if (cmbDiscount.SelectedItem.ToString() == "Senior Citizen") discount = total * 0.20;
            else if (cmbDiscount.SelectedItem.ToString() == "Employee") discount = total * 0.15;

            double finalAmount = total - discount;
            double payAmount = double.Parse(txtPayAmount.Text);
            double change = payAmount - finalAmount;

            lblChange.Text = change.ToString("N2");
        }

        private void btnGenerateReceipt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lblChange.Text) || lblChange.Text == "0.00")
            {
                MessageBox.Show("Bayad muna bago bigay resibo.");
                return;
            }

            string receiptHeader = "-----------------------------------------------------------------\n"; 
            receiptHeader += "    SMART PARKING SYSTEM RECEIPT    \n";
            receiptHeader += "------------------------------------------------------------------\n\n";

            string details = $"Date: {DateTime.Now:MM/dd/yyyy HH:mm}\n" +
                             $"Plate Number:  {lblTransPlate.Text}\n" +
                             $"Vehicle Type:  {lblTransInfo.Text}\n" +
                             $"Slot Number:   {lblTransSlot.Text}\n" +
                             $"Duration:      {lblTransDuration.Text}\n" +
                             $"----------------------------------\n" +
                             $"Standard Fee:  {lblStandardFee.Text}\n" +
                             $"Overtime Fee:  {lblOverTime.Text}\n" +
                             $"Service Fee:   {lblServiceCharge.Text}\n" +
                             $"Total Amount:  {lblTotal.Text}\n" +
                             $"----------------------------------\n" +
                             $"Cash Paid:     P{txtPayAmount.Text}\n" +
                             $"Change:        P{lblChange.Text}\n\n" +
                             "   Thank you mga CuZtoMerzzzz!   ";

            rtpReceipt.Text = receiptHeader + details
                ;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPlateNumber.Clear();
            txtHoursParked.Clear();
            txtAssignedSlot.Clear();
            txtPayAmount.Clear();
            cmbVehicleType.SelectedIndex = -1;
            cmbDiscount.SelectedIndex = -1;

            lblTransPlate.Text = "-";
            lblTransInfo.Text = "-";
            lblTransDuration.Text = "-";
            lblTransSlot.Text = "-";
            lblOverTime.Text = "P0.00";

            lblStandardFee.Text = "P0.00";
            lblServiceCharge.Text = "P0.00";
            lblTotal.Text = "P0.00";
            lblChange.Text = "0.00";

            rtpReceipt.Clear();

            txtPlateNumber.Focus();
        }
        public void  OccupySlot(string slotName)
        {
            Button selectedslot;

            selectedslot = this.Controls.Find(slotName, true).FirstOrDefault() as Button;
         selectedslot.BackColor = Color.Red;

        }

        private void groupBox5_Enter(object sender, EventArgs e)
        {

        }
    }
    }