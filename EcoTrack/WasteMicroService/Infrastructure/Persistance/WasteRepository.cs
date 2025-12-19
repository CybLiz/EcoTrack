using WasteMicroService.Domain.Entity;
using WasteMicroService.Domain.Ports;
using WasteMicroService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace WasteMicroService.Infrastructure.Persistence
{
	public class WasteRepository : IRepository<Waste>
	{
		private readonly AppDbContext _dbContext;

		public WasteRepository(AppDbContext dbContext)
		{
			_dbContext = dbContext;
		}

		public Waste GetById(int id)
		{
			return _dbContext.Wastes.FirstOrDefault(w => w.Id == id);
		}

		public List<Waste> GetAll()
		{
			return _dbContext.Wastes.ToList();
		}

		public Waste Create(Waste entity)
		{
			_dbContext.Wastes.Add(entity);
			_dbContext.SaveChanges();
			return entity;
		}

		public Waste Update(Waste entity)
		{
			var existing = GetById(entity.Id);
			if (existing == null) return null;

			_dbContext.Entry(existing).CurrentValues.SetValues(entity);
			_dbContext.SaveChanges();
			return entity;
		}

		public bool Delete(int id)
		{
			var waste = GetById(id);
			if (waste == null) return false;

			_dbContext.Wastes.Remove(waste);
			_dbContext.SaveChanges();
			return true;
		}
	}
}
