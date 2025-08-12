using System;


class Program
{
    public static void Main(String[] args)
    {
        Library libraryObj = new Library();

        while (true)
        {
            Console.WriteLine("1. Add Book");
            Console.WriteLine("2. Add User");
            Console.WriteLine("3. List Available Books");
            Console.WriteLine("4. Group Books By Author");
            Console.WriteLine("5. Borrow Book");
            Console.WriteLine("6. Return Book");
            Console.WriteLine("7. List Borrowed Books");
            Console.WriteLine("8: Get Borrowed Books by user: ");
            Console.WriteLine("9: Summary Report.");
            Console.WriteLine("10. Get Top 3 Users.");
            Console.WriteLine("11. Exit");

            int choice = int.Parse(Console.ReadLine());


            switch (choice)
            {
                case 1:
                    libraryObj.AddBook();
                    break;
                case 2:
                    libraryObj.AddUser();
                    break;
                case 3:
                    libraryObj.ListAvailableBooks();
                    break;
                case 4:
                    libraryObj.GroupBooksByAuthor();
                    break;
                case 5:
                    Console.WriteLine("Enter the UserId: ");
                    int userId = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter the BookId: ");
                    int bookId = int.Parse(Console.ReadLine());
                    libraryObj.BorrowBook(userId, bookId);
                    break;
                case 6:
                    Console.WriteLine("Enter UserId: ");
                    int user_id = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter BookId: ");
                    int book_id = int.Parse(Console.ReadLine());
                    libraryObj.ReturnBook(user_id, book_id);
                    break;
                case 7:
                    Console.WriteLine("List of Borrowed Books: ");
                    libraryObj.ListBorrowedBooks();
                    break;
                case 8:
                    Console.Write("Enter UserId: ");
                    int user_Id = int.Parse(Console.ReadLine());
                    libraryObj.GetBorrowedBooksByUser(user_Id);
                    break;
                case 9:
                    Console.WriteLine("Summary Report: ");
                    libraryObj.Summary();
                    break;
                case 10:
                    Console.WriteLine("Top 3 Users:");
                    libraryObj.PrintTop3UsersByBorrowCount();
                    break;
                case 11:
                    Console.WriteLine("Exiting...");
                    return;  
                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    break;

            }
        }

    }
}