using System.ComponentModel.DataAnnotations;

namespace FilmFlow.Web.Models;

public class ActorModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Името на актьора е задължително.")]
    [StringLength(150, ErrorMessage = "Името може да е до 150 знака.")]
    public string FullName { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Въведете валиден имейл.")]
    [StringLength(200)]
    public string? Email { get; set; }

    [StringLength(30, ErrorMessage = "Телефонът може да е до 30 знака.")]
    public string? Phone { get; set; }
}

public class LocationModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Името на локацията е задължително.")]
    [StringLength(150, ErrorMessage = "Името може да е до 150 знака.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(250, ErrorMessage = "Адресът може да е до 250 знака.")]
    public string? Address { get; set; }

    [StringLength(100, ErrorMessage = "Градът може да е до 100 знака.")]
    public string? City { get; set; }

    [StringLength(30, ErrorMessage = "Телефонът може да е до 30 знака.")]
    public string? ContactPhone { get; set; }

    [StringLength(1000, ErrorMessage = "Бележките могат да са до 1000 знака.")]
    public string? Notes { get; set; }
}
