using System;
using System.Drawing;
using System.Windows.Forms;
using GestionParking.Data;
using GestionParking.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionParking.Forms
{
    /// <summary>
    /// Création d'un compte CLIENT (un administrateur ne peut pas s'inscrire seul).
    /// </summary>
    public class FormInscription : Form
    {
        private readonly TextBox txtNom = new TextBox();
        private readonly TextBox txtPrenom = new TextBox();
        private readonly TextBox txtEmail = new TextBox();
        private readonly TextBox txtTelephone = new TextBox();
        private readonly TextBox txtMotDePasse = new TextBox { UseSystemPasswordChar = true };
        private readonly TextBox txtConfirmation = new TextBox { UseSystemPasswordChar = true };

        /// <summary>Email du compte créé (pour le pré-remplir dans l'écran de connexion).</summary>
        public string? EmailCree { get; private set; }

        public FormInscription()
        {
            Theme.AppliquerFenetre(this, "Créer un compte", 520, 720);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var carte = new Panel { Location = new Point(40, 110), Size = new Size(440, 500), BackColor = Theme.Carte };
            carte.Controls.Add(new Label { Text = "Nouveau client", Font = new Font("Segoe UI Semibold", 13F), AutoSize = true, Location = new Point(20, 16) });

            int y = 60;
            Theme.AjouterChamp(carte, "Nom *", txtNom, ref y);
            Theme.AjouterChamp(carte, "Prénom *", txtPrenom, ref y);
            Theme.AjouterChamp(carte, "Email *", txtEmail, ref y);
            Theme.AjouterChamp(carte, "Téléphone", txtTelephone, ref y);
            Theme.AjouterChamp(carte, "Mot de passe * (4 caractères minimum)", txtMotDePasse, ref y);
            Theme.AjouterChamp(carte, "Confirmer le mot de passe *", txtConfirmation, ref y);

            var btnCreer = Theme.CreerBouton("➕ Créer mon compte", Theme.Vert, 190);
            var btnAnnuler = Theme.CreerBouton("Annuler", Theme.Gris, 190);
            btnCreer.Location = new Point(20, y + 5);
            btnAnnuler.Location = new Point(220, y + 5);
            btnCreer.Click += (s, e) => Creer();
            btnAnnuler.Click += (s, e) => DialogResult = DialogResult.Cancel;
            carte.Controls.Add(btnCreer);
            carte.Controls.Add(btnAnnuler);

            Controls.Add(carte);
            Controls.Add(Theme.CreerEntete("👤  Créer un compte", "Renseignez vos informations"));
            AcceptButton = btnCreer;
        }

        private void Creer()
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
            if (txtMotDePasse.Text.Length < 4)
            {
                Theme.Erreur("Le mot de passe doit contenir au moins 4 caractères.");
                return;
            }
            if (txtMotDePasse.Text != txtConfirmation.Text)
            {
                Theme.Erreur("Les deux mots de passe sont différents.");
                return;
            }

            try
            {
                using var db = new ParkingContext();
                db.Clients.Add(new Client
                {
                    Nom = txtNom.Text.Trim(),
                    Prenom = txtPrenom.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Telephone = txtTelephone.Text.Trim(),
                    MotDePasse = txtMotDePasse.Text
                });
                db.SaveChanges();
            }
            catch (DbUpdateException)
            {
                Theme.Erreur("Cet email est déjà utilisé.");
                return;
            }

            EmailCree = txtEmail.Text.Trim();
            Theme.Info("Votre compte a été créé. Vous pouvez vous connecter.");
            DialogResult = DialogResult.OK;
        }
    }
}
