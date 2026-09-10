
namespace BookLibrary.Models
{
    public class BookLoan : IEntity
    {
        public Guid Id { get; private set; }
        public Guid BookCopyId { get; private set; }
        public DateTime BorrowedAt { get; private set; }
        public DateTime? ReturnedAt { get; private set; }

        public BookLoan(Guid bookCopyId)
        {
            Id = Guid.NewGuid();
            BookCopyId = bookCopyId;
            BorrowedAt = DateTime.Now;
            ReturnedAt = null;
        }

        internal BookLoan(Guid id, Guid bookCopyId, DateTime borrowedAt, DateTime? returnedAt)
        {
            Id = id;
            BookCopyId = bookCopyId;
            BorrowedAt = borrowedAt;
            ReturnedAt = returnedAt;
        }

        public void MarkAsReturned()
        {
            if (ReturnedAt != null)
            {
                throw new InvalidOperationException("Book loan has already been returned.");
            }
            ReturnedAt = DateTime.Now;
        }
    }
}
