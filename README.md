# LibraryEfCore

LibraryEfCore is a .NET console application that demonstrates a small library management system built with Entity Framework Core and SQL Server. The project focuses on the database layer: modeling books, authors, categories, copies, members, and loans, then using EF Core to read and write that data.

## Tech Stack

- .NET 10 console app
- Entity Framework Core 10
- SQL Server
- EF Core migrations for schema management

## Database Overview

The database is configured through `ApplicationDbContext` and uses the SQL Server database name `EFCoreLibraryDB`.

The main entities are:

- `Book` - title, ISBN, publication year, and category
- `Author` - authors linked to books through a many-to-many table
- `Category` - book categories
- `BookCopy` - physical copies of a book with availability status and shelf location
- `Member` - library members
- `Loan` - borrowing history and return tracking
- `BookAuthor` - join table for the book/author many-to-many relationship

## EF Core Configuration

`ApplicationDbContext` defines the EF Core model and the SQL Server connection string.

The current model configuration includes:

- `DbSet` properties for all core tables
- a composite primary key on `BookAuthor` using `BookId` and `AuthorId`
- relationship mappings between `Book`, `Author`, and `BookAuthor`

## Seed Data

The application loads initial data from `Program.cs` through `LoadInitialData` the first time it runs.

Seeded data includes:

- categories such as Fiction, Science, History, Technology, and Business
- authors such as George Orwell, J.K. Rowling, Yuval Noah Harari, Robert C. Martin, and Stephen Hawking
- books linked to categories and authors
- sample book copies with available and borrowed status values
- sample members and loan records

## Application Workflow

The console menu lets you:

1. View all books
2. Borrow a book
3. Return a book
4. Change execution mode
5. Exit

Borrowing and returning can run in two modes:

- EF Core mode, which uses direct EF Core updates
- Stored procedure mode, which calls database procedures named `BorrowBook` and `ReturnBook`

## Getting Started

1. Make sure SQL Server is running locally.
2. Update the connection string in `Data/ApplicationDbContext.cs` if your SQL Server instance uses a different name or authentication setup.
3. Apply the migrations to create the database schema.
4. Run the console app.

## Common EF Core Commands

If you are using the EF Core CLI, these commands are the usual starting point:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

If you change the model, create a new migration and update the database again.

## Project Files

- `Data/ApplicationDbContext.cs` - EF Core context and SQL Server configuration
- `Models/` - entity classes used by EF Core
- `Migrations/` - generated schema migrations
- `Services/LibraryService.cs` - borrowing, returning, and book queries
- `Program.cs` - console menu and initial data loading
- `LibraryEfCoreDB.sql` - exported SQL Server database script

## Notes

- `Book.PublicationYear` is a `DateTime`, so seed values should use full `DateTime` values.
- The initial data loader skips seeding when books already exist.
- The project is designed to show both EF Core-based data access and database-side stored procedure execution.