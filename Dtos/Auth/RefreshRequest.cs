namespace BarberApi.Dtos.Auth;

public record RefreshRequest(
    [param: System.ComponentModel.DataAnnotations.Required]
    string RefreshToken);
