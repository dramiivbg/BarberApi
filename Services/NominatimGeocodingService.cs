using System.Text.Json.Serialization;
using System.Globalization;
using System.Text.Json;

namespace BarberApi.Services;

public sealed class NominatimGeocodingService(
    IHttpClientFactory httpClientFactory,
    ILogger<NominatimGeocodingService> logger)
    : IGeocodingService
{
    public async Task<(double Latitude, double Longitude, bool IsApproximate)?> GetCoordinatesAsync(
        string address,
        string city,                      // "Cali, Valle del Cauca"
        CancellationToken cancellationToken,
        string country = "Colombia"
        )
    {
        var httpClient = httpClientFactory.CreateClient("nominatim");

        var cityParts = city.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        var cityName = cityParts.ElementAtOrDefault(0) ?? "";
        var state = cityParts.ElementAtOrDefault(1);

        // 1. Dirección completa; 2. solo la vía (lo que va antes del '#')
        var fullStreet = address.Trim();
        var mainStreet = fullStreet.Split('#')[0].Trim();
        string[] streets = [.. new[] { fullStreet, mainStreet }
        .Where(s => s.Length > 0)
        .Distinct()];

        try
        {
            for (var i = 0; i < streets.Length; i++)
            {
                // Límite del servidor público: 1 petición por segundo
                if (i > 0)
                    await Task.Delay(1100, cancellationToken);

                var url = $"search?format=jsonv2&limit=1&countrycodes=co" +
                          $"&street={Uri.EscapeDataString(streets[i])}" +
                          $"&city={Uri.EscapeDataString(cityName)}" +
                          $"&country={Uri.EscapeDataString(country)}";

                if (state is not null)
                    url += $"&state={Uri.EscapeDataString(state)}";

                var results = await httpClient.GetFromJsonAsync<NominatimResult[]>(url, cancellationToken);
                var result = results?.FirstOrDefault();

                if (result is not null
                    && double.TryParse(result.Latitude, NumberStyles.Float, CultureInfo.InvariantCulture, out var latitude)
                    && double.TryParse(result.Longitude, NumberStyles.Float, CultureInfo.InvariantCulture, out var longitude))
                {
                    return (latitude, longitude, streets[i] != fullStreet);
                }
            }

            logger.LogWarning("Sin resultados para {Address}, {City}.", address, city);
        }
        catch (Exception exception) when (
            exception is HttpRequestException or JsonException
            || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
        {
            logger.LogWarning(exception, "Falló la geocodificación de {Address}, {City}.", address, city);
        }

        return null;
    }

    private sealed record NominatimResult(
        [property: JsonPropertyName("lat")] string Latitude,
        [property: JsonPropertyName("lon")] string Longitude);
}
