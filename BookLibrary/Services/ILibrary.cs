
using BookLibrary.Models;

namespace BookLibrary.Services
{
    public interface ILibrary
    {
        void AddBook(Book book);
        void RemoveBook(string isbn);
        Book FindBookByIsbn(string isbn);
        IReadOnlyList<Book> FindBooksByTitle(string title);
        IReadOnlyList<Book> FindBooksByAuthor(string author);
        IReadOnlyList<Book> FindBooksByCategory(string category);
        IReadOnlyList<Book> GetAllBooks();
        IReadOnlyList<BookCopy> GetBookCopies(Guid bookId);
        void BorrowBook(string isbn, Guid memberId);
        void ReturnBook(Guid bookCopyId);
        IReadOnlyList<BookLoan> GetActiveLoans();
        BookCopy? GetBookCopy(Guid bookCopyId);
        Book? FindBookById(Guid bookId);
        IReadOnlyList<Member> GetAllMembers();
        void AddMember(Member member);

        void RemoveMember(Guid memberId);

        void UpdateMemberStatus(Guid memberId, MemberStatus newStatus);

        void SaveLibrary();
    }
}
