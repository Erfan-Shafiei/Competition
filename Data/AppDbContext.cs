using Competition.Models;
using Microsoft.EntityFrameworkCore;

namespace Competition.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }


        public DbSet<Registrant> Registrants { get; set; }
    }
}
