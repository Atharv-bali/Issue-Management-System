using Microsoft.EntityFrameworkCore;
using TicketManagementSystem.Api.Server.Models;

namespace TicketManagementSystem.Api.Server.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Ticket> Tickets { get; set; }
    }
}