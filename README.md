# Healthcare Appointment Booking System

A basic but professional **ASP.NET MVC** web application for managing patients, doctors, departments, and healthcare appointments.

## Tech Stack

- C#
- ASP.NET MVC
- SQL Server
- Entity Framework
- LINQ
- Razor Views
- HTML
- CSS
- Git/GitHub

## Features

- Patient registration and management
- Doctor management
- Department management
- Appointment booking
- Appointment cancellation
- Appointment search/filter by date
- Duplicate appointment prevention for same doctor/date/time
- Form validation
- CRUD operations
- MVC architecture

## Run Locally

```bash
git clone https://github.com/your-username/healthcare-appointment-booking-system.git
cd healthcare-appointment-booking-system
dotnet restore
dotnet ef database update
dotnet run
```

Open:

```text
https://localhost:5001
```

## Update Connection String

Edit `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=HealthcareAppointmentDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

## Application Pages

| Page | Description |
|---|---|
| `/Patients` | Manage patients |
| `/Doctors` | Manage doctors |
| `/Departments` | Manage departments |
| `/Appointments` | Manage appointments |
| `/Appointments/Create` | Book appointment |

## Resume Description

Developed a Healthcare Appointment Booking System using ASP.NET MVC, C#, SQL Server, Entity Framework, LINQ, HTML, and CSS. Implemented patient registration, doctor management, department management, appointment booking, appointment cancellation, date filtering, duplicate appointment validation, form validation, and CRUD operations.
