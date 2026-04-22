
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
public class LibraryService
{
    private readonly ApplicationDbContext _context;

    public LibraryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public void BorrowBook(int memberId, int copyId, bool useStoredProcedure = true)
    {
        if (useStoredProcedure)
        {
            BorrowBookUsingProcedure(memberId, copyId);
            return;
        }

        BorrowBookUsingEf(memberId, copyId);
    }

    public void ReturnBook(int copyId, bool useStoredProcedure = true)
    {
        if (useStoredProcedure)
        {
            ReturnBookUsingProcedure(copyId);
            return;
        }

        ReturnBookUsingEf(copyId);
    }

    // Borrow Book with stored procedure
    private void BorrowBookUsingProcedure(int memberId, int copyId)
    {
        var conn = _context.Database.GetDbConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "BorrowBook";
        cmd.CommandType = System.Data.CommandType.StoredProcedure;

        cmd.Parameters.Add(new SqlParameter("@CopyId", copyId));
        cmd.Parameters.Add(new SqlParameter("@MemberId", memberId));
        cmd.Parameters.Add(new SqlParameter("@DaysToReturn", 14));

        if (conn.State != System.Data.ConnectionState.Open)
        {
            conn.Open();
        }

        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            var status = reader["Status"]?.ToString();
            var message = reader["Message"]?.ToString() ?? "Borrow failed.";

            if (!string.Equals(status, "Success", StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception(message);
            }
        }
    }

    // Return Book with stored procedure
    private void ReturnBookUsingProcedure(int copyId)
    {
        var conn = _context.Database.GetDbConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "ReturnBook";
        cmd.CommandType = System.Data.CommandType.StoredProcedure;

        cmd.Parameters.Add(new SqlParameter("@CopyId", copyId));

        if (conn.State != System.Data.ConnectionState.Open)
        {
            conn.Open();
        }

        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            var status = reader["Status"]?.ToString();
            var message = reader["Message"]?.ToString() ?? "Return failed.";

            if (!string.Equals(status, "Success", StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception(message);
            }
        }
    }

    // Borrow Book with EF Core only
    private void BorrowBookUsingEf(int memberId, int copyId)
    {
        var member = _context.Members.Find(memberId);
        if (member == null)
            throw new Exception("Member not found.");

        var copy = _context.BookCopies.Find(copyId);
        if (copy == null || copy.Status == "Borrowed")
            throw new Exception("Book copy is not available.");

        var loan = new Loan
        {
            CopyId = copyId,
            MemberId = memberId,
            BorrowDate = DateTime.Now,
            DueDate = DateTime.Now.AddDays(14),
            BookCopy = copy,
            Member = member
        };

        copy.Status = "Borrowed";
        _context.Loans.Add(loan);
        _context.SaveChanges();
    }

    // Return Book with EF Core only
    private void ReturnBookUsingEf(int copyId)
    {
        var loan = _context.Loans
            .Include(l => l.BookCopy)
            .FirstOrDefault(l => l.CopyId == copyId && l.ReturnDate == null);

        if (loan == null)
            throw new Exception("Book is not currently borrowed.");

        loan.ReturnDate = DateTime.Now;
        loan.BookCopy.Status = "Available";
        _context.SaveChanges();
    }

    // View All Books
    public List<Book> GetAllBooks()
    {   
        var books = _context.Books
                .Include(b => b.Category)
                .Include(b => b.BookAuthors)
                .ThenInclude(ba => ba.Author)
                .OrderBy(b => b.Title)
                .AsNoTracking()
                .ToList();
            foreach (var book in books)
            {
                Console.WriteLine($"Title: {book.Title}, Category: {book.Category?.Name}");
                foreach (var ba in book.BookAuthors)
                {
                    Console.WriteLine($" - Author: {ba.Author?.Name}");
                }
            }
        return books;
    }
}
