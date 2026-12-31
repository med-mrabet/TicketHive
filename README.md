# TicketHive

TicketHive is an early-stage .NET backend for a ticketing platform, organised as a modular monolith. It is currently a skeleton: no ticketing, booking or payment features are implemented yet.

## Current state

- ASP.NET Core Web API that still contains only the template weather forecast endpoint.
- A Catalog module with an Entity Framework Core `DbContext` (SQL Server, `catalog` schema) and a service registration method. It has no entities and is not yet connected to the API.
- Payment, Ticketing and Booking modules are planned but contain no code.

## Project structure

All under `TicketHive/`:

- `TicketHive/`: web API host
- `Modules/`: feature modules (only the Catalog infrastructure has code)
- `Building.Blocks/`: shared library, no code yet
- `Services/`: placeholder project

## Technologies

C#, ASP.NET Core, Entity Framework Core, SQL Server. The API targets .NET 9 and the libraries target .NET 10.
