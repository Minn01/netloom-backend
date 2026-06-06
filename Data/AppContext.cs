using Microsoft.EntityFrameworkCore;
using netloom_backend.Models;

namespace netloom_backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Link> Links => Set<Link>();
}