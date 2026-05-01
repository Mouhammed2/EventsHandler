namespace Eventhandler.Features.Company.DTOs
{
    public class UpdateCompanyProfileDto
    {
        public string? CompanyName { get; set; }
        public string? Siret { get; set; }
        public string? VatNumber { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }
        public string? Website { get; set; }
        public string? LogoUrl { get; set; }
        public string? Description { get; set; }
    }
}
