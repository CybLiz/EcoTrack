namespace EnergyMicroService.Domain.Entity
{
    public class Energy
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
