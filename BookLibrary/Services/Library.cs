using BookLibrary.Factories;
using BookLibrary.Models;
using BookLibrary.DTOs;
using Microsoft.Extensions.Logging;

namespace BookLibrary.Services
{
    public class Library : ILibrary
    {
        private readonly List<Book> _books;
        private readonly IStorage<Book> _storage;
        private readonly ILogger<Library> _logger;
        private readonly List<BookCopy> _bookCopies;
        private readonly IStorage<BookCopy> _bookCopyStorage;
        private readonly IFactory<BookCopy, BookCopyDto> _bookCopyFactory;
        private readonly List<BookLoan> _bookLoans;
        private readonly IStorage<BookLoan> _bookLoanStorage;
        private readonly IFactory<BookLoan, BookLoanDto> _bookLoanFactory;

        public Library(
            IStorage<Book> storage,
            ILogger<Library> logger,
            IStorage<BookCopy> bookCopyStorage,
            IFactory<BookCopy, BookCopyDto> bookCopyFactory,
            IStorage<BookLoan> bookLoanStorage,
            IFactory<BookLoan, BookLoanDto> bookLoanFactory)
        {
            _storage = storage;
            _logger = logger;
            _bookCopyStorage = bookCopyStorage;
            _bookCopyFactory = bookCopyFactory;
            _bookLoanStorage = bookLoanStorage;
            _bookLoanFactory = bookLoanFactory;
            try
            {
                _books = storage.Load().ToList();
                _bookCopies = bookCopyStorage.Load().ToList();
                _bookLoans = bookLoanStorage.Load().ToList();

                _logger.LogInformation("Library loaded successfully with {BookCount} books and {BookCopyCount} book copies.",
                    _books.Count,
                    _bookCopies.Count);
            }
            catch (StorageException ex)
            {
                _logger.LogCritical(ex, "Failed to load the library from storage.");

                throw;
            }

            MigrateBookCopies();
        }

        private void MigrateBookCopies()
        {
            foreach (var book in _books)
            {
                var existingCopies = _bookCopies.Where(bc => bc.BookId == book.Id).ToList();
                if (!existingCopies.Any())
                {
                    BookCopyDto dto = new BookCopyDto
                    {
                        BookId = book.Id,
                    };
                    BookCopy bookCopy = _bookCopyFactory.Create(dto);
                    _bookCopies.Add(bookCopy);
                    _logger.LogInformation("Migrated book copy for book with ISBN: {Isbn}, Title: {Title}.",
                        book.Isbn,
                        book.Title);
                }
            }
        }

        public void AddBook(Book book)
        {
            if (book is null)
            {
                throw new ArgumentNullException(nameof(book), "Book cannot be null.");
            }

            Book? existingBook = this._books.FirstOrDefault(b => b.Isbn == book.Isbn);

            if (existingBook is null)
            {
                _books.Add(book);

                BookCopyDto dto = new BookCopyDto
                {
                    BookId = book.Id,
                };
                BookCopy bookCopy = _bookCopyFactory.Create(dto);
                _bookCopies.Add(bookCopy);
                _logger.LogInformation("New book added with first copy. ISBN: {Isbn}, Title: {Title}.", book.Isbn, book.Title);
            }
            else
            {
                BookCopyDto dto = new BookCopyDto
                {
                    BookId = existingBook.Id,
                };
                BookCopy bookCopy = _bookCopyFactory.Create(dto);
                _bookCopies.Add(bookCopy);
                _logger.LogInformation("New copy added for existing book. ISBN: {Isbn}, Title: {Title}.",
                    existingBook.Isbn,
                    existingBook.Title);
            }


        }

        public IReadOnlyList<Book> GetAllBooks()
        {
            return this._books;
        }

        public void RemoveBook(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
            {
                throw new ArgumentException("ISBN is required.", nameof(isbn));
            }
            Book bookToRemove = this._books.FirstOrDefault(b => b.Isbn == isbn);
            if (bookToRemove is null)
            {
                throw new InvalidOperationException($"No book with ISBN {isbn} found in the library.");
            }
            this._books.Remove(bookToRemove);

            _logger.LogInformation("Book with ISBN {Isbn} removed from the library.", isbn);
        }

        public Book? FindBookByIsbn(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
            {
                throw new ArgumentException("ISBN is required.", nameof(isbn));
            }
            Book book = this._books.SingleOrDefault(b => b.Isbn == isbn);

            return book;
        }

        private IReadOnlyList<Book> FindBooks(Func<Book, bool> predicate)
        {
            return this._books.Where(predicate).ToList();
        }

        public IReadOnlyList<Book> FindBooksByAuthor(string author)
        {
            if (string.IsNullOrWhiteSpace(author))
            {
                throw new ArgumentException("Author is required.", nameof(author));
            }

            return FindBooks(book => book.Author == author);
        }

        public IReadOnlyList<Book> FindBooksByTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Title is required.", nameof(title));
            }
            return FindBooks(book => book.Title == title);
        }

        public IReadOnlyList<Book> FindBooksByCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                throw new ArgumentException("Category is required.", nameof(category));
            }
            return FindBooks(book => book.Category == category);
        }

        public void SaveLibrary()
        {
            try
            {
                _storage.Save(_books);
                _bookCopyStorage.Save(_bookCopies);
                _bookLoanStorage.Save(_bookLoans);

                _logger.LogInformation("Library saved successfully with {BookCount} books and {BookCopyCount} book copies.",
                    _books.Count,
                    _bookCopies.Count);
            }
            catch (StorageException ex)
            {
                _logger.LogError(ex, "An error occurred while saving the library.");
                throw;
            }
        }

        public IReadOnlyList<BookCopy> GetBookCopies(Guid bookId)
        {
            return _bookCopies.Where(bc => bc.BookId == bookId).ToList();
        }

        public void BorrowBook(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
            {
                throw new ArgumentException("ISBN is required.", nameof(isbn));
            }
            Book? book = FindBookByIsbn(isbn);

            if (book is null)
            {
                throw new InvalidOperationException($"No book with ISBN {isbn} found in the library.");
            }

            BookCopy? bookCopy = _bookCopies.FirstOrDefault(bc => bc.BookId == book.Id && bc.Available);

            if (bookCopy is null)
            {
                throw new InvalidOperationException("No available copy of this book found.");
            }

            bookCopy.Borrow();
            BookLoan loan = new BookLoan(bookCopy.Id);
            _bookLoans.Add(loan);
        }

        public void ReturnBook(Guid bookCopyId)
        {
            BookCopy? bookCopy = _bookCopies.FirstOrDefault(bc => bc.Id == bookCopyId);
            if (bookCopy is null)
            {
                throw new InvalidOperationException($"No book copy with ID {bookCopyId} found in the library.");
            }
            BookLoan? loan = _bookLoans.FirstOrDefault(bl => bl.BookCopyId == bookCopyId && bl.ReturnedAt == null);
            if (loan is null)
            {
                throw new InvalidOperationException("This book copy was not borrowed or has already been returned.");
            }
            bookCopy.Return();
            loan.MarkAsReturned();
        }

        public IReadOnlyList<BookLoan> GetActiveLoans()
        {
            return _bookLoans.Where(bl => bl.ReturnedAt == null).ToList();
        }

        public BookCopy? GetBookCopy(Guid bookCopyId)
        {
            return _bookCopies.FirstOrDefault(bc => bc.Id == bookCopyId);
        }

        public Book? FindBookById(Guid bookId)
        {
            return _books.FirstOrDefault(b => b.Id == bookId);
        }
    }
}
