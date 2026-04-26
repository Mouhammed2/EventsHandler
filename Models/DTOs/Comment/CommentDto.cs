using System;

namespace Eventhandler.Models.DTOs.Comment;

public class CommentDto
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string Contenu { get; set; } = string.Empty;

    // Informations sur l'auteur
    public string AuteurId { get; set; } = string.Empty;
    public string AuteurNom { get; set; } = string.Empty;
    public string AuteurType { get; set; } = "CLIENT"; // CLIENT ou COMPANY

    // Note (1-5 étoiles)
    public int? Note { get; set; }

    // Date
    public DateTime DateCreation { get; set; }

    // Optionnel : si le commentaire a été modifié
    public DateTime? DateModification { get; set; }
}