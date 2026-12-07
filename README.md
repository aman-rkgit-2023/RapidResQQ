# 🚨 RapidResQQ – Emergency Response Management System

RapidResQQ is an ASP.NET Core Web API-based Emergency Response Management System designed to manage emergency requests and coordinate emergency response teams efficiently.

The system focuses on smart crew assignment, emergency prioritization, crew availability, location-based distance calculation, and emergency request tracking.

## 🚀 Key Features

- **Emergency Management:** Create, update, manage and track emergency requests.
- **Multiple Emergency Types:** Medical Emergency and Fire Emergency.
- **Priority Management:** Handle emergency requests based on priority levels.
- **Smart Crew Assignment:** Assign suitable emergency crews based on availability, emergency type, priority and distance.
- **Crew Availability Management:** Update and manage crew availability.
- **Location-Based Assignment:** Calculate distance to support crew allocation.
- **Emergency Timeline:** Maintain a timeline of emergency request activities.
- **Cancellation Management:** Support emergency cancellation with cancellation reasons.
- **Pending Emergency Handling:** Manage emergency requests awaiting crew assignment.
- **Soft Delete:** Preserve records while supporting logical deletion.
- **Database Migrations:** Manage database schema changes using Entity Framework Core.

## 🛠️ Technologies Used

- C#
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Swagger / OpenAPI
- Visual Studio 2022
- Git & GitHub

## 🏗️ Project Structure

```text
RapidResQQ/
│
├── RapidResQ.API/
│   ├── Controllers/
│   ├── DTOs/
│   ├── Migrations/
│   ├── Models/
│   ├── Properties/
│   ├── Services/
│   ├── Program.cs
│   ├── RapidResQDbContext.cs
│   └── RapidResQ.API.csproj
│
├── RapidResQ.sln
└── .gitignore
```

## ⚙️ Installation & Setup

### 1. Clone the Repository

```bash
git clone https://github.com/aman-rkgit-2023/RapidResQQ.git
```

### 2. Navigate to the Project

```bash
cd RapidResQQ
```

### 3. Configure the Database

Configure your SQL Server connection string in your local development configuration.

Do not upload database passwords or sensitive credentials to GitHub.

### 4. Restore Dependencies

```bash
dotnet restore
```

### 5. Apply Database Migrations

```bash
dotnet ef database update
```

### 6. Run the Application

```bash
dotnet run --project RapidResQ.API
```

### 7. Open Swagger

```text
https://localhost:7144/swagger
```

## 🎯 Project Objective

The main objective of RapidResQQ is to simplify emergency response coordination through efficient request management, intelligent crew allocation, and systematic tracking of emergency activities.

## 👨‍💻 Developer

**Aman Kasaudhan**

GitHub: [aman-rkgit-2023](https://github.com/aman-rkgit-2023)

---

⭐ Feel free to explore the repository and its implementation.
