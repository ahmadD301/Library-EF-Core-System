
public class Program
{
    public static void Main(string[] args)
    {
        var context = new ApplicationDbContext();
        var service = new LibraryService(context);

        LoadInitialData(context);
        bool useStoredProcedure = SelectExecutionMode();

        while (true)
        {
            Console.WriteLine("Library Management System");
            Console.WriteLine($"Mode: {(useStoredProcedure ? "Stored Procedure" : "Normal Function (EF)")}");
            Console.WriteLine("1. View All Books");
            Console.WriteLine("2. Borrow Book");
            Console.WriteLine("3. Return Book");
            Console.WriteLine("5. Change Mode");
            Console.WriteLine("4. Exit");
            Console.Write("Select an option: ");
            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        service.GetAllBooks();
                        break;
                    case "2":
                        ShowMembers(context);
                        ShowAvailableCopies(context);
                        Console.Write("Enter Member ID: ");
                        if (!int.TryParse(Console.ReadLine(), out int memberId))
                        {
                            Console.WriteLine("Invalid Member ID.");
                            break;
                        }
                        Console.Write("Enter Copy ID: ");
                        if (!int.TryParse(Console.ReadLine(), out int copyId))
                        {
                            Console.WriteLine("Invalid Copy ID.");
                            break;
                        }
                        service.BorrowBook(memberId, copyId, useStoredProcedure);
                        Console.WriteLine("Book borrowed successfully.");
                        break;
                    case "3":
                        ShowActiveLoans(context);
                        Console.Write("Enter Copy ID to return: ");
                        if (!int.TryParse(Console.ReadLine(), out int copyIdToReturn))
                        {
                            Console.WriteLine("Invalid Copy ID.");
                            break;
                        }
                        service.ReturnBook(copyIdToReturn, useStoredProcedure);
                        Console.WriteLine("Book returned successfully.");
                        break;  
                    case "4":
                        return; 
                    case "5":
                        useStoredProcedure = SelectExecutionMode();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    
    }

    static bool SelectExecutionMode()
    {
        while (true)
        {
            Console.WriteLine("\nChoose execution mode:");
            Console.WriteLine("1. Normal Function (EF Core)");
            Console.WriteLine("2. Stored Procedure");
            Console.Write("Select mode: ");

            var modeChoice = Console.ReadLine();
            if (modeChoice == "1")
            {
                return false;
            }

            if (modeChoice == "2")
            {
                return true;
            }

            Console.WriteLine("Invalid choice. Please enter 1 or 2.");
        }
    }

    static void ShowMembers(ApplicationDbContext context)
    {
        Console.WriteLine("\nMembers:");
        foreach (var member in context.Members.OrderBy(m => m.MemberId))
        {
            Console.WriteLine($"- ID: {member.MemberId}, Name: {member.Name}");
        }
    }

    static void ShowAvailableCopies(ApplicationDbContext context)
    {
        Console.WriteLine("\nAvailable Book Copies:");
        var copies = context.BookCopies
            .Where(c => c.Status == "Available")
            .OrderBy(c => c.BookCopyId)
            .ToList();

        foreach (var copy in copies)
        {
            Console.WriteLine($"- Copy ID: {copy.BookCopyId}, Book ID: {copy.BookId}, Shelf: {copy.ShelfLocation}");
        }
    }

    static void ShowActiveLoans(ApplicationDbContext context)
    {
        Console.WriteLine("\nActive Loans:");
        var loans = context.Loans
            .Where(l => l.ReturnDate == null)
            .OrderBy(l => l.LoanId)
            .ToList();

        foreach (var loan in loans)
        {
            Console.WriteLine($"- Loan ID: {loan.LoanId}, Member ID: {loan.MemberId}, Copy ID: {loan.CopyId}, Due: {loan.DueDate:d}");
        }
    }

    static void LoadInitialData(ApplicationDbContext context)
    {
        if (context.Books.Any())
        {
            Console.WriteLine("Data already exists. Skipping initial data load.");
            return;
        }
        Console.WriteLine("Loading initial data...");
        // Add Categories
        var categories = new List<Category>
        {
            new Category { Name = "Fiction" },
            new Category { Name = "Science" },
            new Category { Name = "History" },
            new Category { Name = "Technology" },
            new Category { Name = "Business" }
        };
        context.Categories.AddRange(categories);
        context.SaveChanges();

        // Add Authors
        var authors = new List<Author>
        {
            new Author { Name = "George Orwell" },
            new Author { Name = "J.K. Rowling" },
            new Author { Name = "Yuval Noah Harari" },
            new Author { Name = "Robert C. Martin" },
            new Author { Name = "Stephen Hawking" }
        };
        context.Authors.AddRange(authors);
        context.SaveChanges();

        // Add Books
        var books = new List<Book>
        {
            new Book { Title = "1984", ISBN = "9780451524935", PublicationYear = new DateTime(1949, 1, 1), CategoryId = 1 },
            new Book { Title = "Harry Potter and the Sorcerer's Stone", ISBN = "9780439708180", PublicationYear = new DateTime(1997, 1, 1), CategoryId = 1 },
            new Book { Title = "Sapiens: A Brief History of Humankind", ISBN = "9780062316097", PublicationYear = new DateTime(2011, 1, 1), CategoryId = 3 },
            new Book { Title = "Clean Code", ISBN = "9780132350884", PublicationYear = new DateTime(2008, 1, 1), CategoryId = 4 },
            new Book { Title = "A Brief History of Time", ISBN = "9780553380163", PublicationYear = new DateTime(1988, 1, 1), CategoryId = 2 }
        };
        context.Books.AddRange(books);
        context.SaveChanges();

        // Link Books to Authors (Many-to-Many)
        var bookAuthors = new List<BookAuthor>
        {
            new BookAuthor { BookId = 1, AuthorId = 1 }, // 1984 - George Orwell
            new BookAuthor { BookId = 2, AuthorId = 2 }, // Harry Potter - J.K. Rowling
            new BookAuthor { BookId = 3, AuthorId = 3 }, // Sapiens - Yuval Harari
            new BookAuthor { BookId = 4, AuthorId = 4 }, // Clean Code - Robert Martin
            new BookAuthor { BookId = 5, AuthorId = 5 }  // Brief History - Stephen Hawking
        };
        context.BookAuthors.AddRange(bookAuthors);
        context.SaveChanges();

        // Add Book Copies
        var bookCopies = new List<BookCopy>
        {
            new BookCopy { BookId = 1, Status = "Available", ShelfLocation = "A-01" },
            new BookCopy { BookId = 1, Status = "Available", ShelfLocation = "A-02" },
            new BookCopy { BookId = 2, Status = "Available", ShelfLocation = "B-01" },
            new BookCopy { BookId = 2, Status = "Borrowed", ShelfLocation = "B-02" },
            new BookCopy { BookId = 3, Status = "Available", ShelfLocation = "C-01" },
            new BookCopy { BookId = 4, Status = "Available", ShelfLocation = "D-01" },
            new BookCopy { BookId = 5, Status = "Available", ShelfLocation = "E-01" }
        };
        context.BookCopies.AddRange(bookCopies);
        context.SaveChanges();

        // Add Members
        var members = new List<Member>
        {
            new Member { Name = "John Doe", Email = "john@example.com", RegistrationDate = DateTime.Now },
            new Member { Name = "Jane Smith", Email = "jane@example.com", RegistrationDate = DateTime.Now },
            new Member { Name = "Bob Wilson", Email = "bob@example.com", RegistrationDate = DateTime.Now }
        };
        context.Members.AddRange(members);
        context.SaveChanges();

         // Add some sample loans
        var loans = new List<Loan>
        {
            new Loan { CopyId = 4, MemberId = 1, BorrowDate = DateTime.Now.AddDays(-5), DueDate = DateTime.Now.AddDays(9), ReturnDate = null, BookCopy = bookCopies[3], Member = members[0] },
            new Loan { CopyId = 2, MemberId = 2, BorrowDate = DateTime.Now.AddDays(-10), DueDate = DateTime.Now.AddDays(4), ReturnDate = null, BookCopy = bookCopies[1], Member = members[1] }
        };
        context.Loans.AddRange(loans);
        context.SaveChanges();
        
        Console.WriteLine("✅ Initial data loaded successfully!");
        Console.WriteLine($"- {categories.Count} Categories");
        Console.WriteLine($"- {authors.Count} Authors");
        Console.WriteLine($"- {books.Count} Books");
        Console.WriteLine($"- {bookCopies.Count} Book Copies");
        Console.WriteLine($"- {members.Count} Members");
        Console.WriteLine($"- {loans.Count} Active Loans");
        Console.WriteLine();
    }
}