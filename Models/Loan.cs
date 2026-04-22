
public class Loan
{
    public int LoanId { get; set; }
    public int CopyId { get; set; }
    public int MemberId { get; set; }
    public DateTime BorrowDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public DateTime DueDate { get; set; }
    
    public BookCopy BookCopy { get; set; }
    public Member Member { get; set; } 
}