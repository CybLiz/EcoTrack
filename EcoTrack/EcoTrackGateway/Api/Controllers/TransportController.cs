using EcoTrackGateway.Rest;
using Microsoft.AspNetCore.Mvc;
using EcoTrackGateway.Application.Dto;

namespace EcoTrackGateway.Controllers;

[ApiController]
[Route("api/transports")]
public class TransportController : ControllerBase
{
	private readonly RestClient<TransportSendDto, TransportReceiveDto> _restClient;

	public TransportController()
	{
		_restClient = new RestClient<TransportSendDto, TransportReceiveDto>(
			"http://localhost:5003/api/transport"
		);
	}

	[HttpGet]
	public async Task<List<TransportSendDto>> GetAll()
	{
		return await _restClient.GetListRequest("");
	}

	[HttpGet("{id}")]
	public async Task<TransportSendDto> GetById(int id)
	{
		return await _restClient.GetRequest($"/{id}");
	}

	[HttpPost]
	public async Task<TransportSendDto> Create([FromBody] TransportReceiveDto dto)
	{
		return await _restClient.PostRequest("", dto);
	}

	[HttpDelete("{id}")]
	public async Task Delete(int id)
	{
		await _restClient.DeleteRequest($"/{id}");
	}
}
