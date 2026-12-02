# Task Manager API

A simple REST API for managing tasks, built with ASP.NET Core and Entity Framework Core (SQLite).

## Features

- Create, read, update and delete tasks
- Data saved in a SQLite database

## Endpoints

| Method | Route | Description |
|--------|-------|-------------|
| GET | /api/tasks | Get all tasks |
| GET | /api/tasks/{id} | Get one task |
| POST | /api/tasks | Create a task |
| PUT | /api/tasks/{id} | Update a task |
| DELETE | /api/tasks/{id} | Delete a task |

## Run locally

```
dotnet run --project TaskManagerApi
```

Then open http://localhost:5267/api/tasks

## Tech

C#, ASP.NET Core Web API, Entity Framework Core, SQLite

## Author

Ali Eissa