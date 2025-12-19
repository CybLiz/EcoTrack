using Microsoft.AspNetCore.Mvc;
using EnergyMicroService.Application.Dto;
using EnergyMicroService.Application.Service;

namespace EnergyMicroService.Api.Controllers
{
    [ApiController]
    [Route("api/energy")]
    public class EnergyController : ControllerBase
    {
        private readonly IService<EnergyReceiveDto, EnergySendDto> _service;

        public EnergyController(IService<EnergyReceiveDto, EnergySendDto> service)
        {
            _service = service;
        }

        // GET all
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var energies = await _service.GetAll();
            return Ok(energies);
        }

        // GET by id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var energy = await _service.GetById(id);
            if (energy == null) return NotFound();
            return Ok(energy);
        }

        // POST
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EnergyReceiveDto dto)
        {
            if (dto == null) return BadRequest();

            var created = await _service.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] EnergyReceiveDto dto)
        {
            var updated = await _service.Update(dto, id);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (!_service.Delete(id)) return NotFound();
            return NoContent();
        }
    }
}
