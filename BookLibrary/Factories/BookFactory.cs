
using BookLibrary.Models;

namespace BookLibrary.Factories
{
    internal class BookFactory : IFactory<Book, BookDto>
    {
        public Book Create(BookDto dto)
        {
            return new Book(dto.Title, dto.Author, dto.Year, dto.Pages, dto.Isbn, dto.Category );
        }

        public Book Reconstitute(BookDto book)
        {
            return new Book(book.Id, book.Title, book.Author, book.Year, book.Pages, book.Isbn, book.Category);
        }
    }
}
