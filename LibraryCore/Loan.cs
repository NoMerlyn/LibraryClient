namespace LibraryCore;

public class Loan
{
    public string BookCode { get; }
    public string UserCode { get; }
    public DateTime LoanDate { get; }
    public DateTime? ReturnDate { get; private set; }
    public bool IsReturned { get; private set; }

    public Loan(string bookCode, string userCode)
    {
        BookCode = bookCode;
        UserCode = userCode;
        LoanDate = DateTime.Now;
        IsReturned = false;
    }

    public void MarkAsReturned()
    {
        IsReturned = true;
        ReturnDate = DateTime.Now;
    }
}