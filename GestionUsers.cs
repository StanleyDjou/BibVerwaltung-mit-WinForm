using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;

namespace GestionBibiotheque
{
    public partial class GestionUsers : Form
    {

        public void anuller()
        {
            nom.Text = "";
            prenom.Text = "";
            email.Text = "";
            statut.Text = "";
            password.Text = "";
        }

        public void annulerUpdate()
        {
            txtnomEdit.Text = "";
            txtPrenomEdit.Text = "";
            txtEmailEdit.Text = "";
            txtStatutEdit.Text = "";
            txtPasswordEdit.Text = "";
        }
        public void annulerDelete()
        {
            txtNomDelete.Text = "";
            txtPrenomDelete.Text = "";
            txtEmailDelete.Text = "";
            txtStatutDelete.Text = "";
            txtPasswordDelete.Text = "";
        }



        public void chargerInfos(DataGridView dataGridView)
        {
            using (var conn = Database.GestionConnection())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM users";
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur : {ex.Message}");
                }
            }
        }
        public GestionUsers()
        {
            InitializeComponent();
        }

        private void GestionUsers_Load(object sender, EventArgs e)
        {
            tabControlUser.SelectedTab = tabPageAdd;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            tabControlUser.SelectedTab = tabPageAdd;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            anuller();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            tabControlUser.SelectedTab = tabPageEdit;
            chargerInfos(dataGridViewEdit);
        }

        private void btnCreate_Click_1(object sender, EventArgs e)
        {
            string nomUser = nom.Text;
            string prenomUser = prenom.Text;
            string emailUser = email.Text;
            string statutUser = statut.Text;
            string passwordUser = password.Text;

            using (var connection = Database.GestionConnection())
            {
                try
                {
                    connection.Open();
                    string query = "INSERT INTO users(nom, prenom, email, statut, password) VALUES(@nom, @prenom, @email, @statut, @password)";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@nom", nomUser);
                        cmd.Parameters.AddWithValue("@prenom", prenomUser);
                        cmd.Parameters.AddWithValue("@email", emailUser);
                        cmd.Parameters.AddWithValue("@statut", statutUser);
                        cmd.Parameters.AddWithValue("@password", passwordUser);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Utilisateur ajouté avec succès");
                        anuller();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur :" + ex.Message);
                }
            }
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            anuller();
        }

        private void dataGridViewEdit_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewEdit.Rows[e.RowIndex];

                txtIdEdit.Text = row.Cells["id"].Value.ToString();
                txtnomEdit.Text = row.Cells["nom"].Value.ToString();
                txtPrenomEdit.Text = row.Cells["prenom"].Value.ToString();
                txtStatutEdit.SelectedItem = row.Cells["statut"].Value.ToString();
                txtEmailEdit.Text = row.Cells["email"].Value.ToString();
                txtPasswordEdit.Text = row.Cells["password"].Value.ToString();
            }
        }

        private void btnUpdateUser_Click(object sender, EventArgs e)
        {
            using (var conn = Database.GestionConnection())
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE users SET nom=@nom, prenom=@prenom, statut=@statut, email=@email, password=@password WHERE id=@id";
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", txtIdEdit.Text);
                        cmd.Parameters.AddWithValue("@nom", txtnomEdit.Text);
                        cmd.Parameters.AddWithValue("@prenom", txtPrenomEdit.Text);
                        cmd.Parameters.AddWithValue("@statut", txtStatutEdit.Text);
                        cmd.Parameters.AddWithValue("@email", txtEmailEdit.Text);
                        cmd.Parameters.AddWithValue("@password", txtPasswordEdit.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Utilisateur modifié avec succès !");
                        chargerInfos(dataGridViewEdit);
                        annulerUpdate();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur : {ex.Message}");
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            tabControlUser.SelectedTab = tabPageDelete;
            chargerInfos(dataGridViewDelete);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            annulerDelete();
        }

        private void btnCancelUpdate_Click(object sender, EventArgs e)
        {
            annulerUpdate();
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {

            using (var conn = Database.GestionConnection())
            {
                try
                {
                    conn.Open();
                    string query = "DELETE FROM users WHERE id=@id";
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", txtIdDelete.Text);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Utilisateur supprimé avec succès !");
                        annulerDelete();
                        chargerInfos(dataGridViewDelete);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur : {ex.Message}");
                }
            }

        }

        private void dataGridViewDelete_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewDelete.Rows[e.RowIndex];

                txtIdDelete.Text = row.Cells["id"].Value.ToString();
                txtNomDelete.Text = row.Cells["nom"].Value.ToString();
                txtPrenomDelete.Text = row.Cells["prenom"].Value.ToString();
                txtStatutDelete.Text = row.Cells["statut"].Value.ToString();
                txtEmailDelete.Text = row.Cells["email"].Value.ToString();
                txtPasswordDelete.Text = row.Cells["password"].Value.ToString();
            }
        }

        private void btnAll_Click(object sender, EventArgs e)
        {
            tabControlUser.SelectedTab = tabPageVoirTout;
            chargerInfos(dataGridViewSee);
        }

        private void tabPageAdd_Click(object sender, EventArgs e)
        {

        }
    }

    public class Database
    {
        private static string connectionString = "Data source=bd.db;Version=3";
        public static SQLiteConnection GestionConnection()
        {
            return new SQLiteConnection(connectionString);
        }
    }
}
