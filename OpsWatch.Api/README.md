# OpsWatch

Production monitoring dashboard API built with ASP.NET Core, EF Core, SQL Server, and Swagger.

## Tech Stack

- ASP.NET Core .NET 8
- Entity Framework Core
- SQL Server LocalDB
- Swagger / OpenAPI
- Visual Studio 2022

## Features

- Store application logs
- Retrieve latest logs
- Get log details by ID
- SQL Server persistence
- Swagger API documentation

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/ApplicationLogs | Returns latest application logs |
| GET | /api/ApplicationLogs/{id} | Returns a specific log by ID |
| POST | /api/ApplicationLogs | Creates a new application log |

## Sample Request

```json
{
  "applicationName": "OpsWatch.Api",
  "severity": "Error",
  "message": "Failed to process background job.",
  "exceptionDetails": "System.TimeoutException: SQL command timeout."
}


Project Goal

OpsWatch is designed as a lightweight production monitoring system for tracking application errors, failed jobs, and API health indicators in enterprise applications.