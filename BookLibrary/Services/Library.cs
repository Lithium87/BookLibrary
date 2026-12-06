using BookLibrary.Models;

namespace BookLibrary.Services
{
    public class Library : ILibrary
    {
        private readonly BookCatalog _bookCatalog;
        private readonly LoanService _loanService;
        private readonly MemberService _memberService;

        public Library(
            BookCatalog bookCatalog,
            LoanService loanService,
            MemberService memberService)
        {
            _bookCatalog = bookCatalog;
            _loanService = loanService;
            _memberService = memberService;
        }

        public void AddBook(Book book)
        {
            _bookCatalog.AddBook(book);
        }

        public IReadOnlyList<Book> GetAllBooks()
        {
            return _bookCatalog.GetAllBooks();
        }

        public void RemoveBook(string isbn)
        {
            _bookCatalog.RemoveBook(isbn);
        }

        public Book? FindBookByIsbn(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
            {
                throw new ArgumentException("ISBN is required.", nameof(isbn));
            }
            return _bookCatalog.FindBookByIsbn(isbn);
        }

        public IReadOnlyList<Book> FindBooksByAuthor(string author)
        {
            if (string.IsNullOrWhiteSpace(author))
            {
                throw new ArgumentException("Author is required.", nameof(author));
            }

            return _bookCatalog.FindBooksByAuthor(author);
        }

        public IReadOnlyList<Book> FindBooksByTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Title is required.", nameof(title));
            }
            return _bookCatalog.FindBooksByTitle(title);
        }

        public IReadOnlyList<Book> FindBooksByCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                throw new ArgumentException("Category is required.", nameof(category));
            }
            return _bookCatalog.FindBooksByCategory(category);
        }

        public void SaveLibrary()
        {
            _bookCatalog.SaveLibrary();
            _loanService.SaveLoans();
            _memberService.SaveMembers();
        }

        public IReadOnlyList<BookCopy> GetBookCopies(Guid bookId)
        {
            return _bookCatalog.GetBookCopies(bookId);
        }

        public void BorrowBook(string isbn, Guid memberId)
        {
            _loanService.BorrowBook(isbn, memberId);

        }

        public void ReturnBook(Guid bookCopyId)
        {
            _loanService.ReturnBook(bookCopyId);
        }

        public IReadOnlyList<BookLoan> GetActiveLoans()
        {
            return _loanService.GetActiveLoans();
        }

        public BookCopy? GetBookCopy(Guid bookCopyId)
        {
            return _bookCatalog.GetBookCopy(bookCopyId);
        }

        public Book? FindBookById(Guid bookId)
        {
            return _bookCatalog.FindBookById(bookId);
        }

        public void AddMember(Member member)
        {
            _memberService.AddMember(member);
        }

        public void RemoveMember(Guid memberId)
        {
            if(_loanService.HasActiveLoans(memberId))
            {
                throw new InvalidOperationException($"Member with ID {memberId} has active loans and cannot be removed.");
            }

            _memberService.RemoveMember(memberId);
        }

        public IReadOnlyList<Member> GetAllMembers()
        {
            return _memberService.GetAllMembers();
        }

        public void UpdateMemberStatus(Guid memberId, MemberStatus newStatus)
        {
            _memberService.UpdateMemberStatus(memberId, newStatus);
        }
    }
}
