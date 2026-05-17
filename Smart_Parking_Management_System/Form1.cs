using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Smart_Parking_Management_System
{
    public partial class Form1 : Form
    {
        // ----- slot configuration -----
        private readonly string[] rowLabels = { "A", "B", "C", "D", "E", "F", "G" };
        private const int COLUMNS = 5;

        // ----- data -----
        private Dictionary<string, Button> slotButtons = new Dictionary<string, Button>();
        private Dictionary<string, ParkingTransaction> occupiedSlots = new Dictionary<string, ParkingTransaction>();
        private string selectedSlot = null;
        private ParkingTransaction currentTransaction;

        // ----- colors -----
        private readonly Color clrAvailable = Color.FromArgb(40, 200, 70);
        private readonly Color clrSelected = Color.Gold;
        private readonly Color clrOccupied = Color.FromArgb(220, 53, 69);

        public Form1()
        {
            InitializeComponent();
            cmbVehicle.SelectedIndex = 0;
            cmbDiscountType.SelectedIndex = 0;
            BuildSlotGrid();
        }

        // ---------- BUILD SLOT GRID ----------
        private void BuildSlotGrid()
        {
            int btnW = 55, btnH = 38;
            int gapX = 8, gapY = 8;
            int rows = rowLabels.Length;

            // center the grid inside the panel
            int gridW = COLUMNS * btnW + (COLUMNS - 1) * gapX;
            int gridH = rows * btnH + (rows - 1) * gapY;
            int startX = (pnlSlots.Width - gridW) / 2;
            int startY = (pnlSlots.Height - gridH) / 2;

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < COLUMNS; c++)
                {
                    string slotId = $"{rowLabels[r]}{c + 1}";

                    Button b = new Button
                    {
                        Name = "btnSlot_" + slotId,
                        Text = slotId,
                        Tag = slotId,
                        Size = new Size(btnW, btnH),
                        Location = new Point(startX + c * (btnW + gapX), startY + r * (btnH + gapY)),
                        BackColor = clrAvailable,
                        ForeColor = Color.White,
                        Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                        FlatStyle = FlatStyle.Flat,
                        Cursor = Cursors.Hand
                    };
                    b.FlatAppearance.BorderSize = 1;
                    b.FlatAppearance.BorderColor = Color.FromArgb(20, 130, 50);
                    b.Click += SlotButton_Click;

                    slotButtons[slotId] = b;
                    pnlSlots.Controls.Add(b);
                }
            }
        }

        // ---------- SLOT CLICK ----------
        private void SlotButton_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;
            string slotId = b.Tag.ToString();

            // occupied → offer to release
            if (occupiedSlots.ContainsKey(slotId))
            {
                var t = occupiedSlots[slotId];
                string info = $"Slot {slotId} is occupied.\r\n\r\n"
                            + $"Plate:    {t.PlateNumber}\r\n"
                            + $"Vehicle:  {t.VehicleType}\r\n"
                            + $"Hours:    {t.HoursParked}\r\n"
                            + $"Time In:  {t.TimeIn:yyyy-MM-dd HH:mm}\r\n\r\n"
                            + "Do you want to release this slot?";

                DialogResult res = MessageBox.Show(info, "Slot Info",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (res == DialogResult.Yes)
                    ReleaseSlot(slotId);
                return;
            }

            // available → select it
            SelectSlot(slotId);
        }

        private void SelectSlot(string slotId)
        {
            // deselect previous
            if (selectedSlot != null && slotButtons.ContainsKey(selectedSlot)
                && !occupiedSlots.ContainsKey(selectedSlot))
            {
                MarkAvailable(selectedSlot);
            }

            // select new
            selectedSlot = slotId;
            Button b = slotButtons[slotId];
            b.BackColor = clrSelected;
            b.ForeColor = Color.Black;
            b.FlatAppearance.BorderColor = Color.DarkOrange;
            b.FlatAppearance.BorderSize = 2;

            lblSelectedSlot.ForeColor = Color.FromArgb(30, 130, 76);
            lblSelectedSlot.Text = $"Selected Slot:  {slotId}";
        }

        private void MarkAvailable(string slotId)
        {
            Button b = slotButtons[slotId];
            b.Text = slotId;
            b.BackColor = clrAvailable;
            b.ForeColor = Color.White;
            b.FlatAppearance.BorderColor = Color.FromArgb(20, 130, 50);
            b.FlatAppearance.BorderSize = 1;
        }

        private void MarkOccupied(string slotId, ParkingTransaction t)
        {
            Button b = slotButtons[slotId];
            // show first 3 alphanumeric chars of plate (matches your screenshot style)
            string display = Regex.Replace(t.PlateNumber, "[^A-Z0-9]", "");
            if (display.Length > 3) display = display.Substring(0, 3);
            b.Text = display;
            b.BackColor = clrOccupied;
            b.ForeColor = Color.White;
            b.FlatAppearance.BorderColor = Color.FromArgb(150, 30, 40);
            b.FlatAppearance.BorderSize = 1;
        }

        private void ReleaseSlot(string slotId)
        {
            occupiedSlots.Remove(slotId);
            MarkAvailable(slotId);
            if (currentTransaction != null && currentTransaction.ParkingSlot == slotId)
                currentTransaction = null;
            lblSelectedSlot.ForeColor = Color.FromArgb(192, 57, 43);
            lblSelectedSlot.Text = "Selected Slot:  (none — click a green slot →)";
        }

        // ---------- EVENT HANDLERS ----------
        private void ChkDiscount_CheckedChanged(object sender, EventArgs e)
        {
            cmbDiscountType.Enabled = chkDiscount.Checked;
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlate.Text))
            {
                MessageBox.Show("Please enter a plate number.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPlate.Focus();
                return;
            }

            if (string.IsNullOrEmpty(selectedSlot))
            {
                MessageBox.Show("Please click on an available (green) slot first.", "No Slot Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (occupiedSlots.ContainsKey(selectedSlot))
            {
                MessageBox.Show($"Slot {selectedSlot} is already occupied.", "Slot Unavailable",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // create object using overloaded constructor
            currentTransaction = new ParkingTransaction(
                txtPlate.Text.Trim(),
                cmbVehicle.SelectedItem.ToString(),
                (int)nudHours.Value,
                selectedSlot,
                chkDiscount.Checked,
                chkDiscount.Checked ? cmbDiscountType.SelectedItem.ToString() : "None"
            );

            // mark slot occupied
            occupiedSlots[selectedSlot] = currentTransaction;
            MarkOccupied(selectedSlot, currentTransaction);

            // quick summary in receipt panel
            string s = "VEHICLE REGISTERED SUCCESSFULLY\r\n\r\n";
            s += $"Plate Number:  {currentTransaction.PlateNumber}\r\n";
            s += $"Vehicle Type:  {currentTransaction.VehicleType}\r\n";
            s += $"Hours Parked:  {currentTransaction.HoursParked}\r\n";
            s += $"Parking Slot:  {currentTransaction.ParkingSlot}\r\n";
            s += $"\r\nParking Fee:        PHP {currentTransaction.ComputeBaseFee():F2}\r\n";
            if (currentTransaction.ComputeOvertimeFee() > 0)
                s += $"Overtime Fee:       PHP {currentTransaction.ComputeOvertimeFee():F2}\r\n";
            s += $"Service Charge:     PHP 20.00\r\n";
            if (currentTransaction.HasDiscount)
                s += $"Discount:          -PHP {currentTransaction.ComputeDiscount():F2}\r\n";
            s += $"\r\nTOTAL AMOUNT DUE:   PHP {currentTransaction.ComputeTotal():F2}\r\n";
            s += "\r\nClick 'Generate Receipt' for the official receipt.";
            rtbReceipt.Text = s;

            // reset selection
            selectedSlot = null;
            lblSelectedSlot.ForeColor = Color.FromArgb(192, 57, 43);
            lblSelectedSlot.Text = "Selected Slot:  (none — click a green slot →)";
        }

        private void BtnReceipt_Click(object sender, EventArgs e)
        {
            if (currentTransaction == null)
            {
                MessageBox.Show("Please register a vehicle first.", "No Transaction",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            rtbReceipt.Text = currentTransaction.GenerateReceipt();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtPlate.Clear();
            cmbVehicle.SelectedIndex = 0;
            nudHours.Value = 1;
            chkDiscount.Checked = false;
            cmbDiscountType.SelectedIndex = 0;
            rtbReceipt.Clear();
            currentTransaction = null;

            // deselect the slot but DO NOT release occupied ones
            if (selectedSlot != null && !occupiedSlots.ContainsKey(selectedSlot))
                MarkAvailable(selectedSlot);
            selectedSlot = null;

            lblSelectedSlot.ForeColor = Color.FromArgb(192, 57, 43);
            lblSelectedSlot.Text = "Selected Slot:  (none — click a green slot →)";
            txtPlate.Focus();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}