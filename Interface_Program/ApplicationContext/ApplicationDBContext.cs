using Interface_Program.Model;
using Microsoft.EntityFrameworkCore;

namespace Interface_Program.ApplicationContext
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options) { 
        
        }

        public DbSet<Product> tbl_Product { get; set; }
    }
}
