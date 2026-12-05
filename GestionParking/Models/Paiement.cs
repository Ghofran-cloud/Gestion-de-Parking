using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GestionParking.Enums;

namespace GestionParking.Models
{
    [Table("Paiements")]
    public class Paiement
    {
        [Key]
        public int Id { get; set; }
        public double Montant { get; set; }
        public DateTime? DatePaiement { get; set; }   // vide tant que le paiement n'est pas effectué
        public ModePaiement Mode { get; set; }      // enregistré en texte (voir ParkingContext)
        [Required]
        public string Statut { get; set; } = "EN_ATTENTE";   // "EN_ATTENTE", "EFFECTUE", "REMBOURSE"

        // Reservation 1 --- 0..1 Paiement : la clé étrangère est du côté Paiement
        public int ReservationId { get; set; }

        [ForeignKey(nameof(ReservationId))]         // c'est Paiement qui porte la clé étrangère (dépendant)
        [InverseProperty("Paiement")]               // l'autre bout : Reservation.Paiement
        public Reservation? Reservation { get; set; }

        public bool Effectuer()
        {
            if (Statut != "EN_ATTENTE" || Montant <= 0)
                return false;

            DatePaiement = DateTime.Now;
            Statut = "EFFECTUE";
            return true;
        }

        public void Rembourser()
        {
            if (Statut != "EFFECTUE")
                throw new InvalidOperationException("Seul un paiement effectué peut être remboursé.");
            Statut = "REMBOURSE";
        }

        public string GenererRecu()
        {
            return "----------- REÇU -----------\n" +
                   $"Paiement n°   : {Id}\n" +
                   $"Réservation   : #{Reservation?.Id}\n" +
                   $"Client        : {Reservation?.Client?.NomComplet}\n" +
                   $"Place         : {Reservation?.Place?.Numero}\n" +
                   $"Montant       : {Montant:0.00} €\n" +
                   $"Mode          : {Mode}\n" +
                   $"Date          : {DatePaiement:dd/MM/yyyy HH:mm}\n" +
                   $"Statut        : {Statut}\n" +
                   "----------------------------";
        }
    }
}
