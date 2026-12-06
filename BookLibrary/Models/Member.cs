
namespace BookLibrary.Models
{
    public class Member : IEntity
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public DateTime DateOfBirth { get; private set; }
        public MemberRole Role { get; private set; }
        public MemberStatus Status { get; private set; }

        internal Member(Guid id, string name, DateTime dateOfBirth, MemberRole role, MemberStatus status)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException("Id cannot be empty.", nameof(id));
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name cannot be null or empty.", nameof(name));
            }

            int age = DateTime.Today.Year - dateOfBirth.Year;

            if (dateOfBirth.Date > DateTime.Today.AddYears(-age)) age--;

            if (age < 7 || age > 70)
            {
                throw new ArgumentException("Member must be between 7 and 70 years old.", nameof(dateOfBirth));
            }

            if (!Enum.IsDefined(typeof(MemberRole), role))
            {
                throw new ArgumentException("Invalid member role.", nameof(role));
            }

            if (!Enum.IsDefined(typeof(MemberStatus), status))
            {
                throw new ArgumentException("Invalid member status.", nameof(status));
            }

            this.Id = id;
            this.Name = name;
            this.DateOfBirth = dateOfBirth;
            this.Role = role;
            this.Status = status;
        }

        public Member(string name, DateTime dateOfBirth, MemberRole role, MemberStatus status)
            :this(Guid.NewGuid(), name, dateOfBirth, role, status)
        {            
        }

        public void UpdateStatus(MemberStatus newStatus)
        {
            if (!Enum.IsDefined(typeof(MemberStatus), newStatus))
            {
                throw new ArgumentException("Invalid member status.", nameof(newStatus));
            }
            this.Status = newStatus;
        }
    }
}
