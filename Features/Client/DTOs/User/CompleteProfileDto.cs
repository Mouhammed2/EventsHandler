using System.ComponentModel.DataAnnotations;

namespace Eventhandler.Features.Client.DTOs.User;

public class CompleteProfileDto
{
    [Required(ErrorMessage = "Le prénom est requis")]
    [StringLength(50, MinimumLength = 2)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le nom est requis")]
    [StringLength(50, MinimumLength = 2)]
    public string LastName { get; set; } = string.Empty;

    [Phone]
    public string? PhoneNumber { get; set; }

    [StringLength(200)]
    public string? Address { get; set; }

    [StringLength(100)]
    public string? City { get; set; }

    [StringLength(50)]
    public string? Country { get; set; }

    [DataType(DataType.Date)]
    public DateTime? BirthDate { get; set; }
}
