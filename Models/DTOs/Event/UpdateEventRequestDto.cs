using System.ComponentModel.DataAnnotations;

namespace Eventhandler.Models.DTOs.Event;

public class UpdateEventRequestDto
{
    [MaxLength(200)]
    public string? Titre { get; set; }

    [MaxLength(2000)]
    public string? Description { get; set; }

    public DateTime? DateDebut { get; set; }

    public DateTime? DateFin { get; set; }

    [MaxLength(500)]
    public string? Lieu { get; set; }

    public string? AdresseExacte { get; set; }

    [Range(1, 1000)]
    public int? NombrePlacesMax { get; set; }

    public string? Statut { get; set; }

    public string? Categorie { get; set; }

    public string? ImageUrl { get; set; }
}