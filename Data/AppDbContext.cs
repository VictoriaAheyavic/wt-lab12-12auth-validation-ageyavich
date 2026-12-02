using Microsoft.EntityFrameworkCore;
using wt_lab5_5razor_ageyavich.Models;

namespace wt_lab5_5razor_ageyavich.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<User> Users => Set<User>();
}
