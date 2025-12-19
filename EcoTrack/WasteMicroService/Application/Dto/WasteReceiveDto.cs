using WasteMicroService.Domain.Entity;

namespace WasteMicroService.Application.Dto
{
    public class WasteReceiveDto
    {
        public WasteType Type { get; set; }
        public decimal QuantityKg { get; set; }
        public decimal RecyclingRate { get; set; }
    }
}
