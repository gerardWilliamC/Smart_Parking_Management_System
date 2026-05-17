using System;

namespace Smart_Parking_Management_System
{
    public class ParkingTransaction
    {
        // properties — the data each parking record holds
        public string PlateNumber { get; set; }
        public string VehicleType { get; set; }
        public int HoursParked { get; set; }
        public string ParkingSlot { get; set; }   // <-- now string (e.g. "A3")
        public bool HasDiscount { get; set; }
        public string DiscountType { get; set; }
        public DateTime TimeIn { get; set; }

        // business rule constants
        private const decimal SERVICE_CHARGE = 20m;
        private const decimal OVERTIME_MULTIPLIER = 1.5m;
        private const int OVERTIME_THRESHOLD = 8;
        private const decimal DISCOUNT_RATE = 0.20m;

        // 1. default constructor
        public ParkingTransaction()
        {
            PlateNumber = "N/A";
            VehicleType = "Car";
            HoursParked = 0;
            ParkingSlot = "-";
            HasDiscount = false;
            DiscountType = "None";
            TimeIn = DateTime.Now;
        }

        // 2. parameterized constructor — basic registration
        public ParkingTransaction(string plateNumber, string vehicleType, int hoursParked, string slot)
        {
            PlateNumber = plateNumber;
            VehicleType = vehicleType;
            HoursParked = hoursParked;
            ParkingSlot = slot;
            HasDiscount = false;
            DiscountType = "None";
            TimeIn = DateTime.Now;
        }

        // 3. overloaded constructor — with discount
        public ParkingTransaction(string plateNumber, string vehicleType, int hoursParked,
                                  string slot, bool hasDiscount, string discountType)
            : this(plateNumber, vehicleType, hoursParked, slot)
        {
            HasDiscount = hasDiscount;
            DiscountType = discountType;
        }

        // function: returns hourly rate based on vehicle type
        public decimal GetHourlyRate()
        {
            switch (VehicleType)
            {
                case "Car": return 50m;
                case "Motorcycle": return 30m;
                case "Van": return 70m;
                default: return 0m;
            }
        }

        public decimal ComputeBaseFee()
        {
            int regularHours = Math.Min(HoursParked, OVERTIME_THRESHOLD);
            return regularHours * GetHourlyRate();
        }

        public decimal ComputeOvertimeFee()
        {
            if (HoursParked <= OVERTIME_THRESHOLD) return 0m;
            int overtimeHours = HoursParked - OVERTIME_THRESHOLD;
            return overtimeHours * GetHourlyRate() * OVERTIME_MULTIPLIER;
        }

        public decimal ComputeDiscount()
        {
            if (!HasDiscount) return 0m;
            decimal subtotal = ComputeBaseFee() + ComputeOvertimeFee() + SERVICE_CHARGE;
            return subtotal * DISCOUNT_RATE;
        }

        public decimal ComputeTotal()
        {
            decimal subtotal = ComputeBaseFee() + ComputeOvertimeFee() + SERVICE_CHARGE;
            return subtotal - ComputeDiscount();
        }

        public string GenerateReceipt()
        {
            string line = new string('=', 50);
            string thin = new string('-', 50);

            string r = line + "\r\n";
            r += "         SMART PARKING MANAGEMENT SYSTEM\r\n";
            r += "                OFFICIAL RECEIPT\r\n";
            r += line + "\r\n";
            r += $"Date / Time:     {TimeIn:yyyy-MM-dd  HH:mm:ss}\r\n";
            r += thin + "\r\n";
            r += "VEHICLE INFORMATION\r\n";
            r += $"  Plate Number:  {PlateNumber}\r\n";
            r += $"  Vehicle Type:  {VehicleType}\r\n";
            r += $"  Parking Slot:  {ParkingSlot}\r\n";   // <-- no :D3 anymore
            r += thin + "\r\n";
            r += "PARKING DETAILS\r\n";
            r += $"  Hours Parked:  {HoursParked} hour(s)\r\n";
            r += $"  Hourly Rate:   PHP {GetHourlyRate():F2}\r\n";
            r += thin + "\r\n";
            r += "FEE BREAKDOWN\r\n";
            r += $"  Base Fee:              PHP {ComputeBaseFee(),8:F2}\r\n";

            if (ComputeOvertimeFee() > 0)
            {
                int otHours = HoursParked - OVERTIME_THRESHOLD;
                r += $"  Overtime ({otHours}h @ 1.5x):    PHP {ComputeOvertimeFee(),8:F2}\r\n";
            }

            r += $"  Service Charge:        PHP {SERVICE_CHARGE,8:F2}\r\n";

            if (HasDiscount)
                r += $"  Discount ({DiscountType} 20%): -PHP {ComputeDiscount(),8:F2}\r\n";

            r += thin + "\r\n";
            r += $"  TOTAL AMOUNT DUE:      PHP {ComputeTotal(),8:F2}\r\n";
            r += line + "\r\n";
            r += "         Thank you for parking with us!\r\n";
            r += line + "\r\n";
            return r;
        }
    }
}