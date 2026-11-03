using BookLibrary.DTOs;
using BookLibrary.Models;

namespace BookLibrary.Factories
{
    internal class MemberFactory : IFactory<Member, MemberDto>
    {
        public Member Create(MemberDto dto)
        {
            return new Member(dto.Name, dto.DateOfBirth, dto.Role, dto.Status);
        }

        public Member Reconstitute(MemberDto dto)
        {
            return new Member(dto.Id, dto.Name, dto.DateOfBirth, dto.Role, dto.Status);
        }
    }
}
