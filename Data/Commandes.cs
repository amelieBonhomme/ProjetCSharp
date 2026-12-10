using System;
using System.Collections.Generic;

/// <summary>
/// Représente une commande passée par un client.
/// </summary>
/// <remarks>
/// Entité correspondant à la table Commande du modèle de données.
/// Une commande regroupe un ou plusieurs produits et est associée
/// à un entrepôt chargé de son expédition.
/// </remarks>
public class Commande
{
    /// <summary>
    /// Identifiant unique de la commande (clé primaire).
    /// </summary>
    public int IdCommande { get; set; }

    /// <summary>
    /// Date de création de la commande.
    /// </summary>
    public DateTime DateCommande { get; set; }

    /// <summary>
    /// Montant total de la commande.
    /// </summary>
    public decimal MontantTotal { get; set; }

    /// <summary>
    /// Statut actuel de la commande.
    /// </summary>
    public string Statut { get; set; } = "";

    /// <summary>
    /// Date de retour de la commande si celle-ci a été retournée.
    /// </summary>
    public DateTime? DateRetour { get; set; }

    /// <summary>
    /// Identifiant de l'entrepôt ayant traité la commande.
    /// </summary>
    public int IdEntrepot { get; set; }
}

/// <summary>
/// Fournit un jeu de données fictif de commandes.
/// </summary>
/// <remarks>
/// Cette classe simule un accès aux commandes sans utiliser
/// de base de données. Elle permet de tester les traitements,
/// les filtres, les calculs et les statistiques.
/// </remarks>
public static class CommandeRepository
{
    /// <summary>
    /// Retourne la liste des commandes disponibles dans le référentiel fictif.
    /// </summary>
    /// <returns>
    /// Une collection de commandes créée en mémoire.
    /// </returns>
    public static List<Commande> GetCommandes()
    {
        return new List<Commande>
        {
            new Commande
            {
                IdCommande = 1,
                DateCommande = new DateTime(2026, 10, 15),
                MontantTotal = 949.89m,
                Statut = "Livrée",
                DateRetour = null,
                IdEntrepot = 1
            },
            new Commande
            {
                IdCommande = 2,
                DateCommande = new DateTime(2026, 10, 20),
                MontantTotal = 129.99m,
                Statut = "Expédiée",
                DateRetour = null,
                IdEntrepot = 2
            },
            new Commande
            {
                IdCommande = 3,
                DateCommande = new DateTime(2026, 10, 25),
                MontantTotal = 649.99m,
                Statut = "En préparation",
                DateRetour = null,
                IdEntrepot = 3
            },
            new Commande
            {
                IdCommande = 4,
                DateCommande = new DateTime(2026, 11, 02),
                MontantTotal = 349.99m,
                Statut = "Livrée",
                DateRetour = null,
                IdEntrepot = 4
            },
            new Commande
            {
                IdCommande = 5,
                DateCommande = new DateTime(2026, 11, 05),
                MontantTotal = 179.99m,
                Statut = "Annulée",
                DateRetour = null,
                IdEntrepot = 1
            },
            new Commande
            {
                IdCommande = 6,
                DateCommande = new DateTime(2026, 11, 10),
                MontantTotal = 799.00m,
                Statut = "Retournée",
                DateRetour = new DateTime(2026, 11, 18),
                IdEntrepot = 5
            },
            new Commande
            {
                IdCommande = 7,
                DateCommande = new DateTime(2026, 11, 15),
                MontantTotal = 249.99m,
                Statut = "Expédiée",
                DateRetour = null,
                IdEntrepot = 2
            },
            new Commande
            {
                IdCommande = 8,
                DateCommande = new DateTime(2026, 11, 22),
                MontantTotal = 99.99m,
                Statut = "En préparation",
                DateRetour = null,
                IdEntrepot = 3
            }
        };
    }
}
