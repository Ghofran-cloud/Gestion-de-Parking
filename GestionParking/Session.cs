using System.Windows.Forms;
using GestionParking.Models;

namespace GestionParking
{
    /// <summary>
    /// Mémorise QUI est connecté pendant l'exécution du programme.
    /// Chaque écran la consulte pour savoir ce que l'utilisateur a le droit de voir :
    ///  - un Administrateur voit toutes les données ;
    ///  - un Client ne voit que ses propres données (filtrées sur son Id).
    /// </summary>
    public static class Session
    {
        public static Utilisateur? Utilisateur { get; private set; }

        /// <summary>Vrai quand l'utilisateur a cliqué sur "Se déconnecter" (et non sur la croix de la fenêtre).</summary>
        public static bool DeconnexionDemandee { get; private set; }

        public static bool EstConnecte => Utilisateur != null;

        // Le type réel de l'objet (polymorphisme) donne le rôle : pas besoin de colonne "role" à part.
        public static bool EstAdministrateur => Utilisateur is Administrateur;
        public static bool EstClient => Utilisateur is Client;

        public static void Ouvrir(Utilisateur utilisateur)
        {
            Utilisateur = utilisateur;
            DeconnexionDemandee = false;
        }

        public static void Fermer()
        {
            Utilisateur?.SeDeconnecter();
            Utilisateur = null;
            DeconnexionDemandee = false;
        }

        /// <summary>Ferme la fenêtre principale et demande à Program de réafficher l'écran de connexion.</summary>
        public static void Deconnecter(Form fenetre)
        {
            DeconnexionDemandee = true;
            fenetre.Close();
        }
    }
}
