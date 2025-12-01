using PhotoPoint.Models;
using Microsoft.EntityFrameworkCore;

namespace PhotoPoint.Data
{
    public class PhotoContext:DbContext
    {
        public PhotoContext(DbContextOptions<PhotoContext> options):base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Size> Sizes { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<SubCategory> SubCategories { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Order> Orders { get; set; }

    }
}
