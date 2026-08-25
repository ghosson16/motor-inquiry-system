using Motor.Inquiry.Domain.Enums;

namespace Motor.Inquiry.Domain.Entities
{
    public class Citizen
    {
        public Guid Id { get; set; }
        public string NationalId { get; set; } = String.Empty;
        public DateOnly DateOfBirth { get; set; }
        public string FullName { get; set; } = string.Empty;
        public GenderOptions Gender { get; set; }
        public string Nationality { get; set; } = string.Empty;


        public ICollection<Address> Addresses { get; set; } = [];
    }
}
