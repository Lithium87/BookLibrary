using BookLibrary.Models;
using BookLibrary.DTOs;


namespace BookLibrary.Factories
{
    internal class BookLoanFactory : IFactory<BookLoan, BookLoanDto>
    {
        public BookLoan Create(BookLoanDto dto)
        {
            return new BookLoan(dto.BookCopyId);
        }

        public BookLoan Reconstitute(BookLoanDto dto)
        {
            return new BookLoan(dto.Id, dto.BookCopyId, dto.BorrowedAt, dto.ReturnedAt);
        }
    }
}
