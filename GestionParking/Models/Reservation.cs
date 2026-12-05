using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GestionParking.Enums;

namespace GestionParking.Models
{
    [Table("Reservations")]
    public class Reservation
    {
        [Key]
        public int Id { get; set; }                 // généré par la base (plus de compteur static)
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public StatutReservation Statut { get; set; } = StatutReservation.EN_ATTENTE;

        // Client 1 --- 0..* Reservation (effectue)
        public int ClientId { get; set; }

        [ForeignKey(nameof(ClientId))]
        [InverseProperty("Reservations")]          // l'autre bout : Client.Reservations
        public Client? Client { get; set; }

        // Reservation 0..* --- 1 Place (réserve)
        public int PlaceId { get; set; }

        [ForeignKey(nameof(PlaceId))]
        [InverseProperty("Reservations")]          // l'autre bout : Place.Reservations
        public Place? Place { get; set; }

        // Reservation 0..* --- 1 Vehicule (concerne)
        public int VehiculeId { get; set; }

        [ForeignKey(nameof(VehiculeId))]
        public Vehicule? Vehicule { get; set; }

        // Reservation 1 --- 0..1 Paiement (est réglée par) : la clé étrangère ReservationId est dans la table Paiements
        [InverseProperty("Reservation")]
        public Paiement? Paiement { get; set; }

        public void Confirmer()
        {
            if (Statut != StatutReservation.EN_ATTENTE)
                throw new InvalidOperationException($"Impossible de confirmer une réservation {Statut}.");
            Statut = StatutReservation.CONFIRMEE;
            if (Place != null) Place.Statut = StatutPlace.RESERVEE;
        }

        public void Annuler()
        {
            if (Statut == StatutReservation.ANNULEE || Statut == StatutReservation.TERMINEE)
                throw new InvalidOperationException($"La réservation #{Id} est déjà {Statut}.");

            Statut = StatutReservation.ANNULEE;
            Place?.Liberer();
            if (Paiement != null && Paiement.Statut == "EFFECTUE")
                Paiement.Rembourser();
        }

        public void Terminer()
        {
            Statut = StatutReservation.TERMINEE;
            Place?.Liberer();
        }

        /// <summary>Nécessite que Place, Place.Parking et ses Tarifs soient chargés (Include).</summary>
        public double CalculerMontant()
        {
            if (Place?.Parking == null) return 0;
            double dureeHeures = (DateFin - DateDebut).TotalHours;
            Tarif tarif = Place.Parking.GetTarif(Place.Type);
            return tarif.CalculerPrix(dureeHeures);
        }

        /// <summary>Crée et effectue le paiement de la réservation, puis la confirme.</summary>
        public Paiement Payer(ModePaiement mode)
        {
            if (Paiement != null && Paiement.Statut == "EFFECTUE")
                throw new InvalidOperationException("Cette réservation est déjà payée.");
            if (Statut == StatutReservation.ANNULEE || Statut == StatutReservation.TERMINEE)
                throw new InvalidOperationException($"Impossible de payer une réservation {Statut}.");

            Paiement = new Paiement { Montant = CalculerMontant(), Mode = mode, Reservation = this };
            if (Paiement.Effectuer() && Statut == StatutReservation.EN_ATTENTE)
                Confirmer();
            return Paiement;
        }

        public override string ToString() =>
            $"Réservation #{Id} | {Place?.Numero} | {DateDebut:dd/MM HH:mm} → {DateFin:dd/MM HH:mm} | {Statut}";
    }
}
