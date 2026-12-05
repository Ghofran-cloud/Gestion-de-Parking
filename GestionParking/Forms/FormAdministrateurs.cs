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
    /// Gestion des comptes administrateurs (CRUD). Réservé aux administrateurs :
    /// c'est ici qu'on crée un nouvel administrateur (le formulaire d'inscription ne crée que des clients).
    /// </summary>
    public class FormAdministrateurs : Form
    {
        private readonly ParkingContext db = new ParkingContext();
        private readonly DataGridView grille = new DataGridView();

        private readonly TextBox txtNom = new TextBox();
        private readonly TextBox txtPrenom = new TextBox();
        private readonly TextBox txtEmail = new TextBox();
        private readonly TextBox txtRole = new TextBox();
        private readonly TextBox txtMotDePasse = new TextBox { UseSystemPasswordChar = true };

        public FormAdministrateurs()
        {
            if (!Session.EstAdministrateur)
                throw new UnauthorizedAccessException("Accès réservé aux administrateurs.");

            Theme.AppliquerFenetre(this, "Gestion des administrateurs", 1150, 680);
            ConstruireInterface();
            Charger();
            FormClosed += (s, e) => db.Dispose();
        }

        private void ConstruireInterface()
        {
            var centre = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
            Theme.StyliserGrille(grille);
            grille.SelectionChanged += (s, e) => AfficherSelection();
            centre.Controls.Add(grille);
            Controls.Add(centre);

            var panneau = Theme.CreerPanneauDroite("Fiche administrateur");
            int y = 60;
            Theme.AjouterChamp(panneau, "Nom *", txtNom, ref y);
            Theme.AjouterChamp(panneau, "Prénom *", txtPrenom, ref y);
            Theme.AjouterChamp(panneau, "Email *", txtEmail, ref y);
            Theme.AjouterChamp(panneau, "Rôle (ex : Admin)", txtRole, ref y);
            Theme.AjouterChamp(panneau, "Mot de passe * (vide = inchangé)", txtMotDePasse, ref y);

            var btnAjouter = Theme.CreerBouton("➕ Ajouter", Theme.Vert);
            var btnModifier = Theme.CreerBouton("✏ Modifier", Theme.Bleu);
            var btnSupprimer = Theme.CreerBouton("🗑 Supprimer", Theme.Rouge);
            var btnNouveau = Theme.CreerBouton("Nouveau", Theme.Gris);
            btnAjouter.Click += (s, e) => Ajouter();
            btnModifier.Click += (s, e) => Modifier();
            btnSupprimer.Click += (s, e) => Supprimer();
            btnNouveau.Click += (s, e) => ViderFormulaire();
            Theme.CreerRangeeBoutons(panneau, y + 10, btnAjouter, btnModifier, btnSupprimer, btnNouveau);
            Controls.Add(panneau);

            Controls.Add(Theme.CreerEntete("🛡  Administrateurs", "Créez, modifiez ou supprimez les comptes administrateurs"));
        }

        // ----- Lecture -----
        private void Charger()
        {
            grille.DataSource = db.Administrateurs
                .Include(a => a.Parkings)
                .OrderBy(a => a.Nom)
                .ToList()
                .Select(a => new
                {
                    a.Id,
                    a.Nom,
                    Prénom = a.Prenom,
                    a.Email,
                    Rôle = a.Role,
                    Parkings = a.Parkings.Count
                })
                .ToList();

            ViderFormulaire();      // la liste vient d'être rechargée : aucune ligne sélectionnée
        }

        private int? IdSelectionne() =>
            grille.SelectedRows.Count == 0 ? null : grille.SelectedRows[0].Cells["Id"].Value as int?;

        private Administrateur? Selectionne()
        {
            int? id = IdSelectionne();
            return id == null ? null : db.Administrateurs.Include(a => a.Parkings).FirstOrDefault(a => a.Id == id);
        }

        private void AfficherSelection()
        {
            var a = Selectionne();
            if (a == null) return;
            txtNom.Text = a.Nom;
            txtPrenom.Text = a.Prenom;
            txtEmail.Text = a.Email;
            txtRole.Text = a.Role;
            txtMotDePasse.Clear();
        }

        // ----- Création / modification / suppression -----
        private bool Valide(bool motDePasseObligatoire)
        {
            if (txtNom.Text.Trim() == "" || txtPrenom.Text.Trim() == "" || txtEmail.Text.Trim() == "")
            {
                Theme.Erreur("Le nom, le prénom et l'email sont obligatoires.");
                return false;
            }
            if (!txtEmail.Text.Contains("@"))
            {
                Theme.Erreur("L'adresse email n'est pas valide.");
                return false;
            }
            if (motDePasseObligatoire && txtMotDePasse.Text.Length < 4)
            {
                Theme.Erreur("Le mot de passe est obligatoire (4 caractères minimum).");
                return false;
            }
            if (!motDePasseObligatoire && txtMotDePasse.Text != "" && txtMotDePasse.Text.Length < 4)
            {
                Theme.Erreur("Le mot de passe doit contenir au moins 4 caractères.");
                return false;
            }
            return true;
        }

        private void Ajouter()
        {
            if (!Valide(motDePasseObligatoire: true)) return;

            db.Administrateurs.Add(new Administrateur
            {
                Nom = txtNom.Text.Trim(),
                Prenom = txtPrenom.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Role = txtRole.Text.Trim() == "" ? "Admin" : txtRole.Text.Trim(),
                MotDePasse = txtMotDePasse.Text
            });
            if (Enregistrer())
            {
                Theme.Info("L'administrateur a été ajouté.");
                Charger();
            }
        }

        private void Modifier()
        {
            var a = Selectionne();
            if (a == null) { Theme.Erreur("Sélectionnez d'abord un administrateur."); return; }
            if (!Valide(motDePasseObligatoire: false)) return;

            a.Nom = txtNom.Text.Trim();
            a.Prenom = txtPrenom.Text.Trim();
            a.Email = txtEmail.Text.Trim();
            a.Role = txtRole.Text.Trim() == "" ? "Admin" : txtRole.Text.Trim();
            if (txtMotDePasse.Text != "")
                a.MotDePasse = txtMotDePasse.Text;

            if (Enregistrer())
            {
                Theme.Info("Les modifications ont été enregistrées.");
                Charger();
            }
            else
            {
                Charger();
            }
        }

        private void Supprimer()
        {
            var a = Selectionne();
            if (a == null) { Theme.Erreur("Sélectionnez d'abord un administrateur."); return; }

            if (a.Id == Session.Utilisateur?.Id)
            {
                Theme.Erreur("Vous ne pouvez pas supprimer votre propre compte.");
                return;
            }
            if (db.Administrateurs.Count() <= 1)
            {
                Theme.Erreur("Il doit rester au moins un administrateur.");
                return;
            }
            if (!Theme.Confirmer($"Supprimer l'administrateur {a.NomComplet} ?\n\nLes parkings qu'il gère ne sont pas supprimés."))
                return;

            db.Administrateurs.Remove(a);
            if (Enregistrer())
                Charger();
        }

        private bool Enregistrer()
        {
            try
            {
                db.SaveChanges();
                return true;
            }
            catch (DbUpdateException)
            {
                Theme.Erreur("Enregistrement impossible : cet email est déjà utilisé.");
                db.ChangeTracker.Clear();
                return false;
            }
        }

        private void ViderFormulaire()
        {
            txtNom.Clear(); txtPrenom.Clear(); txtEmail.Clear(); txtRole.Clear(); txtMotDePasse.Clear();
            grille.ClearSelection();
        }
    }
}
