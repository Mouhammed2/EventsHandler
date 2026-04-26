using System.ComponentModel.DataAnnotations;

namespace Eventhandler.Models.DTOs.Event;

public class CreateEventRequestDto
{
    [Required(ErrorMessage = "Le titre est obligatoire")]
    [MaxLength(200)]
    public string Titre { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "La date de début est obligatoire")]
    public DateTime DateDebut { get; set; }

    public DateTime? DateFin { get; set; }

    [Required(ErrorMessage = "Le lieu est obligatoire")]
    [MaxLength(500)]
    public string Lieu { get; set; } = string.Empty;

    public string? AdresseExacte { get; set; }

    // AJOUT : Coordonnées GPS pour la carte
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }

    [Range(1, 1000, ErrorMessage = "Le nombre de places doit être entre 1 et 1000")]
    public int NombrePlacesMax { get; set; } = 50;

    // AJOUT : Prix de l'événement
    [Range(0, 10000, ErrorMessage = "Le prix doit être positif")]
    public decimal Prix { get; set; } = 0;

    public string? Categorie { get; set; }

    public string? ImageUrl { get; set; }

    // AJOUT : CompanyId (obligatoire car lié à une entreprise)
    [Required(ErrorMessage = "L'ID de l'entreprise est obligatoire")]
    public int CompanyId { get; set; }
}