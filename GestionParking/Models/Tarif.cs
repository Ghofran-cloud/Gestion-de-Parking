using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionParking.Models
{
    [Table("Tarifs")]
    public class Tarif
    {
        [Key]
        public int Id { get; set; }
        [Required] public string TypePlace { get; set; } = "";
        public double PrixHeure { get; set; }
        public double PrixJour { get; set; }

        // Parking 1 ◇--- 1..* Tarif : clé étrangère + navigation
        public int ParkingId { get; set; }

        [ForeignKey(nameof(ParkingId))]
        [InverseProperty("Tarifs")]                // l'autre bout : Parking.Tarifs
        public Parking? Parking { get; set; }

        /// <summary>
        /// Jours complets au prix journalier, puis heures restantes (arrondies à l'heure
        /// supérieure) plafonnées au prix d'une journée.
        /// </summary>
        public double CalculerPrix(double dureeHeures)
        {
            if (dureeHeures <= 0) return 0;

            int jours = (int)(dureeHeures / 24);
            double heuresRestantes = Math.Ceiling(dureeHeures - jours * 24);

            double prix = jours * PrixJour + Math.Min(heuresRestantes * PrixHeure, PrixJour);
            return Math.Round(prix, 2);
        }

        public override string ToString() => $"{TypePlace} : {PrixHeure} €/h - {PrixJour} €/jour";
    }
}
