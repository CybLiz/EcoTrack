using EcoDashboard.Application.Dto;
using EcoDashboard.Rest;
using EnergyMicroService.Application.Dto;
using WasteMicroService.Application.Dto;
using TransportMicroService.Application.Dto;

namespace EcoDashboard.Application.Service
{
    public class EcoDashboardServiceImp
    {
        private readonly RestClient<EnergySendDto> _energyClient;
        private readonly RestClient<WasteSendDto> _wasteClient;
        private readonly RestClient<TransportSendDto> _transportClient;

        public EcoDashboardServiceImp()
        {
            _energyClient = new RestClient<EnergySendDto>("http://localhost:5001/api/energy");
            _wasteClient = new RestClient<WasteSendDto>("http://localhost:5002/api/waste");
            _transportClient = new RestClient<TransportSendDto>("http://localhost:5003/api/transport");
        }

        public async Task<EcoDashboardDto> GetDashboard()
        {
            var energies = await _energyClient.GetListRequest("");
            var wastes = await _wasteClient.GetListRequest("");
            var transports = await _transportClient.GetListRequest("");

            var totalEnergy = energies.Sum(e => e.ConsumptionKWh);
            var totalWaste = wastes.Sum(w => w.QuantityKg);
            var totalCO2 = transports.Sum(t => t.EmissionCO2);

            return new EcoDashboardDto
            {
                TotalEnergyConsumptionKWh = totalEnergy,
                TotalWasteKg = totalWaste,
                TotalCO2Emission = totalCO2
            };
        }
    }
}
