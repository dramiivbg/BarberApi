namespace BarberApi.Services;

public interface IGeocodingService
{
    Task<(double Latitude, double Longitude)?> GetCoordinatesAsync(
        string address,
        string city,
        CancellationToken cancellationToken);
}
