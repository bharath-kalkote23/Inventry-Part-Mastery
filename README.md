# Inventory Part Mastery (.NET 8 MVC + SQLite)

## Run
1. Install .NET 8 SDK.
2. In terminal:
   ```bash
   dotnet restore
   dotnet run
   ```
3. Open http://localhost:5000 (or the shown URL).

## Notes
- Database: SQLite file `inventory.db` auto-created at first run (`EnsureCreated()`).
- Entity: Part(PartNo, PartName, PartLocation, PartBin, Quantity).
- Features: Dashboard with totals + low stock, CRUD, search.
