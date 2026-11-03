using BookLibrary.Models;

namespace BookLibrary.DTOs
{
    public class MemberDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTime DateOfBirth { get; set; }
        public MemberRole Role { get; set; }
        public MemberStatus Status { get; set; }

    }
}
