using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace GestionParking.Models
{
    // Pas de [Table] ici : Administrateur est rangé dans la table "Utilisateurs" (héritage TPH),
    // avec la colonne "Discriminator" = "Administrateur".
    public class Administrateur : Utilisateur
    {
        public string Role { get; set; } = "";

        // Administrateur 1 --- 0..* Parking (gère) : la clé étrangère AdministrateurId est dans la table Parkings
        [InverseProperty("Administrateur")]
        public List<Parking> Parkings { get; set; } = new List<Parking>();

        public void AjouterParking(Parking p)
        {
            if (!Parkings.Contains(p))
                Parkings.Add(p);
        }

        public void AjouterPlace(Parking p, Place pl) => p.AjouterPlace(pl);

        /// <summary>Remplace, dans tous les parkings gérés, le tarif du même type de place.</summary>
        public void ModifierTarif(Tarif t)
        {
            foreach (var p in Parkings)
                p.AjouterOuRemplacerTarif(new Tarif { TypePlace = t.TypePlace, PrixHeure = t.PrixHeure, PrixJour = t.PrixJour });
        }

        /// <summary>Retourne un petit texte de statistiques (au lieu d'écrire dans la console).</summary>
        public string ConsulterStatistiques()
        {
            var sb = new StringBuilder();
            foreach (var p in Parkings)
                sb.AppendLine($"{p.Nom} : {p.GetNombrePlacesLibres()}/{p.Places.Count} places libres, " +
                              $"taux d'occupation {p.GetTauxOccupation():P0}");
            return sb.ToString();
        }
    }
}
