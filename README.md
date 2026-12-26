# KhabarBari — Food Delivery Management System

**Course:** CSC2210 — Object Oriented Programming 2 (Fall 2026–2027, Section P)  
**Institution:** American International University–Bangladesh (AIUB), Dept. of Computer Science  
**Supervisor:** Dr. Md. Iftekharul Mobin  
**Tech Stack:** C# (.NET Framework 4.8) Windows Forms, Embedded SQLite (`winsqlite3.dll`) / Microsoft SQL Server  

## Repository Contents

| File | Description |
| :--- | :--- |
| **[KhabarBari.sln](KhabarBari.sln)** | Visual Studio solution file (requires the `KhabarBari/` project folder alongside it to build and run) |
| **[Member1_Fardeen_Gaffar_25-63190-3.md](Member1_Fardeen_Gaffar_25-63190-3.md)** | Individual contribution & source code — **Fardeen Gaffar** (`25-63190-3`) |
| **[Member2_Nur_Sobahani_Badhon_25-63192-3.md](Member2_Nur_Sobahani_Badhon_25-63192-3.md)** | Individual contribution & source code — **Nur Sobahani Badhon** (`25-63192-3`) |
| **[Member3_Fatema_Rahman_Anha_25-63194-3.md](Member3_Fatema_Rahman_Anha_25-63194-3.md)** | Individual contribution & source code — **Fatema Rahman Anha** (`25-63194-3`) |
| **[Member4_Hure_Zannat_25-63195-3.md](Member4_Hure_Zannat_25-63195-3.md)** | Individual contribution & source code — **Hure Zannat** (`25-63195-3`) |
| **[QUICK_START_BN.txt](QUICK_START_BN.txt)** | Quick start guide (Bangla) |
| **[START_HERE_BN.txt](START_HERE_BN.txt)** | Setup & project entry guide (Bangla) |
| **[README.txt](README.txt)** | Plain-text project readme |

> **Note:** To run the solution directly in Visual Studio, upload the `KhabarBari/` project folder (excluding `bin/` and `obj/`) alongside `KhabarBari.sln`, along with `KhabarBari_OOP2_Final_Report.docx` if you want the report hosted here.

## Group Members & Individual Work Breakdown (25% Equal Share)

| Sl | Name | Student ID | Primary Responsibilities | Source Files |
| :-: | :--- | :---: | :--- | :--- |
| 1 | **FARDEEN GAFFAR** | `25-63190-3` | Group leader; database engine & schemas, sign-in, registration, runtime theming, core navigation & automated testing | `Program.cs`, `App.cs`, `Database.cs`, `Store.Member01.Leader.cs`, `SQLite.sql`, `SQLServer.sql`, `App.config`, `Theme.cs`, `Theme.ini`, `Forms/LoginForm.cs`, `Forms/RegisterForm.cs`, `Tests/Workflow.cs`, `Tests/AdminWorkflow.cs` |
| 2 | **NUR SOBAHANI BADHON** | `25-63192-3` | Customer workspace: Dhaka restaurant browsing, menu selection, multi-restaurant split checkout, order history & billing | `Store.Member02.Customer.cs`, `Forms/BrowseForm.cs`, `Forms/MenuForm.cs`, `Forms/CartForm.cs`, `Forms/MyOrdersForm.cs`, `Billing.cs`, `DhakaAreas.cs` |
| 3 | **FATEMA RAHMAN ANHA** | `25-63194-3` | Kitchen preparation queue, menu controls, admin overview, restaurant/rider management, account security & archive restoration | `Store.Member03.Restaurant.cs`, `Forms/KitchenForm.cs`, `Forms/MenuManagerForm.cs`, `Forms/OverviewForm.cs`, `Forms/RestaurantsForm.cs`, `Forms/EditMenuForm.cs`, `Forms/RidersForm.cs`, `Forms/AccountForm.cs`, `Forms/ArchiveForm.cs` |
| 4 | **HURE ZANNAT** | `25-63195-3` | Rider order acceptance, pickup & delivery workflow, live location updates & customer real-time tracking | `Store.Member04.Delivery.cs`, `Forms/AvailableForm.cs`, `Forms/DeliveryForm.cs`, `Forms/TrackingForm.cs` |

## Screenshots

### Sign In
![Sign In](docs/screenshots/Screenshot%201.png)

### Customer Workspace
**Browse Restaurants**
![Browse Restaurants](docs/screenshots/Screenshot%203.jpg)

**Cart & Checkout**
![Cart & Checkout](docs/screenshots/Screenshot%205.png)

**Track Order**
![Track Order](docs/screenshots/Screenshot%207.png)

### Restaurant Workspace
**Manage Menu**
![Manage Menu](docs/screenshots/Screenshot%209.png)

### Rider Workspace
**My Deliveries**
![My Deliveries](docs/screenshots/Screenshot%2011.png)

### Admin Workspace
**Restaurants Management**
![Restaurants Management](docs/screenshots/Screenshot%2013.png)

**Riders Management**
![Riders Management](docs/screenshots/Screenshot%2015.png)

**Accounts Management**
![Accounts Management](docs/screenshots/Screenshot%2016.png)
```[cite: 22, 23, 24, 25, 26, 27, 28, 29, 30, 31]

Once you upload these 9 image files into `docs/screenshots/` on GitHub and replace the contents of `README.md` with the code above, every image will display automatically on the repository homepage.
