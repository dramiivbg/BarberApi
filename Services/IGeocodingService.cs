namespace BarberApi.Services;

public interface IGeocodingService
{
    Task<(double Latitude, double Longitude, bool IsApproximate)?> GetCoordinatesAsync(
        string address,
        string city,
        CancellationToken cancellationToken,
        string country = "Colombia" 
        );
}
