# Medsupply Database Setup

Run this once with a PostgreSQL superuser before starting the app:

```powershell
& "C:\Program Files\PostgreSQL\12\bin\psql.exe" -U postgres -p 5433 -f .\database\create_database.sql
```

The application creates and seeds the schema on startup using:

```text
Host=localhost;Port=5433;Database=medsupply;Username=adm;Password=medsupply
```
