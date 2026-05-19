# Smart Parking Management System

A Windows Forms application built in C# (.NET) that simulates an automated parking system for malls, hospitals, and similar facilities. The system handles vehicle registration, automatic fee computation, real-time slot monitoring, and receipt generation.

Course: ICTN05C – Integrative Programming and Technologies Final Laboratory Activity #1

## Features

### Part 1 — Core System
- Register vehicles entering the parking area (plate number, vehicle type, hours parked)
- Interactive parking grid (35 slots: A1–G5) for slot assignment
- Parking fee computation based on vehicle type and hours
- Fixed service charge applied per transaction
- Transaction summary display

### Part 2 — Enhanced Features
- Overtime fee (1.5x rate) for vehicles parked over 8 hours
- Senior citizen / employee discount (20% off subtotal)
- Real-time parking slot monitoring (Available / Selected / Occupied)
- Click-to-release functionality for occupied slots
- Formatted official receipt generation

## Parking Rates

| Vehicle Type | Rate per Hour |
| ------------ | ------------- |
| Motorcycle   | ₱30           |
| Car          | ₱50           |
| Van          | ₱70           |

- **Service Charge:** ₱20 (fixed)
- **Overtime Multiplier:** 1.5x (after 8 hours)
- **Discount:** 20% off subtotal (Senior Citizen / Employee)

## OOP Concepts Applied

The project demonstrates the four required object-oriented programming concepts:

- **Class** — `ParkingTransaction` serves as the blueprint for every parking record, grouping data (plate, vehicle type, hours, slot) with related behavior (fee computation, receipt generation).
- **Object** — Each registered vehicle becomes its own `ParkingTransaction` instance, holding its own independent state.
- **Constructors** — Three constructors are provided (default, parameterized, and overloaded with discount support) using constructor chaining to avoid duplicated code.
- **Functions** — Fee computation is split into small, single-purpose methods (`GetHourlyRate`, `ComputeBaseFee`, `ComputeOvertimeFee`, `ComputeDiscount`, `ComputeTotal`) for readability and maintainability.

## Project Structure
```
SmartParkingManagementSystem/
├── Program.cs                  # Application entry point
├── Form1.cs                    # Main form logic and event handlers
├── Form1.Designer.cs           # UI layout (generated/designer code)
├── ParkingTransaction.cs       # OOP class for parking records
├── .gitignore
└── README.md
```

## Tech Stack

- **Language:** C#
- **Framework:** .NET / Windows Forms
- **IDE:** Visual Studio 2022

## How to Run

1. Clone the repository:
git clone https://github.com/gerardWilliamC/SmartParkingManagementSystem.git
2. Open the `.sln` file in Visual Studio 2022.
3. Press **F5** (or click **Start**) to build and run the application.

## How to Use

1. **Select a parking slot** by clicking any green button (A1–G5). The selected slot turns gold.
2. **Enter the plate number**, choose the vehicle type, and set the hours parked.
3. (Optional) Check **Apply Discount** and choose Senior Citizen or Employee.
4. Click **Register Vehicle** — the slot turns red to indicate it's occupied.
5. Click **Generate Receipt** to view the full formatted receipt.
6. To release an occupied slot, click it and confirm in the dialog.

## License

For academic use — ICTN05C, Lyceum of the Philippines University – Cavite.
