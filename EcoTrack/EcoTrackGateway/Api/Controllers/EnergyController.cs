using EcoTrackGateway.Rest;
using Microsoft.AspNetCore.Mvc;
using EcoTrackGateway.Application.Dto;


/*_energyClient = new RestClient<EnergySendDto>("http://localhost:5001/api/energy");
_wasteClient = new RestClient<WasteSendDto>("http://localhost:5002/api/waste");
_transportClient = new RestClient<TransportSendDto>("http://localhost:5003/api/transport");*/

namespace EcoTrackGateway.Controllers;

[ApiController]
[Route("api/energies")]
public class EnergyController : ControllerBase
{
    private readonly RestClient<EnergySendDto, EnergyReceiveDto> _restClient;

    public EnergyController()
    {
        _restClient = new RestClient<EnergySendDto, EnergyReceiveDto>(
            "http://localhost:5001/api/energy"
        );
    }

    [HttpGet]
    public async Task<List<EnergySendDto>> GetAll()
    {
        return await _restClient.GetListRequest("");
    }

    [HttpGet("{id}")]
    public async Task<EnergySendDto> GetById(int id)
    {
        return await _restClient.GetRequest($"/{id}");
    }

    [HttpPost]
    public async Task<EnergySendDto> Create([FromBody] EnergyReceiveDto dto)
    {
        return await _restClient.PostRequest("", dto);
    }

    [HttpDelete("{id}")]
    public async Task Delete(int id)
    {
        await _restClient.DeleteRequest($"/{id}");
    }
}
