using Microsoft.EntityFrameworkCore;
using TradeNotes.Models;

namespace TradeNotes.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Trade> Trades { get; set; }
        public DbSet<ChartImage> ChartImages { get; set; }

        // No OnModelCreating needed - EF Core will use data annotations
    }
}