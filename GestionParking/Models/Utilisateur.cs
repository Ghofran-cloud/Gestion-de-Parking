using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GestionParking.Models
{
    /// <summary>
    /// Classe abstraite : un utilisateur est soit un Client, soit un Administrateur.
    /// EF Core range les deux dans UNE seule table "Utilisateurs" (héritage TPH),
    /// avec une colonne "Discriminator" qui indique le type.
    /// </summary>
    [Table("Utilisateurs")]                         // nom de la table SQL (Client et Administrateur y sont rangés ensemble)
    [Index(nameof(Email), IsUnique = true)]         // deux utilisateurs ne peuvent pas avoir le même email
    public abstract class Utilisateur
    {
        [Key]                                       // clé primaire (auto-incrémentée par SQLite)
        public int Id { get; set; }

        [Required] public string Nom { get; set; } = "";
        [Required] public string Prenom { get; set; } = "";
        [Required] public string Email { get; set; } = "";
        [Required] public string MotDePasse { get; set; } = "";

        // Pas de colonne SQL : l'état de connexion n'existe qu'en mémoire
        [NotMapped]
        public bool EstConnecte { get; private set; }

        public bool SeConnecter(string email, string mdp)
        {
            EstConnecte = string.Equals(Email, email, StringComparison.OrdinalIgnoreCase) && MotDePasse == mdp;
            return EstConnecte;
        }

        public void SeDeconnecter()
        {
            EstConnecte = false;
        }

        [NotMapped]
        public string NomComplet => $"{Prenom} {Nom}";

        public override string ToString() => NomComplet;
    }
}
