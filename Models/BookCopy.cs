public class BookCopy
{
    public int BookCopyId { get; set; }
    public int BookId { get; set; }
    public string Status { get; set; } = string.Empty; // Available, Borrowed, Reserved
    public string? ShelfLocation { get; set; }

    public Book Book { get; set; } = null!;
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();

}