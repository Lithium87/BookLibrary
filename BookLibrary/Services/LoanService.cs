using BookLibrary.Models;
using BookLibrary.DTOs;
using BookLibrary.Factories;

namespace BookLibrary.Services
{
    public class LoanService
    {
        private readonly List<BookLoan> _bookLoans;
        private readonly IStorage<BookLoan> _bookLoanStorage;
        private readonly IFactory<BookLoan, BookLoanDto> _bookLoanFactory;
        private readonly BookCatalog _bookCatalog;
        private readonly MemberService _memberService;

        public LoanService(IStorage<BookLoan> bookLoanStorage, 
            IFactory<BookLoan, BookLoanDto> bookLoanFactory, 
            BookCatalog bookCatalog, 
            MemberService memberService)
        {
            _bookLoanStorage = bookLoanStorage;
            _bookLoanFactory = bookLoanFactory;
            _bookCatalog = bookCatalog;
            _memberService = memberService;

            _bookLoans = bookLoanStorage.Load().ToList();
        }

        public void BorrowBook(string isbn, Guid memberId)
        {
            if (string.IsNullOrWhiteSpace(isbn))
            {
                throw new ArgumentException("ISBN is required.", nameof(isbn));
            }

            Member? member = _memberService.FindMemberById(memberId);

            if (member is null)
            {
                throw new ArgumentException($"Member with ID {memberId} was not found.", nameof(memberId));
            }

            if(member.Status != MemberStatus.Active)
            {
                throw new InvalidOperationException($"Member with ID {memberId} is not active and cannot borrow books.");
            }

            Book? book = _bookCatalog.FindBookByIsbn(isbn);

            if (book is null)
            {
                throw new InvalidOperationException(
                    $"No book with ISBN {isbn} found in the library.");
            }

            BookCopy? bookCopy = _bookCatalog
                .GetBookCopies(book.Id)
                .FirstOrDefault(bc => bc.Available);

            if (bookCopy is null)
            {
                throw new InvalidOperationException(
                    "No available copy of this book found.");
            }

            BookLoan loan = _bookLoanFactory.Create(new BookLoanDto
            {
                BookCopyId = bookCopy.Id,
                MemberId = memberId
            });

            bookCopy.Borrow();

            _bookLoans.Add(loan);
        }

        public void ReturnBook(Guid bookCopyId)
        {
            BookCopy? bookCopy = _bookCatalog.GetBookCopy(bookCopyId);

            if (bookCopy is null)
            {
                throw new InvalidOperationException(
                    $"No book copy with ID {bookCopyId} found in the library.");
            }

            BookLoan? loan = _bookLoans.FirstOrDefault(
                bl => bl.BookCopyId == bookCopyId && bl.ReturnedAt == null);

            if (loan is null)
            {
                throw new InvalidOperationException(
                    "This book copy was not borrowed or has already been returned.");
            }

            bookCopy.Return();
            loan.MarkAsReturned();
        }

        public IReadOnlyList<BookLoan> GetActiveLoans()
        {
            return _bookLoans
                .Where(bl => bl.ReturnedAt == null)
                .ToList();
        }

        public bool HasActiveLoans(Guid memberId)
        {
            if(memberId == Guid.Empty)
            {
                throw new ArgumentException("Member ID is required.", nameof(memberId));
            }

            return _bookLoans.Any(bl => bl.MemberId == memberId && bl.ReturnedAt is null);
        }

        public void SaveLoans()
        {
            _bookLoanStorage.Save(_bookLoans);
        }
    }
}
