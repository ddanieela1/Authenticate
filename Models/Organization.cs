namespace Authenticate.Models
{
    public class Organization
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
