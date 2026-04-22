
using Microsoft.EntityFrameworkCore;
public class LibraryService
{
    private readonly ApplicationDbContext _context;

    public LibraryService(ApplicationDbContext context)
    {
        _context = context;
    }

    // Borrow Book
    public void BorrowBook(int memberId, int copyId)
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
            DueDate = DateTime.Now.AddDays(14), // 2 weeks loan period
            BookCopy = copy,
            Member = member
        };
        copy.Status = "Borrowed";
        _context.Loans.Add(loan);
        _context.SaveChanges();
    }

    // Return Book
    public void ReturnBook(int loanId)
    {
        var loan = _context.Loans
            .Include(l => l.BookCopy)
            .FirstOrDefault(l => l.LoanId == loanId);
        if (loan == null || loan.ReturnDate != null)
            throw new Exception("Invalid loan record.");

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
