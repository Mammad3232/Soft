using Bilet17.Models;
using Microsoft.EntityFrameworkCore;

namespace Bilet17.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

      public DbSet<Products> products {  get; set; }
    }
}
