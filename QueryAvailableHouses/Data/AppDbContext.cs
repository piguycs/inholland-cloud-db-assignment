using Microsoft.EntityFrameworkCore;
using QueryAvailableHouses.Models;

namespace QueryAvailableHouses.Data;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<House> Houses => Set<House>();
}
