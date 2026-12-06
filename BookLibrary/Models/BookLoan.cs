
namespace BookLibrary.Models
{
    public class BookLoan : IEntity
    {
        public Guid Id { get; private set; }
        public Guid BookCopyId { get; private set; }
        public Guid? MemberId { get; private set; }
        public DateTime BorrowedAt { get; private set; }
        public DateTime? ReturnedAt { get; private set; }

        public BookLoan(Guid bookCopyId, Guid memberId)
        {
            if(memberId == Guid.Empty)
            {
                throw new ArgumentException("Member ID cannot be empty.", nameof(memberId));
            }

            if(bookCopyId == Guid.Empty)
            {
                throw new ArgumentException("Book copy ID cannot be empty.", nameof(bookCopyId));
            }

            Id = Guid.NewGuid();
            BookCopyId = bookCopyId;
            MemberId = memberId;
            BorrowedAt = DateTime.Now;
            ReturnedAt = null;
        }

        internal BookLoan(Guid id, Guid bookCopyId, Guid? memberId, DateTime borrowedAt, DateTime? returnedAt)
        {
            if(id == Guid.Empty)
            {
                throw new ArgumentException("Loan ID cannot be empty.", nameof(id));
            }

            if(bookCopyId == Guid.Empty)
            {
                throw new ArgumentException("Book copy ID cannot be empty.", nameof(bookCopyId));
            }

            if (memberId == Guid.Empty)
            {
                throw new ArgumentException("Member ID cannot be empty.", nameof(memberId));
            }

            if(returnedAt.HasValue && returnedAt.Value < borrowedAt)
            {
                throw new ArgumentException("Returned date cannot be earlier than borrowed date.", nameof(returnedAt));
            }

            Id = id;
            BookCopyId = bookCopyId;
            MemberId = memberId;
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
