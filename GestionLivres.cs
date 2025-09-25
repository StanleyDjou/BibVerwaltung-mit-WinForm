using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionBibiotheque
{
    public partial class GestionLivres : Form
    {
        public GestionLivres()
        {
            InitializeComponent();
        }

        private void chargerLivres(DataGridView dataGridView)
        {
            using (var conn = Database.GestionConnection())
            {
                conn.Open();
                SQLiteDataAdapter da = new SQLiteDataAdapter("SELECT * FROM Livre", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView.DataSource = dt;
            }
        }

        private void chargerLivresPris()
        {
            using (var conn = Database.GestionConnection())
            {
                conn.Open();
                string query = @"SELECT empruntsLivres.idLivre, Livre.titre, empruntsLivres.nomUser, 
                                empruntsLivres.dateEmprunt, empruntsLivres.dateFin 
                         FROM empruntsLivres 
                         JOIN Livre ON empruntsLivres.idLivre = Livre.id 
                         WHERE empruntsLivres.Returned = 0";
                SQLiteDataAdapter da = new SQLiteDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewBack.DataSource = dt;
            }
        }


        private void GestionLivres_Load(object sender, EventArgs e)
        {
            groupBoxTake.Visible = false;
            groupBoxBack.Visible = false;
            chargerLivres(dataGridViewTake);
        }

        private void btnTakeBook_Click(object sender, EventArgs e)
        {
            tabControlLivre.SelectedTab = tabPageTake;
            chargerLivres(dataGridViewTake);
        }

        private void btnBackLivre_Click(object sender, EventArgs e)
        {
            tabControlLivre.SelectedTab = tabPageBack;
            chargerLivresPris();
        }

        private void tabPageTake_Click(object sender, EventArgs e)
        {

        }

        private void dataGridViewTake_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            groupBoxTake.Visible = true;
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewTake.Rows[e.RowIndex];

                txtIdTake.Text = row.Cells["id"].Value.ToString();
                txtTitreTake.Text = row.Cells["titre"].Value.ToString();
                txtGenreTake.Text = row.Cells["genre"].Value.ToString();
                txtAuteurTake.Text = row.Cells["auteur"].Value.ToString();
                txtQuantite.Text = row.Cells["quantite"].Value.ToString();


            }
        }

        private void Emprunter_Livre(int idLivre, string username)
        {
            using (var conn = Database.GestionConnection())
            {
                conn.Open();
                SQLiteTransaction transaction = conn.BeginTransaction();

                try
                {
                    SQLiteCommand cmdEmprunt = new SQLiteCommand("INSERT INTO empruntsLivres (idLivre, nomUser, dateEmprunt, dateFin, Returned) VALUES (@idLivre, @nomUser, @dateEmprunt, @dateFin, @Returned)", conn);

                    cmdEmprunt.Parameters.AddWithValue("@idLivre", idLivre);
                    cmdEmprunt.Parameters.AddWithValue("@nomUser", username);
                    cmdEmprunt.Parameters.AddWithValue("@dateEmprunt", DateTime.Now);
                    cmdEmprunt.Parameters.AddWithValue("@dateFin", DateTime.Now.AddDays(14));
                    cmdEmprunt.Parameters.AddWithValue("@Returned", false);

                    cmdEmprunt.ExecuteNonQuery();

                    SQLiteCommand cmdUpdate = new SQLiteCommand("UPDATE Livre set quantite = quantite -1 WHERE id = @id", conn);
                    cmdUpdate.Parameters.AddWithValue("@id", idLivre);

                    cmdUpdate.ExecuteNonQuery();

                    transaction.Commit();

                    MessageBox.Show("La transaction s'est bien passé. vous avez 14 jours pour restituer le livre ");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Impossible de terminer la transaction de l'emprunt ", ex.Message);
                }
            }
        }

        private void btnTake_Click(object sender, EventArgs e)
        {
            string nomLivre = txtTitreTake.Text;
            string username = txtUsernameTake.Text;

            if (string.IsNullOrEmpty(nomLivre) || string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Entrer le titre du livre associé à votre nom pour pouvoir emprunter un livre");
                return;
            }
            else
            {
                int idLivre = Convert.ToInt32(txtIdTake.Text);
                int quantite = Convert.ToInt32(txtQuantite.Text);

                if (quantite > 0)
                {
                    Emprunter_Livre(idLivre, username);
                    chargerLivres(dataGridViewTake);
                }
            }
        }

        private void dataGridViewBack_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            groupBoxBack.Visible = true;
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewBack.Rows[e.RowIndex];

                txtIdBack.Text = row.Cells["idLivre"].Value.ToString();
                txtTitreBack.Text = row.Cells["titre"].Value.ToString();
                txtDateEmpruntBack.Text = row.Cells["dateEmprunt"].Value.ToString();
                txtDateFin.Text = row.Cells["dateFin"].Value.ToString();
            }
        }

        private void btnBackBook_Click(object sender, EventArgs e)
        {
            string nomUser = nomUserBack.Text.Trim();
            string bookTitle = txtTitreBack.Text;

            if (string.IsNullOrEmpty(nomUser) || string.IsNullOrEmpty(bookTitle))
            {
                MessageBox.Show("Veuillez sélectionner un livre et entrer votre nom.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var conn = Database.GestionConnection())
            {
                conn.Open();
                string query = @"SELECT idLivre, dateFin FROM empruntsLivres 
                         JOIN Livre ON empruntsLivres.idLivre = Livre.id 
                         WHERE Livre.titre = @titre AND empruntsLivres.nomUser = @nomUser AND empruntsLivres.Returned = 0";

                SQLiteCommand cmd = new SQLiteCommand(query, conn);
                cmd.Parameters.AddWithValue("@titre", bookTitle);
                cmd.Parameters.AddWithValue("@nomUser", nomUser);

                SQLiteDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    int idEmprunt = reader.GetInt32(0);
                    DateTime dateFin = reader.GetDateTime(1);

                    if (DateTime.Now > dateFin) // Vérifier si la date limite est dépassée
                    {
                        MessageBox.Show("La date limite de retour est dépassée. Une amende sera appliquée.", "Avertissement", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        // Vous pouvez ici ajouter une logique pour gérer l’amende
                    }

                    reader.Close();

                    // Afficher une confirmation
                    DialogResult dialog = MessageBox.Show("Confirmez-vous la restitution du livre ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialog == DialogResult.Yes)
                    {
                        RestituerLivre(idEmprunt, bookTitle);
                        chargerLivresPris();
                    }
                }
                else
                {
                    MessageBox.Show("Aucun emprunt trouvé pour cet utilisateur et ce livre.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void RestituerLivre(int idEmprunt, string bookTitle)
        {
            using (var conn = Database.GestionConnection())
            {
                conn.Open();
                SQLiteTransaction transaction = conn.BeginTransaction();

                try
                {
                    // Vérifier si l'utilisateur a emprunté ce livre
                    SQLiteCommand checkCmd = new SQLiteCommand(@"SELECT id FROM empruntsLivres 
                                                         WHERE idLivre = @idLivre AND nomUser = @nomUser AND Returned = 0", conn);
                    checkCmd.Parameters.AddWithValue("@idLivre", idEmprunt);
                    checkCmd.Parameters.AddWithValue("@nomUser", nomUserBack.Text);

                    object result = checkCmd.ExecuteScalar();

                    if (result == null)
                    {
                        MessageBox.Show("Aucun emprunt trouvé pour cet utilisateur et ce livre.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Marquer le livre comme restitué pour cet utilisateur spécifique
                    SQLiteCommand cmdReturn = new SQLiteCommand(@"UPDATE empruntsLivres SET Returned = 1 
                                                          WHERE idLivre = @idLivre AND nomUser = @nomUser", conn);
                    cmdReturn.Parameters.AddWithValue("@idLivre", idEmprunt);
                    cmdReturn.Parameters.AddWithValue("@nomUser", nomUserBack.Text);
                    cmdReturn.ExecuteNonQuery();

                    // Augmenter la quantité du livre
                    SQLiteCommand cmdUpdate = new SQLiteCommand("UPDATE Livre SET quantite = quantite + 1 WHERE titre = @titre", conn);
                    cmdUpdate.Parameters.AddWithValue("@titre", bookTitle);
                    cmdUpdate.ExecuteNonQuery();

                    transaction.Commit();

                    MessageBox.Show("Livre restitué avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Recharger la liste des livres empruntés
                    chargerLivresPris();

                    // Réinitialiser les champs
                    nomUserBack.Text = "";
                    groupBoxBack.Visible = false;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Erreur lors de la restitution.", ex.Message);
                }
            }
        }



    }
}
