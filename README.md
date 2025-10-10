# DevConnect

A full-featured **collaboration backend API** (inspired by Trello/Jira) built with **ASP.NET Core 8, C#, EF Core, and SQL Server**.  
Designed as a learning project to explore **modern .NET practices**, including authentication, real-time communication, caching, background jobs, Docker, and CI/CD.

---

## Features

- **User Authentication & Roles**
  - JWT-based authentication
  - Role-based access control (Admin, Project Manager, Member, Guest)

- **Project & Board Management**
  - Create projects, boards, task lists (columns), and tasks
  - Assign users to projects with different permissions

- **Task Management**
  - CRUD operations on tasks
  - Multiple assignees per task
  - Due dates and status tracking
  - Comment system with threaded discussions

- **Collaboration Features**
  - Real-time updates with SignalR (task moved, comment added)
  - Activity log for project events
  - Notifications and reminders for due/overdue tasks

- **Performance & Background Processing**
  - In-memory caching for frequent queries
  - Background jobs for overdue reminders and scheduled notifications

- **Observability**
  - Centralized logging with Serilog
  - Health checks & metrics endpoints

- **Deployment**
  - Dockerized API + SQL Server + (optional) Redis
  - Ready for CI/CD pipelines (GitHub Actions/Azure DevOps)

---

## Tech Stack

- **Backend**: ASP.NET Core 8 (C#)
- **Database**: SQL Server (EF Core ORM, Code-First Migrations)
- **Authentication**: JWT, role-based authorization
- **Real-Time**: SignalR
- **Caching**: In-Memory, Redis (optional)
- **Background Jobs**: Hosted Services
- **Logging**: Serilog
- **Testing**: xUnit, Moq
- **Deployment**: Docker, Docker Compose

---

## Project Roadmap

1. Setup API, Docker, EF Core with SQL Server
2. Implement JWT Authentication & Role-based Authorization
3. Build Core Entities: Project, Board, TaskList, Task
4. Add Collaboration Features: Comments, Activity Log
5. Enable Real-Time updates via SignalR
6. Add Performance Layer: Caching & Background Jobs
7. Write Unit & Integration Tests
8. Setup CI/CD pipeline & deploy containers

---

## Getting Started

### Prerequisites
- .NET 8 SDK
- Docker Desktop
- SQL Server (or run via Docker Compose)

### Run Locally
```bash
# Clone repository
git clone https://github.com/GathaiKE/DevConnect.git
cd DevConnect

# Run Docker containers
docker-compose up -d

# Apply EF Core migrations
dotnet ef database update

# Run API
dotnet run
