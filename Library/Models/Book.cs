
class Book
{
    public int BookId { get; set; }

    public string Title { get; set; }

    public string Author { get; set; }

    private bool isAvailable = true;

    public bool IsAvailable
    {
        get => isAvailable;
        private set
        {
            isAvailable = value;
            if (!isAvailable)
            {
                OnBookUnavailable();
            }
        }
    }

    public User BorrowedBy { get; set; }

    public delegate void BookUnavailableHandler(Book book);
    public event BookUnavailableHandler BookUnavailable;

    protected virtual void OnBookUnavailable()
    {
        BookUnavailable?.Invoke(this);
    }

    public void Borrow(User user)
    {
        if (!IsAvailable)
        {
            Console.WriteLine("Book is already borrowed.");
            return;
        }
        IsAvailable = false;  
        BorrowedBy = user;
    }

    public void Return()
    {
        IsAvailable = true;
        BorrowedBy = null;
    }
}
