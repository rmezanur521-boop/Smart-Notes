# 📝 Smart Notes — Task Manager

A lightweight task management web application built with ASP.NET Core MVC following Clean Architecture principles.

---

## 🚀 Features

- ✅ Create, Update, Delete Tasks
- 🎯 Priority Levels — Low, Medium, High
- 📅 Due Date with Overdue Detection
- ☑️ Complete / Incomplete Toggle
- ⚡ AJAX — No page reload on any action
- 🌙 Light & Dark Mode UI

---

## 🏛️ Architecture
Clean Architecture + Repository Pattern + MVC
├── SmartNotes.Core   → Entities, Interfaces, Services
├── SmartNotes.Infra  → EF Core, SQL Server, Repositories
└── SmartNotes.Web    → Controllers, Views, AJAX

---

## 🛠️ Tech Stack

| Layer | Technology |
|-------|-----------|
| Backend | ASP.NET Core MVC (.NET 8) |
| Database | SQL Server + EF Core 8 |
| Frontend | HTML, CSS, Vanilla JS |
| AJAX | Fetch API |
| ORM | Entity Framework Core |
| Pattern | Clean Architecture, Repository, DI |

---

## ⚙️ Getting Started

### Prerequisites
- .NET 8 SDK
- SQL Server
- Visual Studio 2022 or VS Code

### Run Locally

1. Clone the repository
```bash
   git clone https://github.com/your-username/SmartNotes.git
   cd SmartNotes
```

2. Update connection string in `appsettings.json`
```json
   "DefaultConnection": "Server=.;Database=SmartNotesDb;Trusted_Connection=True;TrustServerCertificate=True;"
```

3. Apply migrations
```bash
   dotnet ef migrations add InitialCreate --project SmartNotes.Infra --startup-project SmartNotes.Web
   dotnet ef database update --project SmartNotes.Infra --startup-project SmartNotes.Web
```

4. Run the project
```bash
   dotnet run --project SmartNotes.Web
```

5. Open browser
http://localhost:5000

---

## 📁 Project Structure
SmartNotes/
├── SmartNotes.Core/
│   ├── Entities/        → TaskItem.cs
│   ├── Enums/           → Priority.cs
│   ├── Interfaces/      → ITaskService, ITaskRepository
│   └── Services/        → TaskService.cs
├── SmartNotes.Infra/
│   ├── Data/            → AppDbContext.cs
│   ├── Migrations/      → EF Core Migrations
│   └── Repositories/    → TaskRepository.cs
└── SmartNotes.Web/
├── Controllers/     → TasksController.cs
├── Models/          → TaskViewModel.cs
├── Views/           → Index.cshtml
└── wwwroot/         → css, js

---

## 🔄 AJAX Flow
Browser (fetch API)
↓
TasksController → returns Json()
↓
JS updates DOM instantly
↓
No full page reload ✅

---

## 📄 License

MIT License — free to use and modify.

---

> Built with ❤️ using ASP.NET Core MVC and Clean Architecture

🏷️ GitHub Topics (Repository Tags)
aspnetcore  dotnet  mvc  sql-server  entity-framework  ajax  
clean-architecture  csharp  task-manager  repository-pattern
