using Microsoft.EntityFrameworkCore;
using wt_lab8_8razor_postgresql_besman.Models;

namespace wt_lab8_8razor_postgresql_besman.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<BankAccount> BankAccounts { get; set; }
}