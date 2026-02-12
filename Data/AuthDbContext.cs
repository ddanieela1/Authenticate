using Authenticate.Models;
using Microsoft.EntityFrameworkCore;

namespace Authenticate.Data
{
    public class AuthDbContext : DbContext
    {
        // Constructor to pass options to the base DbContext
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
        {

        }
        // DbSets for Users, Organizations, and UserOrganizations
        public DbSet<User> Users { get; set; }
        public DbSet<Organization> Organizations { get; set; }
        public DbSet<UserOrganization> UserOrganizations { get; set; }

        // Configure the many-to-many relationship between User and Organization,Ids are related
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<UserOrganization>()
                .HasKey(uo => new { uo.UserId, uo.OrganizationId });
            modelBuilder.Entity<UserOrganization>()
                .HasOne(uo => uo.User)
                .WithMany(u => u.UserOrganizations)
                .HasForeignKey(uo => uo.UserId);
            modelBuilder.Entity<UserOrganization>()
                .HasOne(uo => uo.Organization)
                .WithMany(o => o.UserOrganizations)
                .HasForeignKey(uo => uo.OrganizationId);
        }
    }
}
