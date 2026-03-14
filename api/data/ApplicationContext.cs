
using api.entities;
using Microsoft.EntityFrameworkCore;

namespace api.data
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options)
        {
        }

        public DbSet<AppUser> Users { get; set; }
    }
}