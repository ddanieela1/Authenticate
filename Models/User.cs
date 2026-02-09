namespace Authenticate.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public bool IsActive { get; set; }
        public bool TwoFactor { get; set; }
        public ICollection<UserOrganization> UserOrganizations { get; set; } = new List<UserOrganization>();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
