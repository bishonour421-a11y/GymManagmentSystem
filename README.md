<div align="center">

# 🏋️ Gym Management System

**A web app for running a gym: members, trainers, membership plans, class sessions and bookings.**

Built with **ASP.NET Core MVC** using a **3-Tier Architecture**.

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![EF Core](https://img.shields.io/badge/Entity_Framework-Core-6DB33F)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![SignalR](https://img.shields.io/badge/SignalR-real--time-0078D4)
![Hosting](https://img.shields.io/badge/hosted%20on-MonsterASP.NET-2E7D32)

### 🌐 [Live demo → bishoy-gym.runasp.net](https://bishoy-gym.runasp.net)

**Demo login:** `Admin@gym.demo` / `Demo@12345`

*This is a shared `Admin` account with limited access: it can use trainers, sessions, memberships and bookings, but member management is reserved for `SuperAdmin`. Please don't enter real data.*

</div>

---

## ✨ Features

| Area | What it does |
|---|---|
| 👥 **Members** | Add, edit and delete members with a profile photo, address and health record (height, weight, blood type). |
| 🥊 **Trainers** | Manage trainers and their specialties. |
| 📋 **Plans** | Membership plans with duration and price, switchable between active and inactive. |
| 💳 **Memberships** | Subscribe a member to a plan; the end date is calculated from the plan duration. |
| 📅 **Sessions** | Schedule training sessions by category, trainer, time and capacity. |
| ✅ **Bookings** | Book and cancel upcoming sessions, and mark attendance during ongoing ones. |
| 📊 **Live dashboard** | Members, active members, trainers and session counts, updated in real time with SignalR. |
| 🔐 **Login and roles** | ASP.NET Core Identity with `SuperAdmin` and `Admin`. Member management is limited to `SuperAdmin`. |
| 📝 **Logging** | Serilog writes to the console and to daily files, with info and errors kept separately. |

## 📐 Business Rules

**Members and trainers**
- Email and phone must be unique among members, and among trainers.
- Phone numbers must be valid Egyptian mobile numbers.
- A trainer with upcoming or ongoing sessions can't be deleted.
- Member photos must be `.png`, `.jpg` or `.jpeg`, up to 5 MB, and are stored under a unique name.

**Sessions**
- A session must start in the future and end after it starts.
- Capacity is between 1 and 25.
- When a session is created, the trainer's specialty must match its category.
- Ongoing and completed sessions can't be edited.

**Plans**
- A plan with active memberships can't be edited.

**Memberships**
- A membership needs an existing member and an existing, **active** plan.
- A member can't have more than one active membership at a time.
- The end date is calculated from the plan duration. Status (Active or Expired) is computed from the dates and never stored.
- Only an active membership can be cancelled.

**Bookings**
- Only **future** sessions can be booked. A session that has started or finished can't be booked.
- The member must have an active membership.
- A booking is rejected if the session is full.
- A member can't book the same session twice.
- New bookings start with attendance set to `false`.
- A booking can only be cancelled before the session starts.

## 🏗️ Architecture

The project follows a **3-Tier Architecture**, split into three layers:

```
GymManagmentSystem.DAL   → Data Access Layer
                           Entities, DbContext, Fluent API configurations,
                           Migrations, Generic Repository, Unit of Work, Data Seeding

GymManagmentSystem.BLL   → Business Logic Layer
                           Services, ViewModels, AutoMapper Profiles,
                           FluentValidation Validators, Result pattern

GymManagmentSystem.MVC   → Presentation Layer
                           Controllers, Razor Views, SignalR Hub, Program setup
```

Patterns used: **Repository**, **Unit of Work**, **Result pattern** for returning success or failure from services, and **Dependency Injection** with services registered by reflection.

## 🧰 Tech Stack

| Area | Technology |
|---|---|
| Framework | ASP.NET Core MVC, .NET 9 |
| Database | SQL Server, Entity Framework Core 9 (Code First, Migrations) |
| Authentication | ASP.NET Core Identity |
| Mapping | AutoMapper |
| Validation | FluentValidation (server and client side) |
| Real-time | SignalR |
| Logging | Serilog |
| Dependency Injection | Built-in DI, registration by reflection |
| Hosting | MonsterASP.NET |
| Front end | Razor Views, Bootstrap, jQuery |

## 🚀 Getting Started

**Requirements:** .NET 9 SDK and SQL Server (LocalDB or full). Visual Studio 2022 or later is optional.

1. Clone the repository:
   ```bash
   git clone https://github.com/bishonour421-a11y/GymManagmentSystem.git
   ```
2. Check `DefaultConnection` in `appsettings.Development.json`.
3. Right-click the MVC project, choose **Manage User Secrets** and add a password for the seeded accounts:
   ```json
   {
     "SeedAdminPassword": "YourStrongPassword",
     "DemoPassword": "AnotherStrongPassword"
   }
   ```
   `DemoPassword` is optional and sets a separate password for the `Admin` account. Each password needs at least 6 characters with an uppercase letter, a lowercase letter, a digit and a symbol.
4. Run the project. On startup it applies the migrations and seeds the membership plans, the two roles and one user for each.

The seeded accounts are in `GymManagmentSystem.DAL/Data/DataSeed/IdentityDataSeeding.cs`.

## ☁️ Deployment

The app can be published to [MonsterASP.NET](https://www.monsterasp.net/) with Web Deploy. Put the hosted connection string, `SeedAdminPassword` and `DemoPassword` in `appsettings.Production.json`, which is excluded from Git.

## 📁 Project Structure

```
GymManagmentSystem.MVC/
├── Controllers/   One controller per module
├── Views/         Razor views and shared layout
├── Hubs/          SignalR analytics hub
├── Extentions/    Migrations, seeding and logging setup
└── wwwroot/       Static files and seed data
```

## 👨‍💻 Author

**Bishoy Nour Sobhy**

[![LinkedIn](https://img.shields.io/badge/LinkedIn-Connect-0A66C2?logo=linkedin&logoColor=white)](https://www.linkedin.com/in/bishoy-nour-sobhy)
