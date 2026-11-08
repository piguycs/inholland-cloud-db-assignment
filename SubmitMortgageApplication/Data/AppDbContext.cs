using Microsoft.EntityFrameworkCore;
using SubmitMortgageApplication.Models;

namespace SubmitMortgageApplication.Data;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<MortgageApplication> MortgageApplications => Set<MortgageApplication>();
}
