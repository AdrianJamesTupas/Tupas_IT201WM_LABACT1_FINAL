using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LABACT1_FINAL
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            lblCurrentPlate.Text = txtPlateNumber.Text;
            lblCurrentVehicle.Text = cmbVehicleType.Text;
            lblCurrentDuration.Text = txtHours.Text + " hrs";
            lblCurrentSlot.Text = txtSlot.Text;

            double rate = 0;
            if (cmbVehicleType.Text == "Car") rate = 50;
            else if (cmbVehicleType.Text == "Motorcycle") rate = 30;
            else if (cmbVehicleType.Text == "Van") rate = 70;

            int hoursParked = int.Parse(txtHours.Text);
            double standard = rate * hoursParked;
            double overtime = hoursParked > 8 ? 30 : 0;

            lblStandardFee.Text = "P" + standard.ToString();
            lblOvertimeFee.Text = "P" + overtime.ToString();
            lblServiceCharge.Text = "P20";
            lblTotalFee.Text = "P" + (standard + 20 + overtime).ToString();

            UpdateSlotVisual(txtSlot.Text, txtPlateNumber.Text);
        }

        private void UpdateSlotVisual(string slotName, string plate)
        {
            Control[] found = this.Controls.Find("btn" + slotName, true);
            if (found.Length > 0 && found[0] is Button btn)
            {
                btn.BackColor = Color.Red;
                btn.Text = plate;
            }
        }

        private void btnProcessPayment_Click(object sender, EventArgs e)
        {
            ParkingDetails entry = new ParkingDetails(
                txtPlateNumber.Text,
                cmbVehicleType.Text,
                int.Parse(txtHours.Text),
                txtSlot.Text,
                cmbDiscount.Text
            );

            double finalTotal = entry.CalculateTotal();
            double paidAmount = double.Parse(txtPayAmount.Text);
            double change = paidAmount - finalTotal;

            lblChange.Text = change.ToString("N2");
        }

        private void btnGenerateReceipt_Click(object sender, EventArgs e)
        {
            rtbReceipt.Clear();
            rtbReceipt.SelectionAlignment = HorizontalAlignment.Center;
            rtbReceipt.AppendText("PARKING RECIPT\n");
            rtbReceipt.AppendText("---------------------------\n");
            rtbReceipt.AppendText($"Plate: {lblCurrentPlate.Text}\n");
            rtbReceipt.AppendText($"Vehicle: {lblCurrentVehicle.Text}\n");
            rtbReceipt.AppendText($"Slot: {lblCurrentSlot.Text}\n");
            rtbReceipt.AppendText($"Duration: {lblCurrentDuration.Text}\n");
            rtbReceipt.AppendText("---------------------------\n");
            rtbReceipt.AppendText($"Total Due: {lblTotalFee.Text}\n");
            rtbReceipt.AppendText($"Paid: P{txtPayAmount.Text}\n");
            rtbReceipt.AppendText($"Change: P{lblChange.Text}\n");
            rtbReceipt.AppendText("---------------------------\n");
            rtbReceipt.AppendText("THANK YOU!");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPlateNumber.Clear();
            txtHours.Clear();
            txtSlot.Clear();
            txtPayAmount.Clear();
            rtbReceipt.Clear();
            lblCurrentPlate.Text = "---";
            lblCurrentVehicle.Text = "---";
            lblCurrentDuration.Text = "---";
            lblCurrentSlot.Text = "---";
            lblStandardFee.Text = "P0";
            lblOvertimeFee.Text = "P0";
            lblTotalFee.Text = "P0";
            lblChange.Text = "0";
        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            string targetSlot = txtSlot.Text;

            if (string.IsNullOrWhiteSpace(targetSlot))
            {
                MessageBox.Show("Please enter a slot number (e.g., A1) to update.");
                return;
            }

            Control[] found = this.Controls.Find("btn" + targetSlot, true);

            if (found.Length > 0 && found[0] is Button slotButton)
            {
                if (slotButton.BackColor == Color.Red)
                {
                    slotButton.BackColor = Color.Lime;
                    slotButton.Text = targetSlot;
                    MessageBox.Show($"Slot {targetSlot} is now Available.");
                }
                else
                {
                    slotButton.BackColor = Color.Red;
                    slotButton.Text = txtPlateNumber.Text;
                    MessageBox.Show($"Slot {targetSlot} is now Occupied.");
                }
            }
        }

        private void Slot_Click(object sender, EventArgs e)
        {
            if (sender is Button clickedButton)
            {
                string slotId = clickedButton.Name.Replace("btn", "");
                txtSlot.Text = slotId;
            }
        }
    }
}