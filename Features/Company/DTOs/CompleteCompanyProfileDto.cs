using System.ComponentModel.DataAnnotations;

namespace Eventhandler.Features.Company.DTOs
{
    public class CompleteCompanyProfileDto
    {
        [Required(ErrorMessage = "Le nom de l'entreprise est requis")]
        [StringLength(200, MinimumLength = 2)]
        public string CompanyName { get; set; } = string.Empty;

        [StringLength(14)]
        public string? Siret { get; set; }

        [StringLength(20)]
        public string? VatNumber { get; set; }

        [EmailAddress]
        [StringLength(255)]
        public string? Email { get; set; }

        [Phone]
        [StringLength(50)]
        public string? Phone { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(20)]
        public string? PostalCode { get; set; }

        [StringLength(100)]
        public string? Country { get; set; }

        [StringLength(255)]
        public string? Website { get; set; }

        [StringLength(500)]
        public string? LogoUrl { get; set; }

        [StringLength(2000)]
        public string? Description { get; set; }
    }
}
