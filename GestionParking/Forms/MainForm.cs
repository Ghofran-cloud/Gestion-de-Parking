using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GestionParking.Data;
using GestionParking.Enums;
using Microsoft.EntityFrameworkCore;

namespace GestionParking.Forms
{
    /// <summary>
    /// Fenêtre d'accueil : un tableau de bord (chiffres clés lus dans la base)
    /// et trois tuiles pour ouvrir les écrans de gestion.
    /// </summary>
    public class MainForm : Form
    {
        // Les 4 chiffres du tableau de bord
        private readonly Label lblClients = new Label();
        private readonly Label lblPlaces = new Label();
        private readonly Label lblReservations = new Label();
        private readonly Label lblTaux = new Label();

        public MainForm()
        {
            // Écran réservé aux administrateurs : un client ne doit jamais arriver ici
            if (!Session.EstAdministrateur)
                throw new UnauthorizedAccessException("Accès réservé aux administrateurs.");

            Theme.AppliquerFenetre(this, "Gestion de Parking - Administration", 1100, 640);
            ConstruireInterface();
            ChargerStatistiques();
        }

        private void ConstruireInterface()
        {
            // ----- Contenu principal (ajouté en premier car Dock = Fill) -----
            var contenu = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30, 20, 30, 20) };

            contenu.Controls.Add(new Label { Text = "Tableau de bord", Font = new Font("Segoe UI Semibold", 13F), AutoSize = true, Location = new Point(30, 20) });

            // Cartes de statistiques
            var cartes = new FlowLayoutPanel { Location = new Point(30, 55), Size = new Size(1020, 120) };
            cartes.Controls.Add(CreerCarteStat("Clients inscrits", lblClients, Theme.Bleu));
            cartes.Controls.Add(CreerCarteStat("Places libres", lblPlaces, Theme.Vert));
            cartes.Controls.Add(CreerCarteStat("Réservations actives", lblReservations, Theme.Orange));
            cartes.Controls.Add(CreerCarteStat("Taux d'occupation", lblTaux, Theme.Gris));
            contenu.Controls.Add(cartes);

            contenu.Controls.Add(new Label { Text = "Gestion", Font = new Font("Segoe UI Semibold", 13F), AutoSize = true, Location = new Point(30, 195) });

            // Tuiles de navigation
            var tuiles = new FlowLayoutPanel { Location = new Point(30, 230), Size = new Size(1020, 230) };
            tuiles.Controls.Add(CreerTuile("👤", "Clients", "Gérer les clients et leurs véhicules.", Theme.Bleu, () => new FormClients()));
            tuiles.Controls.Add(CreerTuile("🅿", "Parking", "Gérer le parking, ses places et ses tarifs.", Theme.Vert, () => new FormParking()));
            tuiles.Controls.Add(CreerTuile("📅", "Réservations", "Réserver, payer ou annuler une réservation.", Theme.Orange, () => new FormReservations()));
            tuiles.Controls.Add(CreerTuile("🛡", "Administrateurs", "Ajouter, modifier ou supprimer les comptes admin.", Theme.Gris, () => new FormAdministrateurs()));
            contenu.Controls.Add(tuiles);

            Controls.Add(contenu);

            // ----- Bandeau du haut (ajouté en dernier pour occuper toute la largeur) -----
            var entete = Theme.CreerEntete("Gestion de Parking", "Espace administrateur : vous voyez toutes les données");
            Theme.AjouterZoneUtilisateur(entete, $"{Session.Utilisateur?.NomComplet} · Administrateur", () => Session.Deconnecter(this));
            Controls.Add(entete);
        }

        /// <summary>Petite carte blanche : un titre gris et un grand chiffre coloré.</summary>
        private Panel CreerCarteStat(string titre, Label valeur, Color couleur)
        {
            var carte = new Panel { Size = new Size(240, 105), BackColor = Theme.Carte, Margin = new Padding(0, 0, 14, 0) };
            carte.Controls.Add(new Panel { Dock = DockStyle.Left, Width = 6, BackColor = couleur });   // liseré coloré
            carte.Controls.Add(new Label { Text = titre, ForeColor = Theme.Gris, AutoSize = true, Location = new Point(22, 16) });

            valeur.Font = Theme.Chiffre;
            valeur.ForeColor = couleur;
            valeur.AutoSize = true;
            valeur.Location = new Point(18, 44);
            carte.Controls.Add(valeur);
            return carte;
        }

        /// <summary>Grande tuile cliquable qui ouvre une fenêtre de gestion.</summary>
        private Panel CreerTuile(string icone, string titre, string description, Color couleur, Func<Form> creerFenetre)
        {
            var tuile = new Panel { Size = new Size(240, 200), BackColor = Theme.Carte, Margin = new Padding(0, 0, 14, 0), Cursor = Cursors.Hand };

            var pastille = new Label
            {
                Text = icone, Font = new Font("Segoe UI Emoji", 20F), ForeColor = Color.White, BackColor = couleur,
                Size = new Size(56, 56), Location = new Point(24, 24), TextAlign = ContentAlignment.MiddleCenter
            };
            var lblTitre = new Label { Text = titre, Font = new Font("Segoe UI Semibold", 14F), AutoSize = true, Location = new Point(24, 94) };
            var lblDesc = new Label { Text = description, ForeColor = Theme.Gris, Size = new Size(195, 62), Location = new Point(24, 128) };
            tuile.Controls.AddRange(new Control[] { pastille, lblTitre, lblDesc });

            // Un clic n'importe où sur la tuile ouvre la fenêtre, puis on rafraîchit les chiffres
            EventHandler ouvrir = (s, e) =>
            {
                using (var f = creerFenetre())
                    f.ShowDialog(this);
                ChargerStatistiques();
            };
            tuile.Click += ouvrir;

            // Effet de survol (sur la tuile et sur ses textes)
            EventHandler survol = (s, e) => tuile.BackColor = Color.FromArgb(239, 246, 255);
            EventHandler sortie = (s, e) => tuile.BackColor = Theme.Carte;
            tuile.MouseEnter += survol;
            tuile.MouseLeave += sortie;
            foreach (Control c in tuile.Controls)
            {
                c.Click += ouvrir;
                c.Cursor = Cursors.Hand;
                c.MouseEnter += survol;
            }
            return tuile;
        }

        /// <summary>Lit les chiffres clés dans la base SQLite.</summary>
        private void ChargerStatistiques()
        {
            using var db = new ParkingContext();

            lblClients.Text = db.Clients.Count().ToString();

            var parkings = db.Parkings.Include(p => p.Places).ToList();
            int libres = parkings.Sum(p => p.GetNombrePlacesLibres());
            int total = parkings.Sum(p => p.Places.Count);
            lblPlaces.Text = $"{libres} / {total}";

            lblReservations.Text = db.Reservations
                .Count(r => r.Statut == StatutReservation.EN_ATTENTE || r.Statut == StatutReservation.CONFIRMEE)
                .ToString();

            double taux = parkings.Count == 0 ? 0 : parkings.Average(p => p.GetTauxOccupation());
            lblTaux.Text = taux.ToString("P0");
        }
    }
}
