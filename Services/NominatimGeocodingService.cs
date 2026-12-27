using System.Text.Json.Serialization;
using System.Globalization;
using System.Text.Json;

namespace BarberApi.Services;

public sealed class NominatimGeocodingService(
    IHttpClientFactory httpClientFactory,
    ILogger<NominatimGeocodingService> logger)
    : IGeocodingService
{
    public async Task<(double Latitude, double Longitude)?> GetCoordinatesAsync(
        string address,
        string city,
        CancellationToken cancellationToken)
    {
        var query = Uri.EscapeDataString($"{address}, {city}");
        var httpClient = httpClientFactory.CreateClient("nominatim");

        NominatimResult[]? results;
        try
        {
            results = await httpClient.GetFromJsonAsync<NominatimResult[]>(
                $"search?format=jsonv2&limit=1&q={query}",
                cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            logger.LogWarning(
                exception,
                "No se pudieron obtener coordenadas para la sucursal {Address}, {City}.",
                address,
                city);
            return null;
        }
        catch (TaskCanceledException exception)
        {
            logger.LogWarning(
                exception,
                "La geocodificación excedió el tiempo para la sucursal {Address}, {City}.",
                address,
                city);
            return null;
        }
        catch (JsonException exception)
        {
            logger.LogWarning(
                exception,
                "La respuesta de geocodificación no fue válida para la sucursal {Address}, {City}.",
                address,
                city);
            return null;
        }

        var result = results?.FirstOrDefault();
        if (result is null
            || !double.TryParse(result.Latitude, NumberStyles.Float, CultureInfo.InvariantCulture, out var latitude)
            || !double.TryParse(result.Longitude, NumberStyles.Float, CultureInfo.InvariantCulture, out var longitude))
        {
            return null;
        }

        return (latitude, longitude);
    }

    private sealed record NominatimResult(
        [property: JsonPropertyName("lat")] string Latitude,
        [property: JsonPropertyName("lon")] string Longitude);
}
