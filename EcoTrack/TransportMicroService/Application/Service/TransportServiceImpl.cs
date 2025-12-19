using TransportMicroService.Application.Dto;
using TransportMicroService.Application.Service;
using TransportMicroService.Domain.Ports;
using TransportMicroService.Domain.Entity;

namespace TransportMicroService.Application.Service
{
    public class TransportServiceImpl : IService<TransportReceiveDto, TransportSendDto>
    {
        private readonly IRepository<Transport> _repository;

        public TransportServiceImpl(IRepository<Transport> repository)
        {
            _repository = repository;
        }

        public async Task<TransportSendDto> Create(TransportReceiveDto receive)
        {
            return await EntityToDto(_repository.Create(DtoToEntity(receive, null)));
        }

        public async Task<TransportSendDto> Update(TransportReceiveDto receive, int id)
        {
            return await EntityToDto(_repository.Update(DtoToEntity(receive, id)));
        }

        public bool Delete(int id) => _repository.Delete(id);

        public async Task<TransportSendDto> GetById(int id)
        {
            return await EntityToDto(_repository.GetById(id));
        }

        public async Task<List<TransportSendDto>> GetAll()
        {
            var transports = _repository.GetAll();
            var list = new List<TransportSendDto>();
            foreach (var t in transports)
            {
                list.Add(await EntityToDto(t));
            }
            return list;
        }

        // Conversion DTO -> Entity
        private Transport DtoToEntity(TransportReceiveDto receive, int? id)
        {
            var transport = new Transport
            {
                Mode = receive.Mode,
                DistanceKm = receive.DistanceKm,
            };
            if (id != null) transport.Id = id.Value;
            return transport;
        }

        // Conversion Entity -> DTO
        private async Task<TransportSendDto> EntityToDto(Transport transport)
        {
            if (transport == null) return null;

            return new TransportSendDto
            {
                Id = transport.Id,
                Mode = transport.Mode,
                DistanceKm = transport.DistanceKm,
                EmissionFactor = transport.EmissionFactor,
                EmissionCO2 = transport.GetEmissionCO2()
            };
        }
    }
}
