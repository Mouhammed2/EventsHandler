namespace Eventhandler.Models.DTOs.Event;

public class EventResponseDto
{
    public int Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime DateDebut { get; set; }
    public DateTime? DateFin { get; set; }
    public string Lieu { get; set; } = string.Empty;
    public string? AdresseExacte { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public int PlacesDisponibles { get; set; }
    public int NombrePlacesTotal { get; set; }
    public string Organisateur { get; set; } = string.Empty;
    public int OrganisateurId { get; set; }
    public string? ImageUrl { get; set; }
    public bool EstComplet { get; set; }
    public string? Categorie { get; set; }
    public string Statut { get; set; } = string.Empty;
    public decimal Prix { get; set; }
    public DateTime DateCreation { get; set; }
    public int NombreFavoris { get; set; }
    public int NombreCommentaires { get; set; }
}