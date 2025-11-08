using Trackin.Application.DTOs;
using Trackin.Application.Common;

namespace Trackin.Application.Services
{
    public class GpsService
    {
        public ServiceResponse<GpsLeituraDTO> RegistrarLeitura(GpsLeituraDTO dto)
        {
            return new ServiceResponse<GpsLeituraDTO>
            {
                Data = dto,                       // antes era "Dados"
                Success = true,                   // antes era "Sucesso"
                Message = "Leitura de GPS registrada com sucesso" // antes era "Mensagem"
            };
        }
    }
}
