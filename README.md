# KP Insurance – Technical Assessment

## Overview

This solution implements a .NET 8 Web API and MVC Web application for managing:

- Users
- Groups
- Permissions
- Vehicles
- Policies

The project demonstrates:
- Entity Framework Core (Code First)
- Many-to-many relationships
- RESTful API design
- MVC UI consuming API
- Unit testing with xUnit and EF Core InMemory

---

## Technology Stack

- .NET 8
- ASP.NET Core Web API
- ASP.NET Core MVC
- Entity Framework Core (Code First)
- SQLite
- xUnit

---

## Solution Structure

kp_test_sys.sln

- kp_test_sys.Api      → REST API
- kp_test_sys.Web      → MVC Web UI
- kp_test_sys.Tests    → Unit Tests

---

## How To Run The Application

### 1. Clone the repository

```
git clone <https://github.com/garethrjswemmer/kp-insurance-technical-assessment.git>
cd kp_test_sys
```

### 2. Run the API

```
cd kp_test_sys.Api
dotnet run
```

API runs on:
http://localhost:5109

Swagger:
http://localhost:5109/swagger

### 3. Run the Web App (in a separate terminal)

```
cd kp_test_sys.Web
dotnet run
```

Web runs on:
http://localhost:5229

---

## Run Unit Tests

```
cd kp_test_sys.Tests
dotnet test
```

---

## Notes

- The database is created automatically using EF Core Code First.
- Policies can be created, edited, and deleted.
- Users and Vehicles are retained even if policies are deleted (insurance retention logic).
- The UI consumes the API for all data operations.