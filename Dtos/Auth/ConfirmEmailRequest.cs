namespace BarberApi.Dtos.Auth;

public record ConfirmEmailRequest(
    [param: System.ComponentModel.DataAnnotations.Required]
    string UserId,

    [param: System.ComponentModel.DataAnnotations.Required]
    string Token);
