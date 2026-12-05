using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GestionParking.Data;
using GestionParking.Models;

namespace GestionParking.Forms
{
    /// <summary>
    /// Premier écran : l'utilisateur s'identifie. Selon le type réel de l'objet retrouvé
    /// dans la base (Administrateur ou Client), Program ouvre le bon écran.
    /// </summary>
    public class FormLogin : Form
    {
        private readonly TextBox txtEmail = new TextBox();
        private readonly TextBox txtMotDePasse = new TextBox { UseSystemPasswordChar = true };

        public FormLogin()
        {
            Theme.AppliquerFenetre(this, "Connexion", 520, 640);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var carte = new Panel { Location = new Point(40, 110), Size = new Size(440, 450), BackColor = Theme.Carte };
            carte.Controls.Add(new Label { Text = "Connexion", Font = new Font("Segoe UI Semibold", 13F), AutoSize = true, Location = new Point(20, 16) });

            int y = 60;
            Theme.AjouterChamp(carte, "Email", txtEmail, ref y);
            Theme.AjouterChamp(carte, "Mot de passe", txtMotDePasse, ref y);

            var btnConnexion = Theme.CreerBouton("Se connecter", Theme.Bleu, 390);
            btnConnexion.Location = new Point(20, y + 5);
            btnConnexion.Click += (s, e) => SeConnecter();
            carte.Controls.Add(btnConnexion);

            carte.Controls.Add(new Label
            {
                Text = "Pas encore de compte ?", ForeColor = Theme.Gris, AutoSize = true,
                Location = new Point(20, y + 62)
            });
            var btnInscription = Theme.CreerBouton("Créer un compte client", Theme.Vert, 390);
            btnInscription.Location = new Point(20, y + 88);
            btnInscription.Click += (s, e) => OuvrirInscription();
            carte.Controls.Add(btnInscription);

            carte.Controls.Add(new Label
            {
                Text = "Compte administrateur de démonstration :\nadmin@parking.fr / admin123",
                ForeColor = Theme.Gris, Font = new Font("Segoe UI", 8.5F),
                Size = new Size(390, 75), Location = new Point(20, y + 140)
            });

            Controls.Add(carte);
            Controls.Add(Theme.CreerEntete("🅿  Gestion de Parking", "Identifiez-vous pour accéder à votre espace"));

            AcceptButton = btnConnexion;     // la touche Entrée valide la connexion
        }

        private void SeConnecter()
        {
            string email = txtEmail.Text.Trim();
            if (email == "" || txtMotDePasse.Text == "")
            {
                Theme.Erreur("Saisissez votre email et votre mot de passe.");
                return;
            }

            using var db = new ParkingContext();
            string recherche = email.ToLower();

            // La table "Utilisateurs" contient clients ET administrateurs :
            // EF renvoie directement un objet Client ou un objet Administrateur (colonne Discriminator).
            Utilisateur? utilisateur = db.Utilisateurs.FirstOrDefault(u => u.Email.ToLower() == recherche);

            if (utilisateur == null || !utilisateur.SeConnecter(email, txtMotDePasse.Text))
            {
                Theme.Erreur("Email ou mot de passe incorrect.");
                txtMotDePasse.Clear();
                txtMotDePasse.Focus();
                return;
            }

            Session.Ouvrir(utilisateur);
            DialogResult = DialogResult.OK;          // ferme la fenêtre ; Program choisit l'écran suivant
        }

        private void OuvrirInscription()
        {
            using var f = new FormInscription();
            if (f.ShowDialog(this) == DialogResult.OK)
            {
                txtEmail.Text = f.EmailCree ?? "";
                txtMotDePasse.Clear();
                txtMotDePasse.Focus();
            }
        }
    }
}
