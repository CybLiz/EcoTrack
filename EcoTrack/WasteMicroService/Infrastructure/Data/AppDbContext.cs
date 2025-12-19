using Microsoft.EntityFrameworkCore;
using WasteMicroService.Domain.Entity;

namespace WasteMicroService.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Waste> Wastes { get; set; }
    }
}
