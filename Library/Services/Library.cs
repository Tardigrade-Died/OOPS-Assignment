using System.ComponentModel;

class Library
{
    private List<Book> booklists = new List<Book>();

    private List<User> userlists = new List<User>();

    public void AddBook()
    {
        Console.WriteLine("Enter the Book ID: ");
        int bookId = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter the Title: ");
        string title = Console.ReadLine();
        Console.WriteLine("Enter the Author: ");
        string author = Console.ReadLine();
        var book = new Book { BookId = bookId, Title = title, Author = author };
        booklists.Add(book);
    }

    public void AddUser()
    {
        Console.WriteLine("Enter the UserID: ");
        int userId = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter the UserName: ");
        string userName = Console.ReadLine();
        Console.WriteLine("Enter the Role(Student[1]/Faculty[2]):");
        int role = int.Parse(Console.ReadLine());
        if (role == 1)
        {
            userlists.Add(new Student { UserId = userId, UserName = userName, Role = role });
        }
        if (role == 2)
        {
            userlists.Add(new Faculty { UserId = userId, UserName = userName, Role = role });
        }
    }

    public void BorrowBook(int userid, int bookid)
    {
        var user = userlists.FirstOrDefault(u => u.UserId == userid);
        if (user == null)
        {
            Console.WriteLine("User not found");
            return;
        }
        var singleBook = booklists.FirstOrDefault(b => b.BookId == bookid);
        if (singleBook == null)
        {
            Console.WriteLine("Book not found");
            return;
        }
        if (!singleBook.IsAvailable)
        {
            Console.WriteLine("Book already Borrowed.");
            return;
        }
        try
        {
            user.BorrowBook(singleBook);
            Console.WriteLine("Book borrowed successfully.");
        }
        catch (LimitReachedException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    public void ReturnBook(int userid, int bookid)
    {
        
        var user = userlists.FirstOrDefault(u => u.UserId == userid);
        if (user == null)
        {
            Console.WriteLine("User not found.");
            return;
        }

    
        var book = booklists.FirstOrDefault(b => b.BookId == bookid);
        if (book == null)
        {
            Console.WriteLine("Book not found.");
            return;
        }

        try
        {
            user.ReturnBook(book);
            Console.WriteLine("Book returned successfully.");
        }
        catch (BookNotBorrowedException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    public void ListAvailableBooks()
    {
        var availableBooks = booklists.Where(b => b.IsAvailable);
        if (!availableBooks.Any())
        {
            Console.WriteLine("No available books found.");
            return;
        }
        foreach (var book in availableBooks)
        {
            Console.WriteLine($"Book Id - {book.BookId} : Book Title - {book.Title} : Author - {book.Author}");
        }
    }

    public void ListBorrowedBooks()
    {
        var borrowBooksList = booklists.Where(x => x.IsAvailable == false);
        if (!borrowBooksList.Any())
        {
            Console.WriteLine("No borrowed books found.");
            return;
        }
        foreach (var books in borrowBooksList)
        {
            Console.WriteLine($"{books.BookId} {books.Title} {books.Author}");
        }

    }

    public void GetBorrowedBooksByUser(int userId)
    {
        var user = userlists.FirstOrDefault(x => x.UserId == userId);
        if (user == null)
        {
            Console.WriteLine("User not found.");
            return;
        }

        if (user.BorrowedBooks.Count == 0)
        {
            Console.WriteLine($"{user.UserName} has not borrowed any books.");
            return;
        }

        Console.WriteLine($"Books borrowed by {user.UserName}:");
        foreach (var book in user.BorrowedBooks)
        {
            Console.WriteLine($"Book Id - {book.BookId} : Title - {book.Title} : Author - {book.Author}");
        }
    }

    public void GroupBooksByAuthor()
    {
        var booksByAuthor = booklists.GroupBy(a => a.Author);
        foreach (var book in booksByAuthor)
        {
            foreach (var item in book)
            {
                Console.WriteLine($"Author - {item.Author} : Title - {item.Title}");
            }
        }
    }

    public void Summary()
    {
        int totalBooks = booklists.Count;
        int borrowedBooks = booklists.Count(b => !b.IsAvailable);
        int availableBooks = totalBooks - borrowedBooks;

        Console.WriteLine($"Total Books: {totalBooks}");
        Console.WriteLine($"Borrowed Books: {borrowedBooks}");
        Console.WriteLine($"Available Books: {availableBooks}");
    }

    public void PrintTop3UsersByBorrowCount()
    {
        var topUsers = userlists
            .OrderByDescending(u => u.BorrowedBooks.Count)
            .Take(3);

        Console.WriteLine("Top 3 Users by Borrow Count:");
        foreach (var user in topUsers)
        {
            Console.WriteLine($"{user.UserName} - Borrowed Books: {user.BorrowedBooks.Count}");
        }
    }




}