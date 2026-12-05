using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GestionParking.Enums;

namespace GestionParking.Models
{
    [Table("Parkings")]
    public class Parking
    {
        [Key]
        public int Id { get; set; }
        [Required] public string Nom { get; set; } = "";
        [Required] public string Adresse { get; set; } = "";
        public int Capacite { get; set; }

        // Administrateur 1 --- 0..* Parking (gère) : un parking peut ne pas avoir d'admin (int? = clé facultative)
        // (le comportement "si l'admin est supprimé, AdministrateurId devient NULL" est dans ParkingContext)
        public int? AdministrateurId { get; set; }

        [ForeignKey(nameof(AdministrateurId))]
        [InverseProperty("Parkings")]               // l'autre bout : Administrateur.Parkings
        public Administrateur? Administrateur { get; set; }

        // Parking 1 ◆--- 1..* Place (composition) : la clé étrangère ParkingId est dans la table Places
        [InverseProperty("Parking")]
        public List<Place> Places { get; set; } = new List<Place>();

        // Parking 1 ◇--- 1..* Tarif (agrégation) : la clé étrangère ParkingId est dans la table Tarifs
        [InverseProperty("Parking")]
        public List<Tarif> Tarifs { get; set; } = new List<Tarif>();

        public void AjouterPlace(Place place)
        {
            if (Places.Count >= Capacite)
                throw new InvalidOperationException($"Capacité maximale ({Capacite}) atteinte pour {Nom}.");
            if (Places.Any(p => p.Numero == place.Numero))
                throw new InvalidOperationException($"La place {place.Numero} existe déjà.");

            place.Parking = this;
            Places.Add(place);
        }

        public void AjouterOuRemplacerTarif(Tarif tarif)
        {
            Tarifs.RemoveAll(t => t.TypePlace == tarif.TypePlace);
            Tarifs.Add(tarif);
        }

        public Tarif GetTarif(string typePlace)
        {
            return Tarifs.FirstOrDefault(t => t.TypePlace == typePlace)
                ?? throw new InvalidOperationException($"Aucun tarif défini pour le type '{typePlace}'.");
        }

        public List<Place> GetPlacesDisponibles() =>
            Places.Where(p => p.Statut == StatutPlace.LIBRE).ToList();

        public int GetNombrePlacesLibres() =>
            Places.Count(p => p.Statut == StatutPlace.LIBRE);

        /// <summary>Taux d'occupation entre 0 et 1 (places réservées ou occupées / places en service).</summary>
        public double GetTauxOccupation()
        {
            int enService = Places.Count(p => p.Statut != StatutPlace.HORS_SERVICE);
            if (enService == 0) return 0;
            int prises = Places.Count(p => p.Statut == StatutPlace.OCCUPEE || p.Statut == StatutPlace.RESERVEE);
            return (double)prises / enService;
        }

        public override string ToString() => Nom;
    }
}
