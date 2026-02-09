namespace Authenticate.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string IsActive { get; set; }
        public Boolean TwoFactor { get; set; }
        public Organization Organization { get; set; } = null!;
        public int OrganizationId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
