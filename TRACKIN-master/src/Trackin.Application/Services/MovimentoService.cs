using Trackin.Application.DTOs;
using Trackin.Application.Common;

namespace Trackin.Application.Services
{
    public class MovimentoService
    {
        public ServiceResponse<MovimentoLeituraDTO> RegistrarLeitura(MovimentoLeituraDTO dto)
        {
            return new ServiceResponse<MovimentoLeituraDTO>
            {
                Data = dto,
                Success = true,
                Message = "Leitura de Movimento registrada com sucesso"
            };
        }
    }
}
