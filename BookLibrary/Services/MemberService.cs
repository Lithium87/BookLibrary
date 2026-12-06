
using BookLibrary.DTOs;
using BookLibrary.Factories;
using BookLibrary.Models;

namespace BookLibrary.Services
{
    public class MemberService
    {
        private readonly List<Member> _members;
        private readonly IStorage<Member> _memberStorage;
        private readonly IFactory<Member, MemberDto> _memberFactory;

        public MemberService(IStorage<Member> memberStorage, IFactory<Member, MemberDto> memberFactory)
        {
            _memberStorage = memberStorage;
            _memberFactory = memberFactory;

            _members = _memberStorage.Load().ToList();
        }

        public void AddMember(Member member)
        {
            if (member is null)
            {
                throw new ArgumentNullException(nameof(member), "Member cannot be null.");
            }
            if (_members.Any(m => m.Id == member.Id))
            {
                throw new InvalidOperationException($"A member with Id {member.Id} already exists.");
            }
            _members.Add(member);
        }

        public void SaveMembers()
        {
            _memberStorage.Save(_members);
        }

        public Member? FindMemberById(Guid memberId)
        {
            if(memberId == Guid.Empty)
            {
                throw new ArgumentException("Member ID cannot be empty.", nameof(memberId));
            }

            return _members.SingleOrDefault(m => m.Id == memberId);
        }

        public IReadOnlyList<Member> GetAllMembers()
        {
            return _members.ToList();
        }

        public void RemoveMember(Guid memberId)
        {
            var member = FindMemberById(memberId);
            if (member is null)
            {
                throw new InvalidOperationException($"No member found with Id {memberId}.");
            }
            _members.Remove(member);
        }

        public void UpdateMemberStatus(Guid memberId, MemberStatus newStatus)
        {
            Member? member = FindMemberById(memberId);

            if (member is null)
            {
                throw new InvalidOperationException($"No member found with Id {memberId}.");
            }

            member.UpdateStatus(newStatus);
        }
    }
}
