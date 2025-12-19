using Microsoft.EntityFrameworkCore;
using TransportMicroService.Domain.Entity;

namespace TransportMicroService.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Transport> Transports { get; set; }
    }
}
