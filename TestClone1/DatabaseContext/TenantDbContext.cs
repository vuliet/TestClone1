ï»¿using Microsoft.EntityFrameworkCore;
using TestClone1.Models;

namespace TestClone1.DatabaseContext
{
    public class TenantDbContext : DbContext
    {
        public TenantDbContext(DbContextOptions<TenantDbContext> options) : base(options) { }

        public DbSet<Token> Tokens { get; set; }
    }
}
