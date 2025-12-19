namespace EnergyMicroService.Application.Dto
{
    public class EnergySendDto
    {
        public int Id { get; set; }
        public SourceType Source { get; set; }
        public decimal ConsumptionKWh { get; set; }
        public DateTime Date { get; set; }

    }
    public enum SourceType
    {
        Solar,
        Aolian,
        Fossil
    }

}
