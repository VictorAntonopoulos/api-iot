namespace Trackin.Application.DTOs
{
    public class MovimentoLeituraDTO
    {
        public bool EmMovimento { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
