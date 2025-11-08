using Microsoft.AspNetCore.Mvc;
using Trackin.Application.DTOs;
using Trackin.Application.Services;

namespace Trackin.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MovimentoController : ControllerBase
    {
        private readonly MovimentoService _movimentoService = new();

        [HttpPost]
        public IActionResult Post([FromBody] MovimentoLeituraDTO dto)
        {
            var result = _movimentoService.RegistrarLeitura(dto);
            return Ok(result);
        }
    }
}
