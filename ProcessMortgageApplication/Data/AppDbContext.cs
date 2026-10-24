using Microsoft.EntityFrameworkCore;
using ProcessMortgageApplication.Models;

namespace ProcessMortgageApplication.Data;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<MortgageApplication> MortgageApplications => Set<MortgageApplication>();
    public DbSet<House> Houses => Set<House>();
    public DbSet<MortgageApplicationResult> MortgageApplicationResults => Set<MortgageApplicationResult>();
}
