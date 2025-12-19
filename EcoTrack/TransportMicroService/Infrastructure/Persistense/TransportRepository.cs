using TransportMicroService.Infrastructure.Data;
using TransportMicroService.Domain.Entity;
using TransportMicroService.Domain.Ports;
using Microsoft.EntityFrameworkCore;

namespace TransportMicroService.Infrastructure.Persistense
{
    public class TransportRepository : IRepository<Transport>
    {
        private readonly AppDbContext _dbContext;

        public TransportRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Transport GetById(int id)
        {
            return _dbContext.Transports.FirstOrDefault(t => t.Id == id);
        }

        public List<Transport> GetAll()
        {
            return _dbContext.Transports.ToList();
        }

        public Transport Create(Transport entity)
        {
            _dbContext.Transports.Add(entity);
            _dbContext.SaveChanges();
            return entity;
        }

        public Transport Update(Transport entity)
        {
            var existing = GetById(entity.Id);
            if (existing == null) return null;

            _dbContext.Entry(existing).CurrentValues.SetValues(entity);
            _dbContext.SaveChanges();
            return entity;
        }

        public bool Delete(int id)
        {
            var transport = GetById(id);
            if (transport == null) return false;

            _dbContext.Transports.Remove(transport);
            _dbContext.SaveChanges();
            return true;
        }
    }
}
