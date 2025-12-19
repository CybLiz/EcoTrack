using TransportMicroService.Domain.Entity;

namespace TransportMicroService.Application.Dto
{
    public class TransportReceiveDto
    {
        public TransportMode Mode { get; set; }
        public decimal DistanceKm { get; set; }
        public decimal EmissionFactor { get; set; }
    }
}
