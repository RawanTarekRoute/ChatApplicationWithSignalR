using Microsoft.EntityFrameworkCore;
using Route.ChatApp.Models;

namespace Route.ChatApp.Contexts
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Message> Messages { get; set; }
    }
}
