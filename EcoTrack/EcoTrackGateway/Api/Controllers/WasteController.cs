using EcoTrackGateway.Rest;
using Microsoft.AspNetCore.Mvc;
using EcoTrackGateway.Application.Dto;

namespace EcoTrackGateway.Controllers;

[ApiController]
[Route("api/wastes")]
public class WasteController : ControllerBase
{
    private readonly RestClient<WasteSendDto, WasteReceiveDto> _restClient;

    public WasteController()
    {
        _restClient = new RestClient<WasteSendDto, WasteReceiveDto>(
            "http://localhost:5002/api/waste"
        );
    }

    [HttpGet]
    public async Task<List<WasteSendDto>> GetAll()
    {
        return await _restClient.GetListRequest("");
    }

    [HttpGet("{id}")]
    public async Task<WasteSendDto> GetById(int id)
    {
        return await _restClient.GetRequest($"/{id}");
    }

    [HttpPost]
    public async Task<WasteSendDto> Create([FromBody] WasteReceiveDto dto)
    {
        return await _restClient.PostRequest("", dto);
    }

    [HttpDelete("{id}")]
    public async Task Delete(int id)
    {
        await _restClient.DeleteRequest($"/{id}");
    }
}
