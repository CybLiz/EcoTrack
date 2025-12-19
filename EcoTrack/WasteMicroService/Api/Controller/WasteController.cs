using Microsoft.AspNetCore.Mvc;
using WasteMicroService.Application.Dto;
using WasteMicroService.Application.Service;

namespace WasteMicroService.Api.Controllers
{
    [ApiController]
    [Route("api/waste")]
    public class WasteController : ControllerBase
    {
        private readonly IService<WasteReceiveDto, WasteSendDto> _service;

        public WasteController(IService<WasteReceiveDto, WasteSendDto> service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var wastes = await _service.GetAll();
            return Ok(wastes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var waste = await _service.GetById(id);
            if (waste == null) return NotFound();
            return Ok(waste);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] WasteReceiveDto dto)
        {
            var created = await _service.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] WasteReceiveDto dto)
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
