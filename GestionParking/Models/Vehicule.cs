using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GestionParking.Models
{
    [Table("Vehicules")]
    [Index(nameof(Immatriculation), IsUnique = true)]   // une immatriculation = un seul véhicule
    public class Vehicule
    {
        [Key]
        public int Id { get; set; }
        [Required] public string Immatriculation { get; set; } = "";
        [Required] public string Marque { get; set; } = "";
        [Required] public string Modele { get; set; } = "";
        [Required] public string Type { get; set; } = "";

        // Client 1 --- 0..* Vehicule (possède) : clé étrangère + navigation
        public int ClientId { get; set; }

        [ForeignKey(nameof(ClientId))]              // ClientId est la clé étrangère de cette navigation
        [InverseProperty("Vehicules")]              // l'autre bout de la relation : Client.Vehicules
        public Client? Client { get; set; }

        public override string ToString() => $"{Marque} {Modele} ({Immatriculation})";
    }
}
