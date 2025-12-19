using EnergyMicroService.Application.Dto;
using EnergyMicroService.Application.Service;
using EnergyMicroService.Domain.Entity;
using EnergyMicroService.Domain.Ports;

namespace EnergyMicroService.Application.Service
{
    public class EnergyServiceImpl : IService<EnergyReceiveDto, EnergySendDto>
    {
        private readonly IRepository<Energy> _repository;

        public EnergyServiceImpl(IRepository<Energy> repository)
        {
            _repository = repository;
        }

        public async Task<EnergySendDto> Create(EnergyReceiveDto receive)
        {
            return await EntityToDto(_repository.Create(DtoToEntity(receive, null)));
        }

        public bool Delete(int id)
        {
            return _repository.Delete(id);
        }

        public async Task<List<EnergySendDto>> GetAll()
        {
            var energies = _repository.GetAll();
            List<EnergySendDto> energySendDto = new();

            foreach (var energy in energies)
            {
                energySendDto.Add(await EntityToDto(energy));
            }

            return energySendDto;
        }

        public async Task<EnergySendDto> GetById(int id)
        {
            return await EntityToDto(_repository.GetById(id));
        }

        public async Task<EnergySendDto> Update(EnergyReceiveDto receive, int id)
        {
            return await EntityToDto(_repository.Update(DtoToEntity(receive, id)));
        }

        
        private Energy DtoToEntity(EnergyReceiveDto dto, int? id)
        {
            var entity = new Energy
            {
                Source = dto.Source,
                ConsumptionKWh = dto.ConsumptionKWh,
                Date = dto.Date
            };
            if (id.HasValue) entity.Id = id.Value;
            return entity;
        }

        private async Task<EnergySendDto> EntityToDto(Energy entity)
        {
            if (entity == null) return null;

            return await Task.FromResult(new EnergySendDto
            {
                Id = entity.Id,
                Source = entity.Source,
                ConsumptionKWh = entity.ConsumptionKWh,
                Date = entity.Date
            });
        }
    }
}
