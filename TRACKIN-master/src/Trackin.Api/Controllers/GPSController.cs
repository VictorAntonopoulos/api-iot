using Microsoft.AspNetCore.Mvc;
using Trackin.Application.DTOs;
using Trackin.Application.Services;

namespace Trackin.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GPSController : ControllerBase
    {
        private readonly GpsService _gpsService = new();

        [HttpPost]
        public IActionResult Post([FromBody] GpsLeituraDTO dto)
        {
            var result = _gpsService.RegistrarLeitura(dto);
            return Ok(result);
        }
    }
}
