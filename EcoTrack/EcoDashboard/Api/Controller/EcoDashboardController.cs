using Microsoft.AspNetCore.Mvc;
using EcoDashboard.Application.Dto;
using EcoDashboard.Application.Service;

namespace EcoDashboard.Api.Controller
{
    [ApiController]
    [Route("api/dashboard")]
    public class EcoDashboardController : ControllerBase
    {
        private readonly EcoDashboardServiceImp _service = new();

        [HttpGet]
        public async Task<EcoDashboardDto> Get()
        {
            return await _service.GetDashboard();
        }
    }
}
