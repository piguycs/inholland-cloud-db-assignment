using EmailSender.Models;
using Microsoft.EntityFrameworkCore;

namespace EmailSender.Data;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<House> Houses => Set<House>();
    public DbSet<MortgageApplication> MortgageApplications => Set<MortgageApplication>();
    public DbSet<MortgageApplicationResult> MortgageApplicationResults => Set<MortgageApplicationResult>();
}
