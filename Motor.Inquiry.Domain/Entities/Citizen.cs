using Motor.Inquiry.Domain.Enums;

namespace Motor.Inquiry.Domain.Entities
{
    public class Citizen
    {
        public Guid Id { get; set; }
        public string NationalId { get; set; } = String.Empty;
        public DateTime DateOfBirth { get; set; }
        public string FullName { get; set; } = string.Empty;
        public GenderOptions Gender { get; set; }
        public string Nationality { get; set; } = string.Empty;

        public DateTime LastUpdateDate { get; set; } = DateTime.UtcNow;

        public ICollection<Address> Addresses { get; set; } = [];
    }
}
