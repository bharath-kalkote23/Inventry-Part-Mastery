
using InventoryPartMastery.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryPartMastery.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Part> Parts => Set<Part>();
}
