using Microsoft.EntityFrameworkCore;
using SmartTicketAnalyzer.Entities;

namespace SmartTicketAnalyzer.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Represents the Tickets table in the database.
        public DbSet<Ticket> Tickets { get; set; }
    }
}
