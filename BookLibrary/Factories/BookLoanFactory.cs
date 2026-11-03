using BookLibrary.Models;
using BookLibrary.DTOs;


namespace BookLibrary.Factories
{
    internal class BookLoanFactory : IFactory<BookLoan, BookLoanDto>
    {
        public BookLoan Create(BookLoanDto dto)
        {
            if(dto.MemberId is null || dto.MemberId == Guid.Empty)
            {
                throw new ArgumentException("Member ID cannot be null or empty.", nameof(dto));
            }
            return new BookLoan(dto.BookCopyId, dto.MemberId.Value);
        }

        public BookLoan Reconstitute(BookLoanDto dto)
        {
            return new BookLoan(dto.Id, dto.BookCopyId, dto.MemberId, dto.BorrowedAt, dto.ReturnedAt);
        }
    }
}
