# Speedo Bus Live Tracking & Update System

**[Figma Design](https://www.figma.com/proto/qkmJophLSU93zuyEM7pJSX/SRE-project?node-id=218-189&p=f&t=hbwl5kYZyZZ1fsKR-1&scaling=scale-down&content-scaling=fixed&page-id=0%3A1&starting-point-node-id=2%3A2&show-proto-sidebar=1)** · **[Jira Project](https://ayesha-ishrat.atlassian.net/jira/software/projects/SBSP/boards/3/backlog)** · **[Slack Workspace](https://sre-project-group.slack.com/archives/C0CU76VAW9L)** · **Live Project:** pending deployment

A web-based bus management and information system built with ASP.NET Core MVC and MySQL. Operational managers maintain bus records and publish bus statuses, and passengers check a bus by its number.

> **Note:** Bus statuses are updated manually. This project does not use GPS or automatic location tracking.

## Contents
- [Project Links](#project-links)
- [Objectives](#objectives)
- [Features and Modules](#features-and-modules)
- [Technologies Used](#technologies-used)
- [Project Structure](#project-structure)
- [Installation and Setup](#installation-and-setup)
- [Database Configuration](#database-configuration)
- [Running the Project](#running-the-project)
- [Deployment](#deployment)
- [Screenshots](#screenshots)

## Project Links

| Resource | Link |
|---|---|
| GitHub Repository | [SpeedoBusTrackingSystem](https://github.com/zarishnaseer2610-tech/SpeedoBusTrackingSystem) |
| Figma Design | [SRE project design](https://www.figma.com/design/qkmJophLSU93zuyEM7pJSX/SRE-project?node-id=0-1) |
| Jira Project | [SBSP backlog](https://ayesha-ishrat.atlassian.net/jira/software/projects/SBSP/boards/3/backlog) |
| Slack Workspace | [sre-project-group](https://sre-project-group.slack.com/archives/C0CU76VAW9L) |
| Live Project / Deployment | _Pending: not deployed yet_ |

Figma, Jira and Slack may require an invitation.

## Objectives
- Simplify bus fleet management.
- Maintain bus information in a centralized database.
- Allow operational managers to manage bus records.
- Provide passengers with bus information through search.
- Improve the organization of bus operational information.

## Features and Modules

### Passenger Module
- Search for a bus by bus number.
- View its current status and details.

### Staff Sign-in
- Login validation.
- Account lock for 15 minutes after 5 incorrect attempts.
- Session expiry after 15 minutes without a request to the server.

### Operational Manager Module
- View the fleet overview.
- Add, edit and delete bus records.
- Manually update bus statuses.
- View, filter and export status reports.

## Technologies Used

| Area | Technology |
|---|---|
| Frontend | HTML, CSS, JavaScript, Razor Views |
| Backend | C#, ASP.NET Core MVC (.NET 10) |
| Database | MySQL |
| ORM | Entity Framework Core (`MySql.EntityFrameworkCore`) |
| Tools | Visual Studio, MySQL Workbench |

## Project Structure

```text
SpeedoBusTrackingSystem/
├── Controllers/   Request handling
├── Data/          Database context
├── Migrations/    Database migrations
├── Models/        Bus model
├── Views/         Razor pages
├── wwwroot/       CSS, JavaScript and static files
└── Program.cs     Application setup
```

## Installation and Setup

**Requirements:** Visual Studio with the ASP.NET and web development workload, the .NET 10 SDK, and MySQL Server.

1. Clone the repository:
   ```bash
   git clone https://github.com/zarishnaseer2610-tech/SpeedoBusTrackingSystem.git
   ```
2. Open `SpeedoBusTrackingSystem.slnx` in Visual Studio.
3. Let Visual Studio restore the NuGet packages.

## Database Configuration

The application uses the database `speedobus_db`. Its main table, `Buses`, contains `Id`, `BusNumber`, `Route`, `DriverName`, `Capacity` and `Status`.

1. Start MySQL Server.
2. Create `appsettings.Development.json` in the project folder (next to `Program.cs`):
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Port=3306;Database=speedobus_db;User=YOUR_USER;Password=YOUR_PASSWORD;"
     }
   }
   ```
3. In Visual Studio's Package Manager Console, run:
   ```powershell
   Update-Database
   ```

> **Security:** `appsettings.Development.json` is listed in `.gitignore`. Never put real passwords in `appsettings.json` or commit them to GitHub.

## Running the Project

Press **F5** in Visual Studio. The staff sign-in page opens first. The passenger search is at `/Passenger/Index`.

## Deployment

The application is **not deployed yet**. GitHub Pages cannot host it, because it needs a .NET server and a MySQL database.

**Hosting requirements**
- .NET 10 (ASP.NET Core) support
- A MySQL-compatible database
- HTTPS
- A secure place for the production connection string

**Steps**
1. Create a website and a MySQL database with a .NET hosting provider.
2. Run `Script-Migration` in the Package Manager Console and run the generated SQL on the hosted database.
3. Set the production connection string on the host. Do not commit it.
4. Publish from Visual Studio using the host's publish profile.
5. Enable HTTPS, then test sign-in, bus management and passenger search on the public URL.

## Screenshots

_To be added._

## Author

Developed as an academic project.
