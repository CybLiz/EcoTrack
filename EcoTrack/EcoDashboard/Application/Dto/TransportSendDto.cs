namespace TransportMicroService.Application.Dto
{
    public class TransportSendDto
    {
        public int Id { get; set; }
        public TransportMode Mode { get; set; }
        public decimal DistanceKm { get; set; }
        public decimal EmissionFactor { get; set; }
        public decimal EmissionCO2 { get; set; }
    }
    public enum TransportMode
    {
        Car,
        Bus,
        Train,
        Bike
    }
}
