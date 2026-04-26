using System.ComponentModel.DataAnnotations;

namespace Eventhandler.Features.Client.DTOs.User;

public class UpdateProfileDto
{
    [StringLength(50, MinimumLength = 2)]
    public string? FirstName { get; set; }

    [StringLength(50, MinimumLength = 2)]
    public string? LastName { get; set; }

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
