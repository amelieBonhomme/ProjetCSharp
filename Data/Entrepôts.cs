using System.Collections.Generic;

/// <summary>
/// Représente un entrepôt de stockage.
/// </summary>
/// <remarks>
/// Entité correspondant à la table Entrepot du modèle de données.
/// Un entrepôt permet de stocker des produits et d'associer les commandes
/// à un lieu d'expédition.
/// </remarks>
public class Entrepot
{
    /// <summary>
    /// Identifiant unique de l'entrepôt (clé primaire).
    /// </summary>
    public int IdEntrepot { get; set; }

    /// <summary>
    /// Nom de l'entrepôt.
    /// </summary>
    public string Nom { get; set; } = "";

    /// <summary>
    /// Ville dans laquelle se situe l'entrepôt.
    /// </summary>
    public string Ville { get; set; } = "";
}

/// <summary>
/// Fournit un jeu de données fictif d'entrepôts.
/// </summary>
/// <remarks>
/// Cette classe simule un accès aux entrepôts sans utiliser
/// de base de données. Elle permet de tester la logique métier,
/// la gestion des stocks et des commandes.
/// </remarks>
public static class EntrepotRepository
{
    /// <summary>
    /// Retourne la liste des entrepôts disponibles dans le référentiel fictif.
    /// </summary>
    /// <returns>
    /// Une collection d'entrepôts créée en mémoire.
    /// </returns>
    public static List<Entrepot> GetEntrepots()
    {
        return new List<Entrepot>
        {
            new Entrepot
            {
                IdEntrepot = 1,
                Nom = "Entrepôt Nord",
                Ville = "Lille"
            },
            new Entrepot
            {
                IdEntrepot = 2,
                Nom = "Entrepôt Île-de-France",
                Ville = "Paris"
            },
            new Entrepot
            {
                IdEntrepot = 3,
                Nom = "Entrepôt Ouest",
                Ville = "Nantes"
            },
            new Entrepot
            {
                IdEntrepot = 4,
                Nom = "Entrepôt Sud",
                Ville = "Toulouse"
            },
            new Entrepot
            {
                IdEntrepot = 5,
                Nom = "Entrepôt Méditerranée",
                Ville = "Marseille"
            }
        };
    }
}