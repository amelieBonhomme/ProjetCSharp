using System.Collections.Generic;

/// <summary>
/// Représente une catégorie de produits.
/// </summary>
/// <remarks>
/// Entité correspondant à la table Categorie du modèle de données.
/// Une catégorie permet de regrouper plusieurs produits partageant le même domaine d'activité.
/// </remarks>
public class Categorie
{
    /// <summary>
    /// Identifiant unique de la catégorie (clé primaire).
    /// </summary>
    public int IdCategorie { get; set; }

    /// <summary>
    /// Nom de la catégorie.
    /// </summary>
    public string Nom { get; set; } = "";
}

/// <summary>
/// Fournit un jeu de données fictif de catégories.
/// </summary>
/// <remarks>
/// Cette classe simule un accès aux catégories sans utiliser
/// de base de données. Elle permet de tester la logique métier,
/// les filtres de recherche et les relations entre catégories et produits.
/// </remarks>
public static class CategorieRepository
{
    /// <summary>
    /// Retourne la liste des catégories disponibles dans le référentiel fictif.
    /// </summary>
    /// <returns>
    /// Une collection de catégories créée en mémoire.
    /// </returns>
    public static List<Categorie> GetCategories()
    {
        return new List<Categorie>
        {
            new Categorie
            {
                IdCategorie = 1,
                Nom = "Informatique"
            },
            new Categorie
            {
                IdCategorie = 2,
                Nom = "Électroménager"
            },
            new Categorie
            {
                IdCategorie = 3,
                Nom = "Mobilier"
            },
            new Categorie
            {
                IdCategorie = 4,
                Nom = "Téléphonie"
            },
            new Categorie
            {
                IdCategorie = 5,
                Nom = "Gaming"
            }
        };
    }
}
