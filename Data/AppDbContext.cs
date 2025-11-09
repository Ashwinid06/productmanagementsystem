using asp.netcorewithangular.Model;
using Microsoft.EntityFrameworkCore;

namespace asp.netcorewithangular.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        {
        }

        public DbSet<Product> Products { get; set; }
    }
    
}
