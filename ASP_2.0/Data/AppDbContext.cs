using ASP_2._0.Models;
using Microsoft.EntityFrameworkCore;
using ProductCQRS.Model;

namespace ProductCQRS.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<Product> Products => Set<Product>();


    }
}