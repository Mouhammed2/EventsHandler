using System.ComponentModel.DataAnnotations;

namespace Eventhandler.Models.DTOs.User;

public class CompleteProfileDto
{
    [Required(ErrorMessage = "Le prénom est obligatoire")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le nom est obligatoire")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le numéro de téléphone est obligatoire")]
    [Phone(ErrorMessage = "Format de téléphone invalide")]
    public string PhoneNumber { get; set; } = string.Empty;

    
    public string Address { get; set; }
    public string City { get; set; }
    public string Country { get; set; }
    [Required(ErrorMessage = "La date de naissance est obligatoire")]
    public DateTime BirthDate { get; set; }
}