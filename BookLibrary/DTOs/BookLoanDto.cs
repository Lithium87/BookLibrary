
namespace BookLibrary.DTOs
{
    public class BookLoanDto
    {
        public Guid Id { get; set; }
        public Guid BookCopyId { get; set; }

        public Guid? MemberId { get; set; }
        public DateTime BorrowedAt { get; set; }
        public DateTime? ReturnedAt { get; set; }
    }
}
