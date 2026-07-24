using BankTop.Models;
using Microsoft.EntityFrameworkCore;

namespace BankTop.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<BankAccount> Accounts { get; set; }
    }
}
