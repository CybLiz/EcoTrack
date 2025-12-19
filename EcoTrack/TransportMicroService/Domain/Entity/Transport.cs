namespace TransportMicroService.Domain.Entity
{
    public class Transport
    {
        public int Id { get; set; }
        public TransportMode Mode { get; set; }
        public decimal DistanceKm { get; set; }

        // Emission Factor by mode
        public decimal EmissionFactor
        {
            get
            {
                decimal factor;
                switch (Mode)
                {
                    case TransportMode.Car:
                        factor = 120;
                        break;
                    case TransportMode.Bus:
                        factor = 80;
                        break;
                    case TransportMode.Train:
                        factor = 30;
                        break;
                    case TransportMode.Bike:
                        factor = 0;
                        break;
                    default:
                        factor = 0;
                        break;
                }
                return factor;
            }
        }

        // Emissions CO2
        public decimal GetEmissionCO2()
        {
            return DistanceKm * EmissionFactor;
        }
    }

    public enum TransportMode
    {
        Car,
        Bus,
        Train,
        Bike
    }
}
