using System.Collections.Generic;

/// <summary>
/// Représente un produit commercialisé par l'entreprise.
/// </summary>
/// <remarks>
/// Entité métier correspondant à la table Produit du modèle de données.
/// Chaque produit possède un prix, un taux de rentabilité et est rattaché à une catégorie.
/// </remarks>
public class Produit
{
    /// <summary>
    /// Identifiant unique du produit (clé primaire).
    /// </summary>
    public int IdProduit { get; set; }

    /// <summary>
    /// Prix de vente du produit.
    /// </summary>
    public decimal Prix { get; set; }

    /// <summary>
    /// Taux de rentabilité du produit exprimé en pourcentage.
    /// </summary>
    public decimal Rentabilite { get; set; }

    /// <summary>
    /// Nom commercial du produit.
    /// </summary>
    public string Nom { get; set; } = "";

    /// <summary>
    /// Identifiant de la catégorie associée au produit.
    /// </summary>
    /// <remarks>
    /// Clé étrangère vers l'entité <see cref="Categorie"/>.
    /// </remarks>
    public int IdCategorie { get; set; }
}

/// <summary>
/// Fournit un jeu de données fictif de produits.
/// </summary>
/// <remarks>
/// Cette classe simule un accès à une base de données sans nécessiter
/// de connexion à un serveur SQL. Elle permet de tester la logique métier,
/// les filtres, les calculs et les traitements de l'application.
/// </remarks>
public static class ProduitRepository
{
    /// <summary>
    /// Retourne la liste des produits disponibles dans le référentiel fictif.
    /// </summary>
    /// <returns>
    /// Une collection de produits créée en mémoire.
    /// </returns>
    public static List<Produit> GetProduits()
    {
        return new List<Produit>
        {
            new Produit
            {
                IdProduit = 1,
                Nom = "Ordinateur Portable",
                Prix = 899.99m,
                Rentabilite = 25.50m,
                IdCategorie = 1
            },
            new Produit
            {
                IdProduit = 2,
                Nom = "Souris Gamer",
                Prix = 49.90m,
                Rentabilite = 40.00m,
                IdCategorie = 1
            },
            new Produit
            {
                IdProduit = 3,
                Nom = "Clavier Mécanique",
                Prix = 89.99m,
                Rentabilite = 35.00m,
                IdCategorie = 1
            },
            new Produit
            {
                IdProduit = 4,
                Nom = "Télévision 4K",
                Prix = 799.00m,
                Rentabilite = 18.50m,
                IdCategorie = 2
            },
            new Produit
            {
                IdProduit = 5,
                Nom = "Réfrigérateur",
                Prix = 649.99m,
                Rentabilite = 22.00m,
                IdCategorie = 2
            },
            new Produit
            {
                IdProduit = 6,
                Nom = "Machine à Café",
                Prix = 129.99m,
                Rentabilite = 45.00m,
                IdCategorie = 2
            },
            new Produit
            {
                IdProduit = 7,
                Nom = "Chaise de Bureau",
                Prix = 179.99m,
                Rentabilite = 30.00m,
                IdCategorie = 3
            },
            new Produit
            {
                IdProduit = 8,
                Nom = "Bureau Ergonomique",
                Prix = 349.99m,
                Rentabilite = 28.00m,
                IdCategorie = 3
            },
            new Produit
            {
                IdProduit = 9,
                Nom = "Casque Audio",
                Prix = 99.99m,
                Rentabilite = 42.00m,
                IdCategorie = 1
            },
            new Produit
            {
                IdProduit = 10,
                Nom = "Écran 27 pouces",
                Prix = 249.99m,
                Rentabilite = 27.00m,
                IdCategorie = 1
            }
        };
    }
}