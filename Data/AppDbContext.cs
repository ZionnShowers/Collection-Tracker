using Microsoft.EntityFrameworkCore;
using games_api.Models;

namespace games_api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        public DbSet<Games> Games { get; set; }
    }
}