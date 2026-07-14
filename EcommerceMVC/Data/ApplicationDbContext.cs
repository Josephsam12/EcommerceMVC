using Microsoft.EntityFrameworkCore;

namespace EcommerceMVC.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<EcommerceMVC.Models.Product> Products
        {
            get; set;

        }
        public DbSet<EcommerceMVC.Models.Category> Categories
        {
            get; set;
        }
    }
}
