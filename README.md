# Project name
**Asset Tracking 2**

It's Level 3 + search by model and pagination from level 4. The project has a structure with several folders. Seeding of data is done via loading from a JSON-file, and is the top choice in the main menu. 

## Overview
A C# .NET project for managing **assets** (five types: Laptop, Desktop, Mobile, Tablet, OfficeEquipment). Includes CRUD operations against a database via Entity Framework Core, validations, and live exchange rates per office. The columnwidths are calculated dynamically and per grouping of items to show.

## Technologies
- .NET 10
- SQL Server Express
- Visual Studio 2026

**Build and Run**
```bash
dotnet ef database update # run migrations if you use EF Core migrations
dotnet run
```

The connection string for the database is in data/MyDbContext.cs, would there need to be a need to change from the localhost server (Server=.\\SQLEXPRESS) for example.

## Developer 
Johan Granvinge

## License info
This is a school project at Lexicon Syd, Sweden, and is released under MIT license.


