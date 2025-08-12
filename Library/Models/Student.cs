class Student : User
{
    const int borrowLimit = 3;

    public override void BorrowBook(Book book)
    {
        if (borrowedBooks.Count >= borrowLimit)
        {
            throw new LimitReachedException("Student has reached the borrow limit.");
        }
        if (!book.IsAvailable)
        {
            Console.WriteLine("Book is already borrowed.");
            return;
        }
        book.Borrow(this);
        borrowedBooks.Add(book);
    }

    public override void ReturnBook(Book book)
    {
        if (!borrowedBooks.Contains(book))
        {
            throw new BookNotBorrowedException("Student did not borrow this book.");
        }
        book.Return();
        borrowedBooks.Remove(book);
    }
}