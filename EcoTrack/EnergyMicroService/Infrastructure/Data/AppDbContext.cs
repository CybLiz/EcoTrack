using Microsoft.EntityFrameworkCore;
using EnergyMicroService.Domain.Entity;

namespace EnergyMicroService.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Energy> Energies { get; set; }
    }
}
