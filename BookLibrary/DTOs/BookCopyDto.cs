
namespace BookLibrary.DTOs
{
    public class BookCopyDto
    {
        public Guid Id { get; set; }
        public Guid BookId { get; set; }
        public bool Available { get; set; }
    }
}
