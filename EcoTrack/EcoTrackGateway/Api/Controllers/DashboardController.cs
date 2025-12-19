using EcoTrackGateway.Application.Dto;
using EcoTrackGateway.Rest;
using Microsoft.AspNetCore.Mvc;


namespace EcoTrackGateway.Controllers;

[ApiController]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly RestClient<EnergySendDto, object> _energyClient;
    private readonly RestClient<WasteSendDto, object> _wasteClient;
    private readonly RestClient<TransportSendDto, object> _transportClient;

    public DashboardController()
    {
        _energyClient = new RestClient<EnergySendDto, object>("http://localhost:5001/api/energy");
        _wasteClient = new RestClient<WasteSendDto, object>("http://localhost:5002/api/waste");
        _transportClient = new RestClient<TransportSendDto, object>("http://localhost:5003/api/transport");
    }

    [HttpGet]
    public async Task<EcoDashboardDto> GetDashboard()
    {
        var energies = await _energyClient.GetListRequest("");
        var wastes = await _wasteClient.GetListRequest("");
        var transports = await _transportClient.GetListRequest("");

        return new EcoDashboardDto
        {
            TotalEnergyConsumptionKWh = energies.Sum(e => e.ConsumptionKWh),
            TotalWasteKg = wastes.Sum(w => w.QuantityKg),
            TotalCO2Emission = transports.Sum(t => t.EmissionCO2)
        };
    }
}
