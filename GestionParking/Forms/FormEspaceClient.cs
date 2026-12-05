using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GestionParking.Data;
using GestionParking.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionParking.Forms
{
    /// <summary>
    /// Écran du CLIENT connecté. Il ne manipule que SES données :
    ///  - Mon profil        : consulter / modifier / supprimer son compte ;
    ///  - Mes véhicules     : ajouter / modifier / supprimer ses véhicules ;
    ///  - Mes réservations  : réserver, modifier, payer, annuler (uniquement les siennes).
    /// Toutes les requêtes sont filtrées sur l'Id du client connecté (Session).
    /// </summary>
    public class FormEspaceClient : Form
    {
        private readonly ParkingContext db = new ParkingContext();
        private readonly int clientId;
        private readonly Label lblUtilisateur;

        private readonly TabControl onglets = new TabControl();
        private readonly TabPage ongletReservations = new TabPage("📅  Mes réservations");
        private readonly FormReservations formReservations;

        // ----- Onglet profil -----
        private readonly TextBox txtNom = new TextBox();
        private readonly TextBox txtPrenom = new TextBox();
        private readonly TextBox txtEmail = new TextBox();
        private readonly TextBox txtTelephone = new TextBox();
        private readonly TextBox txtMotDePasse = new TextBox { UseSystemPasswordChar = true };

        // ----- Onglet véhicules -----
        private readonly DataGridView grilleVehicules = new DataGridView();
        private readonly TextBox txtImmat = new TextBox { Width = 130 };
        private readonly TextBox txtMarque = new TextBox { Width = 120 };
        private readonly TextBox txtModele = new TextBox { Width = 120 };
        private readonly ComboBox cmbType = new ComboBox { Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };

        public FormEspaceClient()
        {
            // Écran réservé aux clients connectés
            if (Session.Utilisateur is not Client)
                throw new UnauthorizedAccessException("Cet espace est réservé aux clients connectés.");
            clientId = Session.Utilisateur.Id;

            Theme.AppliquerFenetre(this, "Mon espace client", 1300, 820);
            MinimumSize = new Size(1100, 700);

            // ----- Onglets -----
            onglets.Dock = DockStyle.Fill;
            onglets.Font = new Font("Segoe UI Semibold", 10.5F);
            onglets.Padding = new Point(18, 6);

            var ongletProfil = CreerOngletProfil();
            var ongletVehicules = CreerOngletVehicules();

            // L'écran des réservations est réutilisé, mais en mode "client" : filtré sur clientId
            formReservations = new FormReservations(clientId)
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };
            ongletReservations.BackColor = Theme.Fond;
            ongletReservations.UseVisualStyleBackColor = false;
            ongletReservations.Controls.Add(formReservations);

            onglets.TabPages.Add(ongletProfil);
            onglets.TabPages.Add(ongletVehicules);
            onglets.TabPages.Add(ongletReservations);

            // Quand on arrive sur l'onglet réservations, on relit la base (nouveaux véhicules, etc.)
            onglets.SelectedIndexChanged += (s, e) =>
            {
                if (onglets.SelectedTab == ongletReservations)
                    formReservations.Recharger();
            };
            Controls.Add(onglets);

            // ----- Bandeau du haut -----
            var client = ChargerClient();
            var entete = Theme.CreerEntete("🅿  Mon espace client", "Vous ne voyez que vos informations, vos véhicules et vos réservations");
            lblUtilisateur = Theme.AjouterZoneUtilisateur(entete, $"{client.NomComplet} · Client", () => Session.Deconnecter(this));
            Controls.Add(entete);

            ChargerProfil();
            ChargerVehicules();
            formReservations.Show();

            FormClosed += (s, e) => db.Dispose();
        }

        /// <summary>Le client connecté (jamais un autre) avec ses véhicules.</summary>
        private Client ChargerClient() =>
            db.Clients.Include(c => c.Vehicules).First(c => c.Id == clientId);

        /// <summary>
        /// Enregistre les changements. En cas d'erreur (email ou immatriculation déjà utilisés),
        /// on affiche un message et on annule les changements en mémoire.
        /// </summary>
        private bool Enregistrer()
        {
            try
            {
                db.SaveChanges();
                return true;
            }
            catch (DbUpdateException)
            {
                Theme.Erreur("Enregistrement impossible : cet email ou cette immatriculation existe déjà.");
                db.ChangeTracker.Clear();
                return false;
            }
        }

        // =====================================================================
        //  Onglet 1 : Mon profil
        // =====================================================================
        private TabPage CreerOngletProfil()
        {
            var page = new TabPage("👤  Mon profil") { BackColor = Theme.Fond, UseVisualStyleBackColor = false };

            var carte = new Panel { Location = new Point(30, 30), Size = new Size(480, 470), BackColor = Theme.Carte };
            carte.Controls.Add(new Label { Text = "Mes informations", Font = new Font("Segoe UI Semibold", 13F), AutoSize = true, Location = new Point(20, 16) });

            int y = 60;
            Theme.AjouterChamp(carte, "Nom *", txtNom, ref y);
            Theme.AjouterChamp(carte, "Prénom *", txtPrenom, ref y);
            Theme.AjouterChamp(carte, "Email *", txtEmail, ref y);
            Theme.AjouterChamp(carte, "Téléphone", txtTelephone, ref y);
            Theme.AjouterChamp(carte, "Nouveau mot de passe (vide = inchangé)", txtMotDePasse, ref y);

            var btnModifier = Theme.CreerBouton("✏ Enregistrer", Theme.Bleu, 200);
            var btnSupprimer = Theme.CreerBouton("🗑 Supprimer mon compte", Theme.Rouge, 210);
            btnModifier.Click += (s, e) => ModifierProfil();
            btnSupprimer.Click += (s, e) => SupprimerCompte();
            Theme.CreerRangeeBoutons(carte, y + 10, btnModifier, btnSupprimer);

            page.Controls.Add(carte);
            return page;
        }

        private void ChargerProfil()
        {
            var client = ChargerClient();
            txtNom.Text = client.Nom;
            txtPrenom.Text = client.Prenom;
            txtEmail.Text = client.Email;
            txtTelephone.Text = client.Telephone;
            txtMotDePasse.Clear();
        }

        private void ModifierProfil()
        {
            if (txtNom.Text.Trim() == "" || txtPrenom.Text.Trim() == "" || txtEmail.Text.Trim() == "")
            {
                Theme.Erreur("Le nom, le prénom et l'email sont obligatoires.");
                return;
            }
            if (!txtEmail.Text.Contains("@"))
            {
                Theme.Erreur("L'adresse email n'est pas valide.");
                return;
            }
            if (txtMotDePasse.Text != "" && txtMotDePasse.Text.Length < 4)
            {
                Theme.Erreur("Le mot de passe doit contenir au moins 4 caractères.");
                return;
            }

            var client = ChargerClient();
            client.Nom = txtNom.Text.Trim();
            client.Prenom = txtPrenom.Text.Trim();
            client.Email = txtEmail.Text.Trim();
            client.Telephone = txtTelephone.Text.Trim();
            if (txtMotDePasse.Text != "")
                client.MotDePasse = txtMotDePasse.Text;

            if (Enregistrer())
            {
                lblUtilisateur.Text = $"{client.NomComplet} · Client";
                txtMotDePasse.Clear();
                Theme.Info("Vos informations ont été enregistrées.");
            }
            else
            {
                ChargerProfil();     // on remet les valeurs de la base
            }
        }

        private void SupprimerCompte()
        {
            if (!Theme.Confirmer("Supprimer définitivement votre compte ?\n\nVos véhicules et vos réservations seront aussi supprimés."))
                return;

            var client = ChargerClient();
            db.Clients.Remove(client);
            if (Enregistrer())
            {
                Theme.Info("Votre compte a été supprimé.");
                Session.Deconnecter(this);
            }
        }

        // =====================================================================
        //  Onglet 2 : Mes véhicules
        // =====================================================================
        private TabPage CreerOngletVehicules()
        {
            var page = new TabPage("🚗  Mes véhicules") { BackColor = Theme.Fond, UseVisualStyleBackColor = false, Padding = new Padding(20) };

            Theme.StyliserGrille(grilleVehicules);
            grilleVehicules.SelectionChanged += (s, e) => AfficherVehiculeSelectionne();

            cmbType.Items.AddRange(new object[] { "Voiture", "Moto", "Utilitaire" });
            cmbType.SelectedIndex = 0;

            var barre = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 58, Padding = new Padding(0, 6, 0, 0) };
            barre.Controls.Add(PetitLabel("Immat."));
            barre.Controls.Add(txtImmat);
            barre.Controls.Add(PetitLabel("Marque"));
            barre.Controls.Add(txtMarque);
            barre.Controls.Add(PetitLabel("Modèle"));
            barre.Controls.Add(txtModele);
            barre.Controls.Add(cmbType);

            var btnAjouter = Theme.CreerBouton("➕ Ajouter", Theme.Vert, 120);
            var btnModifier = Theme.CreerBouton("✏ Modifier", Theme.Bleu, 120);
            var btnSupprimer = Theme.CreerBouton("🗑 Supprimer", Theme.Rouge, 130);
            var btnNouveau = Theme.CreerBouton("Nouveau", Theme.Gris, 100);
            btnAjouter.Click += (s, e) => AjouterVehicule();
            btnModifier.Click += (s, e) => ModifierVehicule();
            btnSupprimer.Click += (s, e) => SupprimerVehicule();
            btnNouveau.Click += (s, e) => ViderChampsVehicule();
            barre.Controls.Add(btnAjouter);
            barre.Controls.Add(btnModifier);
            barre.Controls.Add(btnSupprimer);
            barre.Controls.Add(btnNouveau);

            var titre = new Label { Text = "Mes véhicules", Font = new Font("Segoe UI Semibold", 12F), Dock = DockStyle.Top, Height = 30 };

            // Ordre d'ajout : le contrôle "Fill" d'abord, puis ceux collés en haut
            page.Controls.Add(grilleVehicules);
            page.Controls.Add(barre);
            page.Controls.Add(titre);
            return page;
        }

        private static Label PetitLabel(string texte) =>
            new Label { Text = texte, AutoSize = true, ForeColor = Theme.Gris, Margin = new Padding(6, 9, 2, 0) };

        private void ChargerVehicules()
        {
            grilleVehicules.DataSource = ChargerClient().Vehicules
                .OrderBy(v => v.Marque)
                .Select(v => new { v.Id, v.Immatriculation, v.Marque, Modèle = v.Modele, v.Type })
                .ToList();

            ViderChampsVehicule();      // la liste vient d'être rechargée : aucune ligne sélectionnée
        }

        /// <summary>Id du véhicule sélectionné dans la grille (null si aucune ligne sélectionnée).</summary>
        private int? VehiculeSelectionneId() =>
            grilleVehicules.SelectedRows.Count == 0 ? null : grilleVehicules.SelectedRows[0].Cells["Id"].Value as int?;

        private void AfficherVehiculeSelectionne()
        {
            if (grilleVehicules.SelectedRows.Count == 0 || !grilleVehicules.Columns.Contains("Immatriculation")) return;
            var ligne = grilleVehicules.SelectedRows[0];

            txtImmat.Text = ligne.Cells["Immatriculation"].Value?.ToString() ?? "";
            txtMarque.Text = ligne.Cells["Marque"].Value?.ToString() ?? "";
            txtModele.Text = ligne.Cells["Modèle"].Value?.ToString() ?? "";
            cmbType.Text = ligne.Cells["Type"].Value?.ToString() ?? "Voiture";
        }

        private bool ChampsVehiculeValides()
        {
            if (txtImmat.Text.Trim() == "" || txtMarque.Text.Trim() == "")
            {
                Theme.Erreur("L'immatriculation et la marque sont obligatoires.");
                return false;
            }
            return true;
        }

        private void AjouterVehicule()
        {
            if (!ChampsVehiculeValides()) return;
            var client = ChargerClient();

            try
            {
                // Méthode métier de la classe Client (refuse un doublon)
                client.AjouterVehicule(new Vehicule
                {
                    Immatriculation = txtImmat.Text.Trim().ToUpper(),
                    Marque = txtMarque.Text.Trim(),
                    Modele = txtModele.Text.Trim(),
                    Type = cmbType.Text
                });
            }
            catch (InvalidOperationException ex)
            {
                Theme.Erreur(ex.Message);
                return;
            }

            if (Enregistrer())
                ChargerVehicules();
        }

        private void ModifierVehicule()
        {
            int? id = VehiculeSelectionneId();
            if (id == null) { Theme.Erreur("Sélectionnez d'abord un véhicule."); return; }
            if (!ChampsVehiculeValides()) return;

            // On cherche dans les véhicules DU client : impossible de modifier celui d'un autre
            var client = ChargerClient();
            var vehicule = client.Vehicules.FirstOrDefault(v => v.Id == id);
            if (vehicule == null) return;

            string immat = txtImmat.Text.Trim().ToUpper();
            if (client.Vehicules.Any(v => v.Id != vehicule.Id && v.Immatriculation == immat))
            {
                Theme.Erreur("Ce véhicule est déjà enregistré.");
                return;
            }

            vehicule.Immatriculation = immat;
            vehicule.Marque = txtMarque.Text.Trim();
            vehicule.Modele = txtModele.Text.Trim();
            vehicule.Type = cmbType.Text;

            bool ok = Enregistrer();
            ChargerVehicules();
            if (ok) Theme.Info("Le véhicule a été modifié.");
        }

        private void SupprimerVehicule()
        {
            int? id = VehiculeSelectionneId();
            if (id == null) { Theme.Erreur("Sélectionnez d'abord un véhicule."); return; }

            var vehicule = ChargerClient().Vehicules.FirstOrDefault(v => v.Id == id);
            if (vehicule == null) return;
            if (!Theme.Confirmer($"Supprimer le véhicule {vehicule} ?\nSes réservations seront aussi supprimées.")) return;

            db.Vehicules.Remove(vehicule);
            if (Enregistrer())
                ChargerVehicules();
        }

        private void ViderChampsVehicule()
        {
            txtImmat.Clear(); txtMarque.Clear(); txtModele.Clear();
            cmbType.SelectedIndex = 0;
            grilleVehicules.ClearSelection();
        }
    }
}
