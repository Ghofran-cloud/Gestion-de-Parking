using System;
using System.Drawing;
using System.Windows.Forms;
using GestionParking.Models;

namespace GestionParking.Forms
{
    /// <summary>Petite fenêtre pour créer ou modifier un parking (nom, adresse, capacité).</summary>
    public class FormEditionParking : Form
    {
        private readonly TextBox txtNom = new TextBox();
        private readonly TextBox txtAdresse = new TextBox();
        private readonly NumericUpDown numCapacite = new NumericUpDown { Minimum = 1, Maximum = 5000, Value = 20 };

        public string Nom => txtNom.Text.Trim();
        public string Adresse => txtAdresse.Text.Trim();
        public int Capacite => (int)numCapacite.Value;

        /// <param name="parking">null = création ; sinon on modifie ce parking.</param>
        public FormEditionParking(Parking? parking)
        {
            Theme.AppliquerFenetre(this, parking == null ? "Nouveau parking" : "Modifier le parking", 460, 420);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            if (parking != null)
            {
                txtNom.Text = parking.Nom;
                txtAdresse.Text = parking.Adresse;
                numCapacite.Value = Math.Max(numCapacite.Minimum, Math.Min(numCapacite.Maximum, parking.Capacite));
            }

            var carte = new Panel { Location = new Point(20, 20), Size = new Size(400, 300), BackColor = Theme.Carte };
            int y = 20;
            Theme.AjouterChamp(carte, "Nom *", txtNom, ref y);
            Theme.AjouterChamp(carte, "Adresse *", txtAdresse, ref y);
            Theme.AjouterChamp(carte, "Capacité (nombre de places) *", numCapacite, ref y);

            var btnOk = Theme.CreerBouton("Enregistrer", Theme.Vert, 170);
            var btnAnnuler = Theme.CreerBouton("Annuler", Theme.Gris, 170);
            btnOk.Location = new Point(20, y + 10);
            btnAnnuler.Location = new Point(200, y + 10);
            btnOk.Click += (s, e) =>
            {
                if (Nom == "" || Adresse == "") { Theme.Erreur("Le nom et l'adresse sont obligatoires."); return; }
                DialogResult = DialogResult.OK;
            };
            btnAnnuler.Click += (s, e) => DialogResult = DialogResult.Cancel;
            carte.Controls.Add(btnOk);
            carte.Controls.Add(btnAnnuler);
            Controls.Add(carte);
            AcceptButton = btnOk;
        }
    }
}
