
namespace BookLibrary.Models
{
    public class BookCopy : IEntity
    {
        public Guid Id { get; private set;  }
        public Guid BookId { get; private set; }
        public bool Available { get; private set; }

        internal BookCopy (Guid id, Guid bookId, bool available)
        {
            if(id == Guid.Empty)
            {
                throw new ArgumentException("Id cannot be empty.", nameof(id));
            }

            if(bookId == Guid.Empty)
            {
                throw new ArgumentException("BookId cannot be empty.", nameof(bookId));
            }

            Id = id;
            BookId = bookId;
            Available = available;
        }

        public BookCopy(Guid bookId) 
            : this(Guid.NewGuid(), bookId, true)
        {
        }
    }
}
