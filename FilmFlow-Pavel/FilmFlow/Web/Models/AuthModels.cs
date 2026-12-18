using System.ComponentModel.DataAnnotations;

namespace FilmFlow.Web.Models;

public class RegisterModel
{
    [Required(ErrorMessage = "Имейлът е задължителен.")]
    [EmailAddress(ErrorMessage = "Въведете валиден имейл.")]
    [StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Паролата е задължителна.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Паролата трябва да е между 8 и 100 знака.")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Името е задължително.")]
    [StringLength(100, ErrorMessage = "Името може да е до 100 знака.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Фамилията е задължителна.")]
    [StringLength(100, ErrorMessage = "Фамилията може да е до 100 знака.")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Изберете роля.")]
    public string Role { get; set; } = "CrewMember";
}

public class LoginModel
{
    [Required(ErrorMessage = "Имейлът е задължителен.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Паролата е задължителна.")]
    public string Password { get; set; } = string.Empty;
}

public class UserModel
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string[] Roles { get; set; } = Array.Empty<string>();
}
