# NSW Health Facilities Map

A web app that shows NSW health facilities on a map. I am building it to practise ASP.NET Core Web API, spatial data in SQL Server, and React with TypeScript.

This project is still in progress. The backend API is being built first.

## Technologies

- ASP.NET Core Web API (.NET 11), C#
- Entity Framework Core, SQL Server (running in Docker)
- SQL Server geography type and NetTopologySuite for locations
- Swagger

## Project structure

The API uses a layered structure: Controller, Service, Repository, DbContext.
Dependencies are registered in Program.cs and injected through constructors.

## Endpoints

- `GET /api/facilities` - returns all facilities
- `GET /api/facilities/{id}` - returns one facility or 404 if it does not exist
 - `GET /api/Facilities/nearby?lat=-33.83&lng=150.99&radiusKm=10  ` - return facilities within 10 km of a location, nearest first

## Next steps
- React and TypeScript map
- Unit tests and deployment

## How to run

1. Start SQL Server in Docker.
2. Add the connection string with `dotnet user-secrets`.
3. Run `dotnet ef database update` and `dotnet run` in `api/HealthMap.Api`.
4. Open `http://localhost:5210/swagger`.

The sample data has 12 NSW hospitals with approximate locations.