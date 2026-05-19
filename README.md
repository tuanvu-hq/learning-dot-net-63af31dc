# learning-dot-net-63af31dc

A simple project for learning how to implement web applications properly using modern .NET. This project covers essential backend architectures, MVC patterns, and database integrations backed by MS SQL Server running in Docker.

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

## Setup & Running

1. **Start the Infrastructure:** Ensure Docker Desktop is running, then spin up the containerized database layer.

```bash
docker compose up -d
```

2. **Run the Application:** Execute the main project directly using the .NET CLI.

```bash
dotnet run --project Project.Main.csproj
```

## Key Concept Tracking (What I Learned)

| Core Focus Area                 | Core Framework Concepts / Technical Implementations                                |
| :------------------------------ | :--------------------------------------------------------------------------------- |
| **Architecture & Fundamentals** | Dependency Injection (DI), Middleware, Environment & Configuration, Error Handling |
| **Routing & Request Lifecycle** | Controllers, Routing, Model Binding & Validation, Filters                          |
| **User Interface**              | Views, Tag Helpers                                                                 |
| **Data & Persistence**          | Entity Framework                                                                   |
| **Testing & Quality Assurance** | Unit Testing (xUnit), Mock Testing, Logging                                        |
