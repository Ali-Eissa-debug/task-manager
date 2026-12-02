# Task Manager API

A simple REST API for managing tasks, built with ASP.NET Core, Entity Framework Core (SQLite) and JWT authentication.

## Features

- Create, read, update and delete tasks
- Data saved in a SQLite database
- User registration and login with JWT tokens

## Endpoints

| Method | Route | Description |
|--------|-------|-------------|
| GET | /api/tasks | Get all tasks |
| GET | /api/tasks/{id} | Get one task |
| POST | /api/tasks | Create a task |
| PUT | /api/tasks/{id} | Update a task |
| DELETE | /api/tasks/{id} | Delete a task |

## Authentication

The tasks endpoints are protected with JWT.

| Method | Route | Description |
|--------|-------|-------------|
| POST | /api/auth/register | Create a user |
| POST | /api/auth/login | Get a JWT token |

Send the token with each tasks request:

```
Authorization: Bearer <token>
```

## Run locally

```
dotnet run --project TaskManagerApi
```

Then open http://localhost:5267/api/tasks

## Tech

C#, ASP.NET Core Web API, Entity Framework Core, SQLite, JWT

## Author

Ali Eissa