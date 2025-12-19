using EnergyMicroService.Domain.Entity;
using EnergyMicroService.Domain.Ports;
using EnergyMicroService.Infrastructure.Data;
using EnergyMicroService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EnergyMicroService.Infrastructure.Persistence
{
    public class EnergyRepository : IRepository<Energy>
    {
        private readonly AppDbContext _context;

        public EnergyRepository(AppDbContext context)
        {
            _context = context;
        }

        public Energy Create(Energy entity)
        {
            _context.Energies.Add(entity);
            _context.SaveChanges();
            return entity;
        }

        public bool Delete(int id)
        {
            var energy = _context.Energies.Find(id);
            if (energy == null) return false;

            _context.Energies.Remove(energy);
            _context.SaveChanges();
            return true;
        }

        public List<Energy> GetAll()
        {
            return _context.Energies.ToList();
        }

        public Energy GetById(int id)
        {
            return _context.Energies.Find(id);
        }

        public Energy Update(Energy entity)
        {
            var existing = _context.Energies.Find(entity.Id);
            if (existing == null) return null;

            _context.Entry(existing).CurrentValues.SetValues(entity);
            _context.SaveChanges();
            return entity;
        }
    }
}
