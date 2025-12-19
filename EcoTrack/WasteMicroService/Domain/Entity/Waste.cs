namespace WasteMicroService.Domain.Entity
{
    public class Waste
    {
        public int Id { get; set; }
        public WasteType Type { get; set; }
        public decimal QuantityKg { get; set; }
        public decimal RecyclingRate { get; set; }
    }

    public enum WasteType
    {
        Paper,
        Organic,
        Plastic
    }
}
