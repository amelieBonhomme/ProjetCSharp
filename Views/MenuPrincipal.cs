using System;

namespace ProjetCSharp.Views
{
    public class MenuPrincipal
    {
        public void Afficher()
        {
            string? choix = "";

            while (choix != "0")
            {
                Console.Clear();

                Console.WriteLine("========================================");
                Console.WriteLine("    GESTION E-COMMERCE MULTI-ENTREPÔTS");
                Console.WriteLine("========================================");
                Console.WriteLine();
                Console.WriteLine("1. Gestion des commandes");
                Console.WriteLine("2. Consultation des stocks");
                Console.WriteLine("3. Statistiques");
                Console.WriteLine("4. Synchronisation des données");
                Console.WriteLine("5. Anomalies et erreurs");
                Console.WriteLine();
                Console.WriteLine("0. Quitter");
                Console.WriteLine();
                Console.Write("Votre choix : ");

                choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        new MenuCommande().Afficher();
                        break;

                    case "2":
                        Console.WriteLine("Consultation des stocks");
                        break;

                    case "3":
                        Console.WriteLine("Statistiques");
                        break;

                    case "4":
                        Console.WriteLine("Synchronisation des données");
                        break;

                    case "5":
                        Console.WriteLine("Anomalies et erreurs");
                        break;

                    case "0":
                        Console.WriteLine("Fermeture de l'application...");
                        break;

                    default:
                        Console.WriteLine("Choix invalide, veuillez réessayer.");
                        break;
                }

                if (choix != "0")
                {
                    Console.WriteLine();
                    Console.WriteLine("Appuyez sur Entrée pour continuer...");
                    Console.ReadLine();
                }
            }
        }
    }
}