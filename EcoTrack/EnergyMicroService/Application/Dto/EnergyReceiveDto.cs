using EnergyMicroService.Domain.Entity;

namespace EnergyMicroService.Application.Dto
{
    public class EnergyReceiveDto
    {
        public SourceType Source { get; set; }
        public decimal ConsumptionKWh { get; set; }
        public DateTime Date { get; set; }
    }
}
