using System;

public class BookNotBorrowedException : Exception
{
    public BookNotBorrowedException() { }

    public BookNotBorrowedException(string message) : base(message) { }

    public BookNotBorrowedException(string message, Exception inner) : base(message, inner) { }
}
