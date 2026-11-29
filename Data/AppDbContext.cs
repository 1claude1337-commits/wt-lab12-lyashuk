using Microsoft.EntityFrameworkCore;
using wt_lab12_12auth_validation_lyashuk.Models;

namespace wt_lab12_12auth_validation_lyashuk.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Player> Players => Set<Player>();
    public DbSet<User> Users => Set<User>();
}