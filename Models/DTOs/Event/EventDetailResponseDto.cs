using Eventhandler.Models.DTOs.Comment;

namespace Eventhandler.Models.DTOs.Event;
public class EventDetailResponseDto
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
    public int NombrePlacesMax { get; set; }
    public int NombrePlacesReservees { get; set; }
    public int PlacesRestantes { get; set; }
    public decimal Prix { get; set; }
    public OrganisateurDto Organisateur { get; set; } = new();
    public int NombreFavoris { get; set; }
    public int NombreCommentaires { get; set; }
    public string? Categorie { get; set; }
    public string? ImageUrl { get; set; }
    public bool EstComplet { get; set; }
    public string Statut { get; set; } = string.Empty;
    public List<CommentDto>? Commentaires { get; set; }
    public DateTime DateCreation { get; set; }
    public DateTime? DateValidation { get; set; }
}

public class OrganisateurDto
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Telephone { get; set; }
}