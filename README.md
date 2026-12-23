# ⛽ FuelFlow — Fuel & Station Management System (OOP & SQL Server CRUD)

![Language](https://img.shields.io/badge/Language-C%23-007ACC?style=flat-square)
![Framework](https://img.shields.io/badge/Framework-.NET%2010.0%20WinForms-512BD4?style=flat-square)
![Database](https://img.shields.io/badge/Database-Microsoft%20SQL%20Server-CC2927?style=flat-square)
![Design](https://img.shields.io/badge/Design-OOP%20Polymorphism%20%26%20Encapsulation-4C9A2A?style=flat-square)
![Features](https://img.shields.io/badge/Features-Complete%20CRUD%20Operations-E67E22?style=flat-square)

A robust, multi-role desktop **Fuel & Station Management System** built with **C# (.NET 10.0 Windows Forms)** and **Microsoft SQL Server (`ADO.NET` / `FuelManagementDB`)**. Designed strictly following Object-Oriented Programming (OOP) principles, **FuelFlow** manages gas stations, fuel inventories, tank refills, pumps, customer vehicles, fuel orders, multi-channel payments, and customer reviews with persistent relational database storage and full CRUD operations.

| Resource | Link |
| :--- | :--- |
| 📄 **Project Report (PDF)** | [FuelFlow Project Report.pdf](FuelFlow%20Project%20Report.pdf) \| [docs/Project_Report.pdf](docs/Project_Report.pdf) |
| 📐 **Database Schema (DDL)** | [schema.sql](schema.sql) |
| 🗄️ **Full SQL Script (Schema + Seed)** | [FuelManagementDB.sql](FuelManagementDB.sql) \| [Database/FuelManagementDB.sql](Database/FuelManagementDB.sql) |

---

## 1. Role-Based Features & CRUD Operations

| Role | Portal | Create | Read | Update | Delete / Action |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **System Admin** | `SuperAdminDashboardForm` | Add Gas Stations, Station Admins, Global Fuel Types | System Overview KPIs, Low-Stock Alerts, All Orders, Stations, Admins & Customers, Fuel Catalog | Edit Station details, Update Admin info, Update Fuel Type base prices | Delete Stations, Delete Fuel Types, Activate/Deactivate Station Admins, Drilldown pages |
| **Station Admin** | `AdminDashboardForm` | Add Fuel Tanks, Refill Tanks (with supplier & cost), Direct Walk-In POS Fuel Sale | Station Overview KPIs, Tank Stock & Pricing, Orders & Sales, Pumps, Refill History, Customer Reviews | Update Tank selling price & alert levels, Update Pump Count, Cycle Pump Status (`Active` / `Maintenance` / `Offline`), Complete/Cancel Orders | Delete Fuel Tanks, Drilldown to Active/Pending Pumps |
| **Customer** | `CustomerDashboardForm` | Register Vehicles, Place Fuel Orders, Submit Order Reviews & Star Ratings | Live Station Fuel Prices & Availability, My Orders & Receipts, My Registered Vehicles | Order Again (update quantity, payment method & notes), Reset Password (`ForgotPasswordForm`) | Remove Registered Vehicles, Cancel Pending Orders, Pay via Cash / Card (`CardPaymentDialog`) / Mobile Banking (`MobilePaymentDialog`) |

---

## 2. Diagrams (ER, Schema & UI Navigation)

### Entity-Relationship Diagram
![ER Diagram](docs/diagrams/er-diagram.png)

### Database Schema Diagram
![Database Schema Diagram](docs/diagrams/database-schema-diagram.png)

### UI Navigation Architecture
![UI Navigation Diagram](docs/diagrams/ui-navigation-diagram.png)

---

## 3. Application & Database Screenshots

> 🔒 *All personal details (names, emails, phone numbers) in the screenshots below are blurred for privacy.*

### Authentication & Database
| Login Page | Database Tables (`dbo.Users` & `dbo.Stations`) |
| :---: | :---: |
| ![Login Page](docs/screenshots/login-page.png) | ![DB Tables](docs/screenshots/db-tables-users-stations.png) |

### System Admin Portal
| System Overview | Gas Stations Management | Global Fuel Catalog |
| :---: | :---: | :---: |
| ![System Overview](docs/screenshots/system-admin-overview.png) | ![Gas Stations](docs/screenshots/system-admin-gas-stations.png) | ![Fuel Catalog](docs/screenshots/system-admin-fuel-catalog.png) |

### Station Admin Portal
| Station Overview | Fuel Tanks & Stock | Orders & Sales | Fuel Pumps | Refill History |
| :---: | :---: | :---: | :---: | :---: |
| ![Station Overview](docs/screenshots/station-admin-overview.png) | ![Tanks & Stock](docs/screenshots/station-admin-tanks-stock.png) | ![Orders & Sales](docs/screenshots/station-admin-orders-sales.png) | ![Fuel Pumps](docs/screenshots/station-admin-fuel-pumps.png) | ![Refill History](docs/screenshots/station-admin-refill-history.png) |

### Customer Portal
| Live Fuel Prices | Order Fuel | My Orders & Receipts | My Vehicles | Order Again Dialog |
| :---: | :---: | :---: | :---: | :---: |
| ![Live Fuel Prices](docs/screenshots/customer-live-fuel-prices.png) | ![Order Fuel](docs/screenshots/customer-order-fuel.png) | ![My Orders & Receipts](docs/screenshots/customer-my-orders.png) | ![My Vehicles](docs/screenshots/customer-my-vehicles.png) | ![Order Again](docs/screenshots/customer-order-again-dialog.png) |

---

## 4. Setup & How to Run

### Prerequisites
- **Windows 10/11** with **.NET 10.0 SDK** (or Visual Studio 2022)
- **Microsoft SQL Server** (e.g., `.\SQLEXPRESS`, `.\MSSQL`, or LocalDB)

### Step 1: Initialize the Database
1. Open **SQL Server Management Studio (SSMS)** or `sqlcmd`.
2. Run [FuelManagementDB.sql](FuelManagementDB.sql) (or [Database/FuelManagementDB.sql](Database/FuelManagementDB.sql)) to create `FuelManagementDB`, all 8 tables, and seed data.
3. Verify `dbconfig.json` matches your SQL Server instance:
   ```json
   {
     "ConnectionString": "Server=.\\MSSQL;Database=FuelManagementDB;Integrated Security=True;TrustServerCertificate=True;"
   }
   ```

### Step 2: Build & Launch
```powershell
dotnet build FuelManagementSystem.csproj
dotnet run --project FuelManagementSystem.csproj
```
Or double-click **`Run_FuelFlow.bat`** / open **`FuelManagementSystem.sln`** in Visual Studio 2022.

---

## 5. System Architecture

FuelFlow follows a clean **4-layer desktop architecture** separating presentation, business logic, data access, and domain models:

```text
+-------------------------------------------------------------------+
|                     Presentation Layer (Forms/)                   |
|  LoginForm, RegisterForm, ForgotPasswordForm, CardPaymentDialog,  |
|  MobilePaymentDialog, DrilldownPageForm,                          |
|  SuperAdminDashboardForm, AdminDashboardForm, CustomerDashboardForm
+-------------------------------------------------------------------+
                                  |
                                  v
+-------------------------------------------------------------------+
|                    Business & Services (Services/)                |
|  AuthService, FuelService, OrderService, StationService,          |
|  VehicleService, ReviewService, Utilities/Theme.cs                |
+-------------------------------------------------------------------+
                                  |
                                  v
+-------------------------------------------------------------------+
|                      Data Access Layer (Data/)                    |
|  DatabaseHelper (ADO.NET SqlConnection, parameterized queries,    |
|  transaction management via dbconfig.json)                        |
+-------------------------------------------------------------------+
                                  |
                                  v
+-------------------------------------------------------------------+
|                  SQL Server Database (Database/)                  |
|  FuelManagementDB (Users, Stations, FuelTypes,                    |
|  StationFuelInventory, TankRefills, Vehicles, FuelOrders,         |
|  OrderReviews)                                                    |
+-------------------------------------------------------------------+
```

### Project Structure

```text
FuelManagementSystem/
├── Database/
│   └── FuelManagementDB.sql          # Full SQL Server schema & seed script
├── Data/                             # ADO.NET database connection & helpers
├── Diagrams/                         # Editable .drawio & exported diagram PNGs
├── Forms/                            # WinForms UI (.cs, .Designer.cs, .resx)
├── Models/                           # Entity & DTO classes
├── Services/                         # Role-based business & auth services
├── Utilities/                        # Theme, colors, grid & button styling
├── docs/
│   ├── diagrams/                     # ER, Schema & UI Navigation diagrams
│   ├── screenshots/                  # HD blurred screenshots of all portals
│   └── Project_Report.pdf            # Official PDF project report
├── FuelFlow Project Report.pdf       # PDF report at repository root
├── FuelManagementDB.sql              # SQL script copy at repository root
├── schema.sql                        # Pure DDL schema at repository root
├── dbconfig.json                     # SQL Server connection configuration
├── FuelManagementSystem.sln          # Visual Studio solution
├── FuelManagementSystem.csproj       # .NET 10.0 Windows Forms project
└── Run_FuelFlow.bat                  # Quick launch script
```

---

## 6. Team Members & Contribution Breakdown

All **9 application forms** and supporting system modules are divided evenly across the 3 team members (**3 forms per member**):

| Member Name | Student ID | Assigned Station & Admin | Contribution | Assigned Forms (3 Each) | Supporting Modules |
| :--- | :--- | :--- | :---: | :--- | :--- |
| **Abdullah Miaji Tanvir** | `22-48329-3` | **Padma Highway Fuel Station** (`STN-DHK-01`, Dhaka) — `admin1` | **33.4%** | 1. `SuperAdminDashboardForm`<br>2. `DrilldownPageForm`<br>3. `LoginForm` | `schema.sql`, `Database/FuelManagementDB.sql`, `Data/` layer, `Services/AuthService.cs`, System Architecture & Diagrams |
| **Torsa Tabassum Ethila** | `22-48324-3` | **Jamuna City Energy Hub** (`STN-CTG-02`, Chattogram) — `admin2` | **33.3%** | 1. `AdminDashboardForm`<br>2. `RegisterForm`<br>3. `ForgotPasswordForm` | Station Inventory, Tank Refill, Walk-in POS Sales, Fuel Pumps, Refill History, Reviews, `Utilities/Theme.cs` |
| **Shahariyer Hosen** | `23-53519-3` | **Meghna Green Fuel Point** (`STN-SYL-03`, Sylhet) — `admin3` | **33.3%** | 1. `CustomerDashboardForm`<br>2. `CardPaymentDialog`<br>3. `MobilePaymentDialog` | Live Fuel Prices, Order Fuel, My Orders & Digital Receipts, My Vehicles, Multi-Channel Payment & Review workflows |
| **Total** | — | **3 Stations / 3 Station Admins** | **100.0%** | **9 Forms (3 + 3 + 3)** | Complete End-to-End Fuel Management System |
