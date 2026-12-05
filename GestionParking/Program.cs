using System;
using System.Windows.Forms;
using GestionParking.Data;
using GestionParking.Forms;
using Microsoft.EntityFrameworkCore;

namespace GestionParking
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Crée / met à jour la base au démarrage en appliquant les migrations
            using (var db = new ParkingContext())
            {
                db.Database.Migrate();
            }

            // Boucle : connexion -> fenêtre selon le rôle -> (déconnexion) -> connexion ...
            while (true)
            {
                Session.Fermer();

                using (var connexion = new FormLogin())
                {
                    if (connexion.ShowDialog() != DialogResult.OK)
                        break;                                  // fenêtre de connexion fermée : on quitte
                }

                // Le rôle décide de l'écran : administrateur -> tableau de bord, client -> espace client
                Form principale = Session.EstAdministrateur
                    ? new MainForm()
                    : new FormEspaceClient();

                Application.Run(principale);
                principale.Dispose();

                if (!Session.DeconnexionDemandee)
                    break;                                      // fermeture par la croix : on quitte
            }
        }
    }
}
