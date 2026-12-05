using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionParking.Models
{
    // Pas de [Table] ici : Client est rangé dans la table "Utilisateurs" (héritage TPH),
    // EF ajoute une colonne "Discriminator" = "Client" pour le distinguer de l'Administrateur.
    public class Client : Utilisateur
    {
        public string Telephone { get; set; } = "";

        // Client 1 --- 0..* Vehicule (possède) : la clé étrangère ClientId est dans la table Vehicules
        [InverseProperty("Client")]
        public List<Vehicule> Vehicules { get; set; } = new List<Vehicule>();

        // Client 1 --- 0..* Reservation (effectue) : la clé étrangère ClientId est dans la table Reservations
        [InverseProperty("Client")]
        public List<Reservation> Reservations { get; set; } = new List<Reservation>();

        /// <summary>
        /// Crée une réservation (statut EN_ATTENTE) après avoir vérifié le créneau.
        /// L'enregistrement en base se fait ensuite avec db.SaveChanges().
        /// </summary>
        public Reservation Reserver(Place place, DateTime debut, DateTime fin, Vehicule vehicule)
        {
            if (fin <= debut)
                throw new ArgumentException("La date de fin doit être après la date de début.");
            if (vehicule == null)
                throw new InvalidOperationException("Veuillez choisir un véhicule.");
            if (!place.EstDisponible(debut, fin))
                throw new InvalidOperationException($"La place {place.Numero} n'est pas disponible sur ce créneau.");

            var reservation = new Reservation
            {
                DateDebut = debut,
                DateFin = fin,
                Client = this,
                Place = place,
                Vehicule = vehicule
            };
            Reservations.Add(reservation);
            place.Reservations.Add(reservation);
            return reservation;
        }

        public void AnnulerReservation(Reservation r)
        {
            if (!Reservations.Contains(r))
                throw new InvalidOperationException("Cette réservation n'appartient pas à ce client.");
            r.Annuler();
        }

        public List<Place> ConsulterPlacesDisponibles(Parking p) => p.GetPlacesDisponibles();

        public List<Reservation> ConsulterHistorique() =>
            Reservations.OrderByDescending(r => r.DateDebut).ToList();

        public void AjouterVehicule(Vehicule v)
        {
            if (Vehicules.Any(x => x.Immatriculation == v.Immatriculation))
                throw new InvalidOperationException("Ce véhicule est déjà enregistré.");
            Vehicules.Add(v);
        }
    }
}
