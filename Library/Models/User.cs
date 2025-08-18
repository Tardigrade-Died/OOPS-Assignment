abstract class User
{
    public int UserId { get; set; }

    public string UserName { get; set; }

    public int Role{ get; set; }

     protected List<Book> borrowedBooks = new List<Book>();

    public IReadOnlyList<Book> BorrowedBooks => borrowedBooks.AsReadOnly();

    public abstract void BorrowBook(Book book);

    public abstract void ReturnBook(Book book);
}