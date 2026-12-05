using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GestionParking.Enums;
using Microsoft.EntityFrameworkCore;

namespace GestionParking.Models
{
    [Table("Places")]
    [Index(nameof(ParkingId), nameof(Numero), IsUnique = true)]   // numéro unique à l'intérieur d'un même parking
    public class Place
    {
        [Key]
        public int Id { get; set; }
        [Required] public string Numero { get; set; } = "";
        public int Etage { get; set; }
        [Required] public string Type { get; set; } = "";
        public StatutPlace Statut { get; set; } = StatutPlace.LIBRE;   // enregistré en texte (voir ParkingContext)

        // Parking 1 ◆--- 1..* Place : clé étrangère + navigation
        public int ParkingId { get; set; }

        [ForeignKey(nameof(ParkingId))]
        [InverseProperty("Places")]                 // l'autre bout : Parking.Places
        public Parking? Parking { get; set; }

        // Place 1 --- 0..* Reservation (réserve) : la clé étrangère PlaceId est dans la table Reservations
        [InverseProperty("Place")]
        public List<Reservation> Reservations { get; set; } = new List<Reservation>();

        /// <summary>
        /// Disponible si la place n'est pas hors service et si aucune réservation active
        /// (en attente ou confirmée) ne chevauche le créneau demandé.
        /// </summary>
        public bool EstDisponible(DateTime debut, DateTime fin)
        {
            if (Statut == StatutPlace.HORS_SERVICE) return false;

            return !Reservations.Any(r =>
                (r.Statut == StatutReservation.EN_ATTENTE || r.Statut == StatutReservation.CONFIRMEE)
                && debut < r.DateFin && fin > r.DateDebut);
        }

        public void Occuper()
        {
            if (Statut == StatutPlace.HORS_SERVICE)
                throw new InvalidOperationException($"La place {Numero} est hors service.");
            Statut = StatutPlace.OCCUPEE;
        }

        public void Liberer()
        {
            if (Statut != StatutPlace.HORS_SERVICE)
                Statut = StatutPlace.LIBRE;
        }

        public override string ToString() => $"{Numero} (étage {Etage}, {Type})";
    }
}
