using GestionParking.Enums;
using GestionParking.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionParking.Data
{
    /// <summary>
    /// Le DbContext fait le lien entre nos classes C# et la base SQLite (approche Code First).
    /// Chaque DbSet correspond à une table.
    /// </summary>
    public class ParkingContext : DbContext
    {
        public DbSet<Utilisateur> Utilisateurs => Set<Utilisateur>();
        public DbSet<Client> Clients => Set<Client>();
        public DbSet<Administrateur> Administrateurs => Set<Administrateur>();
        public DbSet<Vehicule> Vehicules => Set<Vehicule>();
        public DbSet<Parking> Parkings => Set<Parking>();
        public DbSet<Place> Places => Set<Place>();
        public DbSet<Tarif> Tarifs => Set<Tarif>();
        public DbSet<Reservation> Reservations => Set<Reservation>();
        public DbSet<Paiement> Paiements => Set<Paiement>();

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            // Le fichier parking.db est créé dans le dossier du projet par "Update-Database"
            options.UseSqlite("Data Source=parking.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Les tables, clés primaires, clés étrangères, index et relations sont décrits
            // directement dans les classes du dossier Models (annotations [Table], [Key],
            // [ForeignKey], [InverseProperty], [Index]...).
            // Il ne reste ici que ce qu'une annotation ne sait pas exprimer :

            // ----- Parking géré par un administrateur (facultatif) : si l'admin est supprimé, la clé devient NULL -----
            modelBuilder.Entity<Parking>()
                .HasOne(p => p.Administrateur)
                .WithMany(a => a.Parkings)
                .HasForeignKey(p => p.AdministrateurId)
                .OnDelete(DeleteBehavior.SetNull);

            // ----- Les enums sont enregistrés en texte (plus lisible dans la base) -----
            modelBuilder.Entity<Place>().Property(p => p.Statut).HasConversion<string>();
            modelBuilder.Entity<Reservation>().Property(r => r.Statut).HasConversion<string>();
            modelBuilder.Entity<Paiement>().Property(p => p.Mode).HasConversion<string>();

            // ----- Donnée de départ : le premier administrateur -----
            // (le formulaire d'inscription ne crée que des clients ; l'administrateur crée
            //  ensuite lui-même le parking, ses tarifs et ses places depuis l'application)
            modelBuilder.Entity<Administrateur>().HasData(
                new Administrateur { Id = 1, Nom = "Martin", Prenom = "Sophie", Email = "admin@parking.fr", MotDePasse = "admin123", Role = "SuperAdmin" });
        }
    }
}
