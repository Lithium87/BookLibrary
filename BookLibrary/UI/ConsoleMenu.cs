using Microsoft.Extensions.Logging;
using System.Globalization;
using BookLibrary.Models;
using BookLibrary.Services;

namespace BookLibrary.UI
{
    internal class ConsoleMenu
    {
        private readonly ILibrary _library;
        private readonly ILogger<ConsoleMenu> _logger;

        public ConsoleMenu(ILibrary library, ILogger<ConsoleMenu> logger)
        {
            _library = library;
            _logger = logger;
        }

        private void ShowMenu()
        {
            Console.WriteLine("=================================");
            Console.WriteLine("         BOOK LIBRARY");
            Console.WriteLine("=================================");
            Console.WriteLine();
            Console.WriteLine("1. Show all books");
            Console.WriteLine("2. Add book");
            Console.WriteLine("3. Remove book");
            Console.WriteLine("4. Find book by ISBN");
            Console.WriteLine("5. Find books by title");
            Console.WriteLine("6. Find books by author");
            Console.WriteLine("7. Find books by category");
            Console.WriteLine("8. Borrow book");
            Console.WriteLine("9. Return book");
            Console.WriteLine("10. Add member");
            Console.WriteLine("11. Remove member");
            Console.WriteLine("12. Update member status");
            Console.WriteLine("0. Exit");
            Console.WriteLine();
        }

        private string ReadString(string message)
        {
            while (true)
            {
                Console.Write(message);

                string? input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input;
                }

                Console.WriteLine("Input cannot be empty.");
            }
        }

        private int ReadInt(string message)
        {
            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out int value))
                {
                    return value;
                }

                Console.WriteLine("Please enter a valid number.");
            }
        }

        private Guid ReadGuid(string message)
        {
            while (true)
            {
                Console.Write(message);

                if (Guid.TryParse(Console.ReadLine(), out Guid value)
                    && value != Guid.Empty)
                {
                    return value;
                }

                Console.WriteLine("Please enter a valid Member ID.");
            }
        }

        private void DisplayBooks(IReadOnlyList<Book> books)
        {
            if (books.Count == 0)
            {
                Console.WriteLine("No books found.");
                return;
            }
            foreach (Book book in books)
            {
                Console.WriteLine(book);
                Console.WriteLine("---------------------");
            }
        }

        private void AddBook()
        {
            string title = ReadString("Title: ");
            string author = ReadString("Author: ");
            int year = ReadInt("Year: ");
            int pages = ReadInt("Pages: ");
            string isbn = ReadString("ISBN: ");
            string category = ReadString("Category: ");

            try
            {                

                Book book = new Book(title, author, year, pages, isbn, category);

                _library.AddBook(book);

                Console.WriteLine("Book added successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding book: {ex.Message}");
                _logger.LogError(ex, "An error occurred while adding the book with ISBN {Isbn} to the library.", isbn);
            }
        }

        private void RemoveBook()
        {
            string isbn = ReadString("Enter ISBN of the book to remove: ");
            try
            {
                _library.RemoveBook(isbn);
                Console.WriteLine("Book removed successfully.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error removing book: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Error removing book: {ex.Message}");
            }
        }

        private void FindBookByIsbn()
        {
            string isbn = ReadString("ISBN: ");

            try
            {
                Book? book = _library.FindBookByIsbn(isbn);

                if (book is null)
                {
                    Console.WriteLine("No book found with the given ISBN.");
                    return;
                }

                Console.WriteLine();
                Console.WriteLine(book);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void FindBooksByTitle()
        {
            string title = ReadString("Title: ");
            
            try
            {
                IReadOnlyList<Book> books = _library.FindBooksByTitle(title);
                DisplayBooks(books);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void FindBooksByAuthor()
        {
            string author = ReadString("Author: ");

            try
            {
                IReadOnlyList<Book> books = _library.FindBooksByAuthor(author);

                DisplayBooks(books);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void FindBooksByCategory()
        {
            string category = ReadString("Category: ");

            try
            {
                IReadOnlyList<Book> books = _library.FindBooksByCategory(category);

                DisplayBooks(books);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void ShowAllBooks()
        {
            IReadOnlyList<Book> books = _library.GetAllBooks();

            if (books.Count == 0)
            {
                Console.WriteLine("Library is empty!");
                return;
            }

            foreach (Book book in books)
            {                
                IReadOnlyList<BookCopy> copies = _library.GetBookCopies(book.Id);

                int availableCopies = copies.Count(copy => copy.Available);

                Console.WriteLine(book);
                Console.WriteLine($"All Copies: {copies.Count}");
                Console.WriteLine($"Available Copies: {availableCopies}");
                Console.WriteLine("-------------------------");
            }
        }

        private void BorrowBook()
        {
            string title = ReadString("Title: ");

            try
            {
                IReadOnlyList<Book> books = _library.FindBooksByTitle(title);

                if (books.Count == 0)
                {
                    Console.WriteLine("No books found with the given title.");
                    return;
                }

                Book selectedBook;

                Member? member = SelectMember();

                if(member is null)
                {
                    Console.WriteLine("No member selected. Cannot borrow book.");
                    return;
                }

                if (books.Count == 1)
                {
                    selectedBook = books[0];

                    _library.BorrowBook(selectedBook.Isbn, member.Id);
                    Console.WriteLine("Book borrowed successfully.");
                }
                else
                {
                    Console.WriteLine("Multiple books found with the given title:");
                    DisplayBooksForSelection(books);

                    int userChoice = ReadInt("Select the number of the book you want to borrow: ");

                    if (userChoice < 1 || userChoice > books.Count)
                    {
                        Console.WriteLine("Invalid selection.");
                        return;
                    }

                    selectedBook = books[userChoice - 1];

                    Console.WriteLine($"Borrowing book: {selectedBook.Title}");
                    _library.BorrowBook(selectedBook.Isbn, member.Id);
                    Console.WriteLine("Book borrowed successfully.");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch(InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void ReturnBook()
        {
            IReadOnlyList<BookLoan> activeLoans = _library.GetActiveLoans();

            if(activeLoans.Count == 0)
            {
                Console.WriteLine("No active loans found.");
                return;
            }

            for(int i = 0; i < activeLoans.Count; i++)
            {
                BookLoan bookLoan = activeLoans[i];
                BookCopy? bookCopy = _library.GetBookCopy(bookLoan.BookCopyId);

                Book? book = _library.FindBookById(bookCopy.BookId);

                Console.WriteLine($"{i + 1}. Title: {book.Title}");
                Console.WriteLine($"Borrowed at: {bookLoan.BorrowedAt}");
                Console.WriteLine("---------------------");
            }

            int userChoice = ReadInt("Select the number of the book you want to return: ");

            if ((userChoice < 1 || userChoice > activeLoans.Count))
            {
                Console.WriteLine("Invalid selection");
                return;
            }

            BookLoan activeLoan = activeLoans[userChoice - 1];
            _library.ReturnBook(activeLoan.BookCopyId);

            Console.WriteLine("Book returned successfully.");

        }

        private void DisplayBooksForSelection(IReadOnlyList<Book> books)
        {
            for (int i = 0; i < books.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {books[i]}");
                Console.WriteLine("---------------------");
            }
        }

        private void AddMember()
        {
            string name = ReadString("Member name: ");

            DateTime dateOfBirth;

            string dateInput = ReadString("Date of birth (dd.MM.yyyy): ");

            if (!DateTime.TryParseExact(
                dateInput,
                "dd.MM.yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out dateOfBirth))
            {
                Console.WriteLine("Invalid date of birth. Use dd.MM.yyyy.");
                return;
            }

            try
            {
                Member member = new Member(
                    name,
                    dateOfBirth,
                    MemberRole.Member,
                    MemberStatus.Active);

                _library.AddMember(member);

                Console.WriteLine("Member added successfully.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private Member? SelectMember()
        {
            IReadOnlyList<Member> members = _library.GetAllMembers();
            if (members.Count == 0)
            {
                Console.WriteLine("No members found.");
                return null;
            }
            for (int i = 0; i < members.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {members[i].Name} | Role: {members[i].Role} | Status: {members[i].Status}");
                Console.WriteLine("---------------------");
            }
            int userChoice = ReadInt("Select the number of the member: ");
            if (userChoice < 1 || userChoice > members.Count)
            {
                Console.WriteLine("Invalid selection.");
                return null;
            }
            return members[userChoice - 1];
        }

        private void RemoveMember()
        {
            Member? member = SelectMember();

            if(member is null)
            {
                Console.WriteLine("No member selected.");
                return;
            }

            try
            {
                _library.RemoveMember(member.Id);
                Console.WriteLine("Member removed successfully.");
            }
            catch(ArgumentException ex)
            {
                Console.WriteLine($"Error removing member: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Error removing member: {ex.Message}");
            }
        }

        private void UpdateMemberStatus()
        {
            Member? member = SelectMember();

            if (member is null)
            {
                Console.WriteLine("No member selected.");
                return;
            }

            Console.WriteLine($"Current status: {member.Status}");
            Console.WriteLine("1. Active");
            Console.WriteLine("2. Suspended");

            int choice = ReadInt("Select the new status: ");

            MemberStatus newStatus;

            switch (choice)
            {
                case 1:
                    newStatus = MemberStatus.Active;
                    break;

                case 2:
                    newStatus = MemberStatus.Suspended;
                    break;

                default:
                    Console.WriteLine("Invalid selection.");
                    return;
            }

            try
            {
                _library.UpdateMemberStatus(member.Id, newStatus);

                Console.WriteLine(
                    $"Member status successfully updated to {newStatus}.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void Run()
        {
            while (true)
            {
                ShowMenu();

                Console.Write("Choose an option: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShowAllBooks();
                        break;

                    case "2":
                        AddBook();
                        break;

                    case "3":
                        RemoveBook();
                        break;

                    case "4":
                        FindBookByIsbn();
                        break;

                    case "5":
                        FindBooksByTitle();
                        break;

                    case "6":
                        FindBooksByAuthor();
                        break;

                    case "7":
                        FindBooksByCategory();
                        break;

                    case "8":
                        BorrowBook();
                        break;

                    case "9":
                        ReturnBook();
                        break;

                    case "10":
                        AddMember();
                        break;

                    case "11":
                        RemoveMember();
                        break;

                    case "12":
                        UpdateMemberStatus();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }
    }
}
