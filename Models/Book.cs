
public class Book
{
    public int BookId { get; set; }
    public string? Title { get; set; }
    public string? ISBN { get; set; }
    public DateTime PublicationYear { get; set; }

    // Foreign key for Category
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    // Navigation property for many-to-many relationship with Author
    public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
    // Navigation property for one-to-many relationship with BookCopy
    public ICollection<BookCopy> BookCopies { get; set; } = new List<BookCopy>();
}