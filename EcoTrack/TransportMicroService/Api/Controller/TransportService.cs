using Microsoft.AspNetCore.Mvc;
using TransportMicroService.Application.Dto;
using TransportMicroService.Application.Service;

namespace TransportMicroService.Api.Controllers
{
    [ApiController]
    [Route("api/transport")]
    public class TransportController : ControllerBase
    {
        private readonly IService<TransportReceiveDto, TransportSendDto> _service;

        public TransportController(IService<TransportReceiveDto, TransportSendDto> service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAll());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _service.GetById(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpGet("{id}/emission")]
        public async Task<IActionResult> GetEmission(int id)
        {
            var item = await _service.GetById(id);
            if (item == null) return NotFound();
            return Ok(item.EmissionCO2);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TransportReceiveDto dto)
        {
            var created = await _service.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TransportReceiveDto dto)
        {
            var updated = await _service.Update(dto, id);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (!_service.Delete(id)) return NotFound();
            return NoContent();
        }
    }
}
