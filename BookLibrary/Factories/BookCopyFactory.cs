using BookLibrary.Models;
using BookLibrary.DTOs;

namespace BookLibrary.Factories
{
    internal class BookCopyFactory : IFactory<BookCopy, BookCopyDto>
    {
        public BookCopy Create(BookCopyDto dto)
        {
            return new BookCopy(dto.BookId);
        }

        public BookCopy Reconstitute(BookCopyDto dto)
        {
            return new BookCopy(dto.Id, dto.BookId, dto.Available);
        }
    }
}
