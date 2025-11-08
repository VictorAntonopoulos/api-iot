namespace Trackin.Application.DTOs
{
    public class GpsLeituraDTO
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
