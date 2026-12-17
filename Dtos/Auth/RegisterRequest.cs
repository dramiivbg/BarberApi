namespace BarberApi.Dtos.Auth;

public record RegisterRequest(
    [param: System.ComponentModel.DataAnnotations.Required]
    [param: System.ComponentModel.DataAnnotations.StringLength(256, MinimumLength = 3)]
    string UserName,

    [param: System.ComponentModel.DataAnnotations.Required]
    [param: System.ComponentModel.DataAnnotations.EmailAddress]
    [param: System.ComponentModel.DataAnnotations.StringLength(256)]
    string Email,

    [param: System.ComponentModel.DataAnnotations.Required]
    [param: System.ComponentModel.DataAnnotations.Phone]
    [param: System.ComponentModel.DataAnnotations.StringLength(20, MinimumLength = 7)]
    string PhoneNumber,

    [param: System.ComponentModel.DataAnnotations.Required]
    [param: System.ComponentModel.DataAnnotations.StringLength(128, MinimumLength = 8)]
    string Password,

    [param: System.ComponentModel.DataAnnotations.Required]
    string ConfirmPassword);
