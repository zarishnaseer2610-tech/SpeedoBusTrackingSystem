# Speedo Bus Live Tracking & Update System

## Project Overview
Speedo Bus is a web-based bus management and information system designed to help manage bus operations and provide passengers with relevant bus information.

The system provides an interface for operational managers to manage bus records, update bus statuses, and view fleet reports.

## Objectives
- Simplify bus fleet management.
- Maintain bus information in a centralized database.
- Allow operational managers to manage bus records.
- Provide passengers with bus information through search functionality.
- Improve the organization of bus operational information.

## Technologies Used
- **Frontend:** HTML, CSS, JavaScript, Razor Views
- **Backend:** C#, ASP.NET Core MVC
- **Database:** MySQL
- **ORM:** Entity Framework Core
- **Development Environment:** Visual Studio
- **Database Management:** MySQL Workbench

## Main Modules

### 1. Passenger Module
- Search for available buses.
- View relevant bus information.
- Access passenger-facing screens.

### 2. Staff Module
- Staff sign-in interface.
- Login validation.
- Account lock after repeated incorrect login attempts.
- Session expiry functionality.

### 3. Operational Manager Module
- View fleet overview.
- Manage bus records.
- Add new buses.
- Edit existing bus information.
- Delete bus records.
- Manually update bus statuses.
- View status reports.

## Database
The project uses MySQL with Entity Framework Core.

**Database Name:** `speedobus_db`

**Main Table:** `Buses`

The Buses table contains:
- Id
- BusNumber
- Route
- DriverName
- Capacity
- Status

## Project Scope
The primary CRUD implementation focuses on the Bus Management module.

Bus status updates are performed manually by the operational manager and stored in the database. This project does not implement GPS-based tracking or automatic location tracking.

## Installation and Setup

1. Clone or download this repository.
2. Open the solution in Visual Studio.
3. Configure the MySQL connection string in `appsettings.json`.
4. Ensure MySQL Server is running.
5. Apply database migrations using the Package Manager Console:

   ```powershell
   Update-Database
   ```

6. Build and run the project using Visual Studio.

## Important Note
Do not commit real database passwords or other sensitive credentials to GitHub. Configure your own local database connection before running the project.

## Author
Developed as an academic project.
