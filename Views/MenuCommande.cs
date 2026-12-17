using System.Globalization;

namespace ProjetCSharp.Views
{
    public class MenuCommande
    {
        private readonly List<Commande> _commandes = CommandeRepository.GetCommandes();
        private readonly List<Entrepot> _entrepots = EntrepotRepository.GetEntrepots();
        private readonly List<Produit> _produits = ProduitRepository.GetProduits();
        private readonly CultureInfo _culture = CultureInfo.GetCultureInfo("fr-FR");

        public void Afficher()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("========== GESTION DES COMMANDES ==========");
                Console.WriteLine();
                Console.WriteLine("1. Passer une commande");
                Console.WriteLine("2. Consulter les commandes");
                Console.WriteLine("3. Rechercher / Filtrer les commandes");
                Console.WriteLine();
                Console.WriteLine("0. Retour au menu principal");
                Console.WriteLine();
                Console.Write("Votre choix : ");

                switch (Console.ReadLine())
                {
                    case "1":
                        PasserCommande();
                        break;
                    case "2":
                        ConsulterCommandes(_commandes);
                        break;
                    case "3":
                        RechercherCommandes();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Choix invalide, veuillez réessayer.");
                        AttendreEntree();
                        break;
                }
            }
        }

        private void PasserCommande()
        {
            Console.Clear();
            Console.WriteLine("========== NOUVELLE COMMANDE ==========");
            Console.WriteLine();
            Console.WriteLine("Sélectionnez un entrepôt :");
            Console.WriteLine();

            if (_entrepots.Count == 0 || _produits.Count == 0)
            {
                Console.WriteLine("Impossible de créer une commande : aucun entrepôt ou produit n'est disponible.");
                AttendreEntree();
                return;
            }

            foreach (Entrepot entrepot in _entrepots)
            {
                Console.WriteLine($"{entrepot.IdEntrepot}. {entrepot.Ville}");
            }

            Console.WriteLine();
            int idEntrepot = LireIdentifiant(
                "Votre choix : ",
                id => _entrepots.Any(entrepot => entrepot.IdEntrepot == id));
            Entrepot entrepotSelectionne = _entrepots.Single(entrepot => entrepot.IdEntrepot == idEntrepot);

            Console.Clear();
            Console.WriteLine("========== PRODUITS DISPONIBLES ==========");
            Console.WriteLine();
            Console.WriteLine("{0,-5} {1,-28} {2,12} {3,20}", "ID", "Produit", "Prix", "Stock");

            foreach (Produit produit in _produits)
            {
                Console.WriteLine(
                    "{0,-5} {1,-28} {2,12} {3,20}",
                    produit.IdProduit,
                    produit.Nom,
                    FormaterPrix(produit.Prix),
                    "Non renseigné");
            }

            Console.WriteLine();
            Console.WriteLine($"Entrepôt sélectionné : {entrepotSelectionne.Ville}");
            Console.WriteLine("Les quantités en stock ne sont pas disponibles dans les données actuelles.");
            Console.WriteLine();

            int idProduit = LireIdentifiant(
                "ID du produit : ",
                id => _produits.Any(produit => produit.IdProduit == id));
            Produit produitSelectionne = _produits.Single(produit => produit.IdProduit == idProduit);
            int quantite = LireIdentifiant("Quantité : ", valeur => valeur > 0);
            decimal montantTotal = produitSelectionne.Prix * quantite;

            Console.WriteLine();
            Console.WriteLine("----------------------------------");
            Console.WriteLine($"Produit : {produitSelectionne.Nom}");
            Console.WriteLine($"Quantité : {quantite}");
            Console.WriteLine($"Total : {FormaterPrix(montantTotal)}");
            Console.WriteLine("----------------------------------");
            Console.WriteLine();
            Console.WriteLine("Confirmer la commande ?");
            Console.WriteLine();
            Console.WriteLine("1. Oui");
            Console.WriteLine("2. Non");
            Console.WriteLine();
            Console.Write("Votre choix : ");

            switch (Console.ReadLine())
            {
                case "1":
                    _commandes.Add(new Commande
                    {
                        IdCommande = _commandes.Count == 0 ? 1 : _commandes.Max(commande => commande.IdCommande) + 1,
                        DateCommande = DateTime.Now,
                        MontantTotal = montantTotal,
                        Statut = "En préparation",
                        IdEntrepot = entrepotSelectionne.IdEntrepot
                    });
                    Console.WriteLine("Commande enregistrée en mémoire.");
                    break;
                case "2":
                    Console.WriteLine("Commande annulée.");
                    break;
                default:
                    Console.WriteLine("Choix invalide : commande non enregistrée.");
                    break;
            }

            AttendreEntree();
        }

        private void ConsulterCommandes(IEnumerable<Commande> commandes)
        {
            Console.Clear();
            Console.WriteLine("========== LISTE DES COMMANDES ==========");
            Console.WriteLine();

            List<Commande> resultats = commandes.ToList();
            if (resultats.Count == 0)
            {
                Console.WriteLine("Aucune commande à afficher.");
            }
            else
            {
                Console.WriteLine("{0,-8} {1,-14} {2,-22} {3,14} {4}", "ID", "Date", "Entrepôt", "Montant", "Statut");
                foreach (Commande commande in resultats)
                {
                    Entrepot? entrepot = _entrepots.FirstOrDefault(item => item.IdEntrepot == commande.IdEntrepot);
                    string nomEntrepot = entrepot?.Ville ?? $"ID {commande.IdEntrepot}";
                    Console.WriteLine(
                        "{0,-8} {1,-14:dd/MM/yyyy} {2,-22} {3,14} {4}",
                        commande.IdCommande,
                        commande.DateCommande,
                        nomEntrepot,
                        FormaterPrix(commande.MontantTotal),
                        commande.Statut);
                }
            }

            AttendreEntree();
        }

        private void RechercherCommandes()
        {
            Console.Clear();
            Console.WriteLine("========== RECHERCHE / FILTRE ==========");
            Console.WriteLine();
            Console.Write("Rechercher par ID, statut ou ville de l'entrepôt : ");
            string recherche = Console.ReadLine()?.Trim() ?? string.Empty;

            List<Commande> resultats = _commandes
                .Where(commande =>
                {
                    Entrepot? entrepot = _entrepots.FirstOrDefault(item => item.IdEntrepot == commande.IdEntrepot);
                    return commande.IdCommande.ToString(_culture).Contains(recherche, StringComparison.OrdinalIgnoreCase)
                        || commande.Statut.Contains(recherche, StringComparison.CurrentCultureIgnoreCase)
                        || (entrepot?.Ville.Contains(recherche, StringComparison.CurrentCultureIgnoreCase) ?? false);
                })
                .ToList();

            Console.WriteLine();
            if (resultats.Count == 0)
            {
                Console.WriteLine("Aucune commande ne correspond à cette recherche.");
                AttendreEntree();
            }
            else
            {
                ConsulterCommandes(resultats);
            }
        }

        private int LireIdentifiant(string invite, Func<int, bool> estValide)
        {
            while (true)
            {
                Console.Write(invite);
                string saisie = Console.ReadLine() ?? string.Empty;

                if (int.TryParse(saisie, out int valeur) && estValide(valeur))
                {
                    return valeur;
                }

                Console.WriteLine("Saisie invalide, veuillez réessayer.");
            }
        }

        private string FormaterPrix(decimal montant)
        {
            return $"{montant.ToString("N2", _culture)} €";
        }

        private static void AttendreEntree()
        {
            Console.WriteLine();
            Console.WriteLine("Appuyez sur Entrée pour continuer...");
            Console.ReadLine();
        }
    }
}