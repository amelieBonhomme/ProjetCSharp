using System.Collections.Generic;

/// <summary>
/// Représente un transporteur.
/// </summary>
/// <remarks>
/// Entité correspondant à la table Transporteur du modèle de données.
/// Un transporteur est chargé d'acheminer les commandes depuis les entrepôts jusqu'aux clients.
/// </remarks>
public class Transporteur
{
    /// <summary>
    /// Identifiant unique du transporteur (clé primaire).
    /// </summary>
    public int IdTransporteur { get; set; }

    /// <summary>
    /// Nom du transporteur.
    /// </summary>
    public string Nom { get; set; } = "";

    /// <summary>
    /// Délai moyen de livraison exprimé en heures.
    /// </summary>
    public int DelaiMoyen { get; set; }
}

/// <summary>
/// Fournit un jeu de données fictif de transporteurs.
/// </summary>
/// <remarks>
/// Cette classe simule un accès aux transporteurs sans utiliser
/// de base de données. Elle permet de tester la gestion des livraisons,
/// l'affectation des commandes et les calculs de délais.
/// </remarks>
public static class TransporteurRepository
{
    /// <summary>
    /// Retourne la liste des transporteurs disponibles dans le référentiel fictif.
    /// </summary>
    /// <returns>
    /// Une collection de transporteurs créée en mémoire.
    /// </returns>
    public static List<Transporteur> GetTransporteurs()
    {
        return new List<Transporteur>
        {
            new Transporteur
            {
                IdTransporteur = 1,
                Nom = "Chronopost",
                DelaiMoyen = 24
            },
            new Transporteur
            {
                IdTransporteur = 2,
                Nom = "Colissimo",
                DelaiMoyen = 48
            },
            new Transporteur
            {
                IdTransporteur = 3,
                Nom = "UPS",
                DelaiMoyen = 72
            },
            new Transporteur
            {
                IdTransporteur = 4,
                Nom = "DHL",
                DelaiMoyen = 48
            },
            new Transporteur
            {
                IdTransporteur = 5,
                Nom = "FedEx",
                DelaiMoyen = 72
            }
        };
    }
}