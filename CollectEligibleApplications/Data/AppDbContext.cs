using CollectEligibleApplications.Models;
using Microsoft.EntityFrameworkCore;

namespace CollectEligibleApplications.Data;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<MortgageApplicationResult> MortgageApplicationResults => Set<MortgageApplicationResult>();
}
