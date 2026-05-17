namespace Smart_Parking_Management_System
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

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
            this.lblTitle = new System.Windows.Forms.Label();

            // input group
            this.grpInput = new System.Windows.Forms.GroupBox();
            this.lblPlate = new System.Windows.Forms.Label();
            this.txtPlate = new System.Windows.Forms.TextBox();
            this.lblVehicle = new System.Windows.Forms.Label();
            this.cmbVehicle = new System.Windows.Forms.ComboBox();
            this.lblHours = new System.Windows.Forms.Label();
            this.nudHours = new System.Windows.Forms.NumericUpDown();
            this.lblSelectedSlot = new System.Windows.Forms.Label();
            this.lblRates = new System.Windows.Forms.Label();

            // discount group
            this.grpDiscount = new System.Windows.Forms.GroupBox();
            this.chkDiscount = new System.Windows.Forms.CheckBox();
            this.lblDiscountType = new System.Windows.Forms.Label();
            this.cmbDiscountType = new System.Windows.Forms.ComboBox();

            // buttons
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnReceipt = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();

            // parking grid group
            this.grpSlots = new System.Windows.Forms.GroupBox();
            this.pnlSlots = new System.Windows.Forms.Panel();
            this.lblLegend = new System.Windows.Forms.Label();

            // receipt group
            this.grpReceipt = new System.Windows.Forms.GroupBox();
            this.rtbReceipt = new System.Windows.Forms.RichTextBox();

            this.grpInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudHours)).BeginInit();
            this.grpDiscount.SuspendLayout();
            this.grpSlots.SuspendLayout();
            this.grpReceipt.SuspendLayout();
            this.SuspendLayout();

            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1140, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "SMART PARKING MANAGEMENT SYSTEM";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // grpInput
            // 
            this.grpInput.Controls.Add(this.lblPlate);
            this.grpInput.Controls.Add(this.txtPlate);
            this.grpInput.Controls.Add(this.lblVehicle);
            this.grpInput.Controls.Add(this.cmbVehicle);
            this.grpInput.Controls.Add(this.lblHours);
            this.grpInput.Controls.Add(this.nudHours);
            this.grpInput.Controls.Add(this.lblSelectedSlot);
            this.grpInput.Controls.Add(this.lblRates);
            this.grpInput.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpInput.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.grpInput.Location = new System.Drawing.Point(20, 55);
            this.grpInput.Name = "grpInput";
            this.grpInput.Size = new System.Drawing.Size(370, 200);
            this.grpInput.TabIndex = 1;
            this.grpInput.TabStop = false;
            this.grpInput.Text = "Vehicle Registration";

            // 
            // lblPlate
            // 
            this.lblPlate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPlate.Location = new System.Drawing.Point(20, 35);
            this.lblPlate.Name = "lblPlate";
            this.lblPlate.Size = new System.Drawing.Size(110, 22);
            this.lblPlate.Text = "Plate Number:";

            // 
            // txtPlate
            // 
            this.txtPlate.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPlate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPlate.Location = new System.Drawing.Point(140, 32);
            this.txtPlate.Name = "txtPlate";
            this.txtPlate.Size = new System.Drawing.Size(210, 23);
            this.txtPlate.TabIndex = 0;

            // 
            // lblVehicle
            // 
            this.lblVehicle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblVehicle.Location = new System.Drawing.Point(20, 70);
            this.lblVehicle.Name = "lblVehicle";
            this.lblVehicle.Size = new System.Drawing.Size(110, 22);
            this.lblVehicle.Text = "Vehicle Type:";

            // 
            // cmbVehicle
            // 
            this.cmbVehicle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVehicle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbVehicle.Items.AddRange(new object[] { "Car", "Motorcycle", "Van" });
            this.cmbVehicle.Location = new System.Drawing.Point(140, 67);
            this.cmbVehicle.Name = "cmbVehicle";
            this.cmbVehicle.Size = new System.Drawing.Size(210, 23);
            this.cmbVehicle.TabIndex = 1;

            // 
            // lblHours
            // 
            this.lblHours.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHours.Location = new System.Drawing.Point(20, 105);
            this.lblHours.Name = "lblHours";
            this.lblHours.Size = new System.Drawing.Size(110, 22);
            this.lblHours.Text = "Hours Parked:";

            // 
            // nudHours
            // 
            this.nudHours.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudHours.Location = new System.Drawing.Point(140, 102);
            this.nudHours.Maximum = new decimal(new int[] { 24, 0, 0, 0 });
            this.nudHours.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudHours.Name = "nudHours";
            this.nudHours.Size = new System.Drawing.Size(100, 23);
            this.nudHours.TabIndex = 2;
            this.nudHours.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // 
            // lblSelectedSlot
            // 
            this.lblSelectedSlot.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSelectedSlot.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.lblSelectedSlot.Location = new System.Drawing.Point(20, 140);
            this.lblSelectedSlot.Name = "lblSelectedSlot";
            this.lblSelectedSlot.Size = new System.Drawing.Size(330, 22);
            this.lblSelectedSlot.Text = "Selected Slot:  (none — click a green slot →)";

            // 
            // lblRates
            // 
            this.lblRates.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic);
            this.lblRates.ForeColor = System.Drawing.Color.Gray;
            this.lblRates.Location = new System.Drawing.Point(20, 170);
            this.lblRates.Name = "lblRates";
            this.lblRates.Size = new System.Drawing.Size(340, 20);
            this.lblRates.Text = "Rates:  Car ₱50/hr  •  Motorcycle ₱30/hr  •  Van ₱70/hr";

            // 
            // grpDiscount
            // 
            this.grpDiscount.Controls.Add(this.chkDiscount);
            this.grpDiscount.Controls.Add(this.lblDiscountType);
            this.grpDiscount.Controls.Add(this.cmbDiscountType);
            this.grpDiscount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpDiscount.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.grpDiscount.Location = new System.Drawing.Point(20, 265);
            this.grpDiscount.Name = "grpDiscount";
            this.grpDiscount.Size = new System.Drawing.Size(370, 90);
            this.grpDiscount.TabIndex = 2;
            this.grpDiscount.TabStop = false;
            this.grpDiscount.Text = "Discount Options";

            // 
            // chkDiscount
            // 
            this.chkDiscount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkDiscount.Location = new System.Drawing.Point(20, 30);
            this.chkDiscount.Name = "chkDiscount";
            this.chkDiscount.Size = new System.Drawing.Size(140, 22);
            this.chkDiscount.TabIndex = 0;
            this.chkDiscount.Text = "Apply Discount";
            this.chkDiscount.UseVisualStyleBackColor = true;
            this.chkDiscount.CheckedChanged += new System.EventHandler(this.ChkDiscount_CheckedChanged);

            // 
            // lblDiscountType
            // 
            this.lblDiscountType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDiscountType.Location = new System.Drawing.Point(170, 32);
            this.lblDiscountType.Name = "lblDiscountType";
            this.lblDiscountType.Size = new System.Drawing.Size(40, 22);
            this.lblDiscountType.Text = "Type:";

            // 
            // cmbDiscountType
            // 
            this.cmbDiscountType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDiscountType.Enabled = false;
            this.cmbDiscountType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbDiscountType.Items.AddRange(new object[] { "Senior Citizen", "Employee" });
            this.cmbDiscountType.Location = new System.Drawing.Point(215, 30);
            this.cmbDiscountType.Name = "cmbDiscountType";
            this.cmbDiscountType.Size = new System.Drawing.Size(135, 23);
            this.cmbDiscountType.TabIndex = 1;

            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(30, 130, 76);
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Location = new System.Drawing.Point(20, 365);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(170, 38);
            this.btnRegister.TabIndex = 3;
            this.btnRegister.Text = "Register Vehicle";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.BtnRegister_Click);

            // 
            // btnReceipt
            // 
            this.btnReceipt.BackColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.btnReceipt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReceipt.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnReceipt.ForeColor = System.Drawing.Color.White;
            this.btnReceipt.Location = new System.Drawing.Point(200, 365);
            this.btnReceipt.Name = "btnReceipt";
            this.btnReceipt.Size = new System.Drawing.Size(170, 38);
            this.btnReceipt.TabIndex = 4;
            this.btnReceipt.Text = "Generate Receipt";
            this.btnReceipt.UseVisualStyleBackColor = false;
            this.btnReceipt.Click += new System.EventHandler(this.BtnReceipt_Click);

            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(180, 180, 180);
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClear.Location = new System.Drawing.Point(20, 410);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(170, 38);
            this.btnClear.TabIndex = 5;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.BtnClear_Click);

            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(200, 410);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(170, 38);
            this.btnExit.TabIndex = 6;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.BtnExit_Click);

            // 
            // grpSlots
            // 
            this.grpSlots.Controls.Add(this.pnlSlots);
            this.grpSlots.Controls.Add(this.lblLegend);
            this.grpSlots.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpSlots.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.grpSlots.Location = new System.Drawing.Point(410, 55);
            this.grpSlots.Name = "grpSlots";
            this.grpSlots.Size = new System.Drawing.Size(360, 400);
            this.grpSlots.TabIndex = 7;
            this.grpSlots.TabStop = false;
            this.grpSlots.Text = "Parking Status";

            // 
            // pnlSlots
            // 
            this.pnlSlots.BackColor = System.Drawing.Color.White;
            this.pnlSlots.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSlots.Location = new System.Drawing.Point(15, 25);
            this.pnlSlots.Name = "pnlSlots";
            this.pnlSlots.Size = new System.Drawing.Size(330, 340);
            this.pnlSlots.TabIndex = 0;

            // 
            // lblLegend
            // 
            this.lblLegend.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic);
            this.lblLegend.ForeColor = System.Drawing.Color.Gray;
            this.lblLegend.Location = new System.Drawing.Point(15, 370);
            this.lblLegend.Name = "lblLegend";
            this.lblLegend.Size = new System.Drawing.Size(330, 20);
            this.lblLegend.Text = "Green = Available  •  Gold = Selected  •  Red = Occupied";
            this.lblLegend.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // grpReceipt
            // 
            this.grpReceipt.Controls.Add(this.rtbReceipt);
            this.grpReceipt.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpReceipt.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.grpReceipt.Location = new System.Drawing.Point(790, 55);
            this.grpReceipt.Name = "grpReceipt";
            this.grpReceipt.Size = new System.Drawing.Size(370, 400);
            this.grpReceipt.TabIndex = 8;
            this.grpReceipt.TabStop = false;
            this.grpReceipt.Text = "Transaction Summary / Receipt";

            // 
            // rtbReceipt
            // 
            this.rtbReceipt.BackColor = System.Drawing.Color.White;
            this.rtbReceipt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbReceipt.Font = new System.Drawing.Font("Consolas", 9F);
            this.rtbReceipt.Location = new System.Drawing.Point(15, 25);
            this.rtbReceipt.Name = "rtbReceipt";
            this.rtbReceipt.ReadOnly = true;
            this.rtbReceipt.Size = new System.Drawing.Size(340, 360);
            this.rtbReceipt.TabIndex = 0;
            this.rtbReceipt.Text = "";

            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.ClientSize = new System.Drawing.Size(1180, 475);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.grpInput);
            this.Controls.Add(this.grpDiscount);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.btnReceipt);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.grpSlots);
            this.Controls.Add(this.grpReceipt);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Smart Parking Management System";

            this.grpInput.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudHours)).EndInit();
            this.grpDiscount.ResumeLayout(false);
            this.grpSlots.ResumeLayout(false);
            this.grpReceipt.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.Label lblPlate;
        private System.Windows.Forms.TextBox txtPlate;
        private System.Windows.Forms.Label lblVehicle;
        private System.Windows.Forms.ComboBox cmbVehicle;
        private System.Windows.Forms.Label lblHours;
        private System.Windows.Forms.NumericUpDown nudHours;
        private System.Windows.Forms.Label lblSelectedSlot;
        private System.Windows.Forms.Label lblRates;
        private System.Windows.Forms.GroupBox grpDiscount;
        private System.Windows.Forms.CheckBox chkDiscount;
        private System.Windows.Forms.Label lblDiscountType;
        private System.Windows.Forms.ComboBox cmbDiscountType;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnReceipt;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.GroupBox grpSlots;
        private System.Windows.Forms.Panel pnlSlots;
        private System.Windows.Forms.Label lblLegend;
        private System.Windows.Forms.GroupBox grpReceipt;
        private System.Windows.Forms.RichTextBox rtbReceipt;
    }
}