# Student Management REST API

A student management app that shows how a React frontend, an ASP.NET Core REST API and a SQLite database work together.

- **Backend:** C#, ASP.NET Core Web API (.NET 8), Entity Framework Core, SQLite, Swagger
- **Frontend:** React, TypeScript, Tailwind CSS (Vite)

## Requirements

- .NET 8 SDK
- Node.js 18 or later
- To create new migrations: `dotnet tool install --global dotnet-ef --version 8.*`

## Run the backend

```bash
cd backend/StudentApi
dotnet run --launch-profile http
```

The API listens on `http://localhost:5189`. Swagger UI opens at `/swagger`.
On startup the app applies the EF Core migrations. This creates `students.db` and seeds three students (Arun, Priya, Kumar) if the database is new.

Change the database file with `ConnectionStrings:Default` in `appsettings.json`. Change the allowed frontend origins with `Cors:AllowedOrigins`.

## Run the frontend

```bash
cd frontend
cp .env.example .env     # sets VITE_API_BASE_URL
npm install
npm run dev
```

Open `http://localhost:5173`. If the API runs on another address, change `VITE_API_BASE_URL` in `.env` and add the frontend origin to `Cors:AllowedOrigins`.

## API

| Method | URL | Success | Errors |
|---|---|---|---|
| GET | `/api/students` | 200 | |
| GET | `/api/students/{id}` | 200 | 404 |
| POST | `/api/students` | 201 | 400, 409 |
| PUT | `/api/students/{id}` | 204 | 400, 404, 409 |
| DELETE | `/api/students/{id}` | 204 | 404 |

Sample request body for POST and PUT (Swagger UI pre-fills it):

```json
{ "name": "Meena", "email": "meena@example.com", "course": "Go", "age": 24 }
```

Validation: name and course are required, email must be valid and unique (case-insensitive), age must be 16 to 100. Errors come back as JSON problem details.

## Project layout

```
backend/StudentApi/        Controllers, Models, DTOs, Data, Services, Middleware, Migrations
backend/StudentApi.Tests/  xUnit integration tests (each run uses a fresh temporary SQLite file)
frontend/                  React app; src/api.ts holds all HTTP calls
```

## Tests

```bash
cd backend
dotnet test
```

The tests cover: list, 404 for an unknown ID, create, invalid input (400), duplicate email (409), update, delete, and a 404 when fetching a deleted student.

## Migrations

```bash
cd backend/StudentApi
dotnet ef migrations add <Name>
```
