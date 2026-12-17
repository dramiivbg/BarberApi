namespace BarberApi.Dtos.Auth;

public record LoginRequest(
    [param: System.ComponentModel.DataAnnotations.Required]
    [param: System.ComponentModel.DataAnnotations.EmailAddress]
    [param: System.ComponentModel.DataAnnotations.StringLength(256)]
    string Email,

    [param: System.ComponentModel.DataAnnotations.Required]
    [param: System.ComponentModel.DataAnnotations.StringLength(128)]
    string Password);
