
# LoanPilot (PostgreSQL Version)

## Stack
- .NET 8
- PostgreSQL
- EF Core
- Swagger

## Run Instructions

1. Start PostgreSQL:
   docker-compose up -d

2. Run API:
   cd LoanPilot.API
   dotnet restore
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   dotnet run

Swagger:
http://localhost:5000/swagger

Connection String:
Host=localhost;Port=5432;Database=loanpilotdb;Username=postgres;Password=Abhi@postgresql1
