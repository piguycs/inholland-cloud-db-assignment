using Microsoft.EntityFrameworkCore;
using CollectPendingApplications.Models;

namespace CollectPendingApplications.Data;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<MortgageApplication> MortgageApplications => Set<MortgageApplication>();
}
