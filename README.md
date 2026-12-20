# TransitBoard

**A personalized public transport departure board for Linz, Austria.**

TransitBoard is a web application that allows users to create their own departure board by selecting the public transport stops they use regularly. Instead of searching for connections every time, users can see upcoming departures from their selected stops in one place.

The project focuses on the tram and trolleybus network in Linz.

## Features

### Implemented
- Import of public transport data from GTFS files
- Storage of stops, routes, trips and stop times in an SQLite database
- REST API built with ASP.NET Core
- Retrieve all available stops
- Search for stops by name
- Retrieve departure information for individual stops
- Sort departures by scheduled departure time

### Planned
- Select and save favorite stops
- Configure preferred directions for individual stops
- Display upcoming departures for all selected stops
- Account for service calendars and exceptions
- Offline access to saved timetable data
- Automatic data updates
- Responsive frontend
- Progressive Web App (PWA) support
- Support for a physical departure board display

## Tech Stack

| Technology | Purpose |
|---|---|
| C# / ASP.NET Core | Backend and REST API |
| Entity Framework Core | Database access and ORM |
| SQLite | Local database |
| GTFS | Public transport timetable data |
| React | Frontend (planned) |
| TypeScript | Frontend development (planned) |

## Data Source

TransitBoard uses GTFS (General Transit Feed Specification) data to import public transport information.

The GTFS dataset contains information about:
- Stops
- Routes
- Trips
- Stop times
- Service calendars
- Calendar exceptions

The data is imported into a local SQLite database and used by the backend to provide departure information.

## Getting Started

### Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/download)
- Git

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/ireneh06/TransitBoard.git
   cd TransitBoard
   ```

2. Place the GTFS files in the `GTFS` directory.

   The backend currently expects the following files:

   ```text
   GTFS/
   ├── stops.txt
   ├── routes.txt
   ├── trips.txt
   └── stop_times.txt
   ```

3. Restore the NuGet packages:

   ```bash
   dotnet restore
   ```

4. Apply the database migrations:

   ```bash
   dotnet ef database update
   ```

5. Start the application:

   ```bash
   dotnet run
   ```

The API will be available at the local URLs configured in the project.

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/stops` | Retrieve all stops |
| GET | `/stops/search?name={name}` | Search for stops by name |
| GET | `/stops/{stopId}/departures` | Retrieve departures for a specific stop |

## Project Structure

```text
TransitBoard/
├── Data/
│   └── TransitBoardContext.cs
├── Models/
│   ├── Stop.cs
│   ├── Route.cs
│   ├── Trip.cs
│   └── StopTime.cs
├── Services/
│   └── GtfsImporter.cs
├── GTFS/
├── Migrations/
├── Program.cs
└── appsettings.json
```

## Project Goals

The main goal of TransitBoard is to make everyday public transport use more convenient by providing a personalized overview of relevant departures.

The project is also an opportunity to explore backend development, database design, API development and eventually offline-capable web applications.

---

**Status:** Work in progress