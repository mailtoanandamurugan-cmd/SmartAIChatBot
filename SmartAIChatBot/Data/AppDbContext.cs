using Microsoft.EntityFrameworkCore;
using SmartAIChatBot.Models;

namespace SmartAIChatBot.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Users> Users { get; set; }
        public DbSet<Policy> Policies { get; set; }
    }
}
