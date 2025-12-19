using WasteMicroService.Application.Dto;
using WasteMicroService.Application.Service;
using WasteMicroService.Domain.Entity;
using WasteMicroService.Domain.Ports;

namespace WasteMicroService.Application.Service
{
    public class WasteServiceImpl : IService<WasteReceiveDto, WasteSendDto>
    {
        private readonly IRepository<Waste> _repository;

        public WasteServiceImpl(IRepository<Waste> repository)
        {
            _repository = repository;
        }

        public async Task<WasteSendDto> Create(WasteReceiveDto receive)
        {
            return await EntityToDto(_repository.Create(DtoToEntity(receive, null)));
        }

        public async Task<WasteSendDto> Update(WasteReceiveDto receive, int id)
        {
            return await EntityToDto(_repository.Update(DtoToEntity(receive, id)));
        }

        public bool Delete(int id)
        {
            return _repository.Delete(id);
        }

        public async Task<WasteSendDto> GetById(int id)
        {
            return await EntityToDto(_repository.GetById(id));
        }

        public async Task<List<WasteSendDto>> GetAll()
        {
            var wastes = _repository.GetAll();
            var result = new List<WasteSendDto>();
            foreach (var waste in wastes)
            {
                result.Add(await EntityToDto(waste));
            }
            return result;
        }

        // Conversion DTO → Entity
        private Waste DtoToEntity(WasteReceiveDto receive, int? id)
        {
            var waste = new Waste
            {
                Type = receive.Type,
                QuantityKg = receive.QuantityKg,
                RecyclingRate = receive.RecyclingRate
            };
            if (id.HasValue) waste.Id = id.Value;
            return waste;
        }

        // Conversion Entity → DTO
        private async Task<WasteSendDto> EntityToDto(Waste waste)
        {
            if (waste == null) return null;

            return new WasteSendDto
            {
                Id = waste.Id,
                Type = waste.Type,
                QuantityKg = waste.QuantityKg,
                RecyclingRate = waste.RecyclingRate
            };
        }
    }
}
