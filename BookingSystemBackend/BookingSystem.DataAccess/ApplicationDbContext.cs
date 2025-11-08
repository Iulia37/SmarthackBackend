using Microsoft.EntityFrameworkCore;
using BookingSystem.Domain.Models;

namespace BookingSystem.DataAccess
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }

        public DbSet<Space> Spaces { get; set; }
    }
}
