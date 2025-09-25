namespace GestionBibiotheque
{
    partial class GestionLivres
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            btnBackLivre = new Button();
            btnTakeBook = new Button();
            tabControlLivre = new TabControl();
            tabPageTake = new TabPage();
            groupBoxTake = new GroupBox();
            txtQuantite = new TextBox();
            btnTake = new Button();
            txtUsernameTake = new TextBox();
            disponible = new Label();
            label1 = new Label();
            txtTitreTake = new TextBox();
            txtGenreTake = new TextBox();
            txtAuteurTake = new TextBox();
            txtIdTake = new TextBox();
            dataGridViewTake = new DataGridView();
            tabPageBack = new TabPage();
            groupBoxBack = new GroupBox();
            btnBackBook = new Button();
            nomUserBack = new TextBox();
            txtIdBack = new TextBox();
            txtDateEmpruntBack = new TextBox();
            txtDateFin = new TextBox();
            txtTitreBack = new TextBox();
            dataGridViewBack = new DataGridView();
            panel1.SuspendLayout();
            tabControlLivre.SuspendLayout();
            tabPageTake.SuspendLayout();
            groupBoxTake.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTake).BeginInit();
            tabPageBack.SuspendLayout();
            groupBoxBack.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBack).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.SandyBrown;
            panel1.Controls.Add(btnBackLivre);
            panel1.Controls.Add(btnTakeBook);
            panel1.Location = new Point(3, 1);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(310, 900);
            panel1.TabIndex = 0;
            // 
            // btnBackLivre
            // 
            btnBackLivre.Location = new Point(0, 225);
            btnBackLivre.Margin = new Padding(4, 3, 4, 3);
            btnBackLivre.Name = "btnBackLivre";
            btnBackLivre.Size = new Size(310, 51);
            btnBackLivre.TabIndex = 1;
            btnBackLivre.Text = "Restituer un livre";
            btnBackLivre.UseVisualStyleBackColor = true;
            btnBackLivre.Click += btnBackLivre_Click;
            // 
            // btnTakeBook
            // 
            btnTakeBook.Location = new Point(0, 124);
            btnTakeBook.Margin = new Padding(4, 3, 4, 3);
            btnTakeBook.Name = "btnTakeBook";
            btnTakeBook.Size = new Size(310, 51);
            btnTakeBook.TabIndex = 0;
            btnTakeBook.Text = "Emprunter un livre";
            btnTakeBook.UseVisualStyleBackColor = true;
            btnTakeBook.Click += btnTakeBook_Click;
            // 
            // tabControlLivre
            // 
            tabControlLivre.Controls.Add(tabPageTake);
            tabControlLivre.Controls.Add(tabPageBack);
            tabControlLivre.Location = new Point(348, 60);
            tabControlLivre.Name = "tabControlLivre";
            tabControlLivre.SelectedIndex = 0;
            tabControlLivre.Size = new Size(1313, 743);
            tabControlLivre.TabIndex = 1;
            // 
            // tabPageTake
            // 
            tabPageTake.Controls.Add(groupBoxTake);
            tabPageTake.Controls.Add(dataGridViewTake);
            tabPageTake.Location = new Point(4, 34);
            tabPageTake.Name = "tabPageTake";
            tabPageTake.Padding = new Padding(3);
            tabPageTake.Size = new Size(1305, 705);
            tabPageTake.TabIndex = 0;
            tabPageTake.Text = "Emprunter un livre";
            tabPageTake.UseVisualStyleBackColor = true;
            tabPageTake.Click += tabPageTake_Click;
            // 
            // groupBoxTake
            // 
            groupBoxTake.Controls.Add(txtQuantite);
            groupBoxTake.Controls.Add(btnTake);
            groupBoxTake.Controls.Add(txtUsernameTake);
            groupBoxTake.Controls.Add(disponible);
            groupBoxTake.Controls.Add(label1);
            groupBoxTake.Controls.Add(txtTitreTake);
            groupBoxTake.Controls.Add(txtGenreTake);
            groupBoxTake.Controls.Add(txtAuteurTake);
            groupBoxTake.Controls.Add(txtIdTake);
            groupBoxTake.Location = new Point(100, 48);
            groupBoxTake.Name = "groupBoxTake";
            groupBoxTake.Size = new Size(982, 357);
            groupBoxTake.TabIndex = 2;
            groupBoxTake.TabStop = false;
            groupBoxTake.Text = "Informations sur le livre selectionné";
            // 
            // txtQuantite
            // 
            txtQuantite.Enabled = false;
            txtQuantite.Location = new Point(875, 42);
            txtQuantite.Name = "txtQuantite";
            txtQuantite.Size = new Size(101, 34);
            txtQuantite.TabIndex = 9;
            // 
            // btnTake
            // 
            btnTake.BackColor = Color.DeepSkyBlue;
            btnTake.Location = new Point(451, 217);
            btnTake.Name = "btnTake";
            btnTake.Size = new Size(296, 69);
            btnTake.TabIndex = 8;
            btnTake.Text = "Emprunter";
            btnTake.UseVisualStyleBackColor = false;
            btnTake.Click += btnTake_Click;
            // 
            // txtUsernameTake
            // 
            txtUsernameTake.Location = new Point(31, 236);
            txtUsernameTake.Name = "txtUsernameTake";
            txtUsernameTake.PlaceholderText = "Entrer votre nom pour terminer";
            txtUsernameTake.Size = new Size(353, 34);
            txtUsernameTake.TabIndex = 7;
            // 
            // disponible
            // 
            disponible.AutoSize = true;
            disponible.Font = new Font("Century Schoolbook", 14F, FontStyle.Bold);
            disponible.Location = new Point(556, 110);
            disponible.Name = "disponible";
            disponible.Size = new Size(67, 34);
            disponible.TabIndex = 6;
            disponible.Text = "Oui";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Schoolbook", 14F, FontStyle.Bold);
            label1.Location = new Point(281, 110);
            label1.Name = "label1";
            label1.Size = new Size(269, 34);
            label1.TabIndex = 5;
            label1.Text = "Livre disponible :";
            // 
            // txtTitreTake
            // 
            txtTitreTake.Enabled = false;
            txtTitreTake.Location = new Point(242, 42);
            txtTitreTake.Name = "txtTitreTake";
            txtTitreTake.Size = new Size(357, 34);
            txtTitreTake.TabIndex = 4;
            // 
            // txtGenreTake
            // 
            txtGenreTake.Enabled = false;
            txtGenreTake.Location = new Point(617, 42);
            txtGenreTake.Name = "txtGenreTake";
            txtGenreTake.Size = new Size(246, 34);
            txtGenreTake.TabIndex = 3;
            // 
            // txtAuteurTake
            // 
            txtAuteurTake.Enabled = false;
            txtAuteurTake.Location = new Point(13, 110);
            txtAuteurTake.Name = "txtAuteurTake";
            txtAuteurTake.Size = new Size(198, 34);
            txtAuteurTake.TabIndex = 2;
            // 
            // txtIdTake
            // 
            txtIdTake.Enabled = false;
            txtIdTake.Location = new Point(13, 42);
            txtIdTake.Name = "txtIdTake";
            txtIdTake.Size = new Size(150, 34);
            txtIdTake.TabIndex = 0;
            // 
            // dataGridViewTake
            // 
            dataGridViewTake.BackgroundColor = Color.PeachPuff;
            dataGridViewTake.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTake.Location = new Point(113, 436);
            dataGridViewTake.Name = "dataGridViewTake";
            dataGridViewTake.RowHeadersWidth = 62;
            dataGridViewTake.Size = new Size(982, 225);
            dataGridViewTake.TabIndex = 1;
            dataGridViewTake.CellClick += dataGridViewTake_CellClick;
            // 
            // tabPageBack
            // 
            tabPageBack.Controls.Add(groupBoxBack);
            tabPageBack.Controls.Add(dataGridViewBack);
            tabPageBack.Location = new Point(4, 34);
            tabPageBack.Name = "tabPageBack";
            tabPageBack.Padding = new Padding(3);
            tabPageBack.Size = new Size(1305, 705);
            tabPageBack.TabIndex = 1;
            tabPageBack.Text = "Restituer un livre";
            tabPageBack.UseVisualStyleBackColor = true;
            // 
            // groupBoxBack
            // 
            groupBoxBack.Controls.Add(btnBackBook);
            groupBoxBack.Controls.Add(nomUserBack);
            groupBoxBack.Controls.Add(txtIdBack);
            groupBoxBack.Controls.Add(txtDateEmpruntBack);
            groupBoxBack.Controls.Add(txtDateFin);
            groupBoxBack.Controls.Add(txtTitreBack);
            groupBoxBack.Location = new Point(41, 31);
            groupBoxBack.Name = "groupBoxBack";
            groupBoxBack.Size = new Size(967, 384);
            groupBoxBack.TabIndex = 2;
            groupBoxBack.TabStop = false;
            groupBoxBack.Text = "Informations sur le livre selectionné";
            // 
            // btnBackBook
            // 
            btnBackBook.BackColor = Color.FromArgb(255, 192, 128);
            btnBackBook.Location = new Point(530, 264);
            btnBackBook.Name = "btnBackBook";
            btnBackBook.Size = new Size(293, 71);
            btnBackBook.TabIndex = 5;
            btnBackBook.Text = "Restituer";
            btnBackBook.UseVisualStyleBackColor = false;
            btnBackBook.Click += btnBackBook_Click;
            // 
            // nomUserBack
            // 
            nomUserBack.Location = new Point(47, 278);
            nomUserBack.Name = "nomUserBack";
            nomUserBack.PlaceholderText = "Saisir votre nom pour terminer";
            nomUserBack.Size = new Size(328, 34);
            nomUserBack.TabIndex = 4;
            // 
            // txtIdBack
            // 
            txtIdBack.Enabled = false;
            txtIdBack.Location = new Point(6, 54);
            txtIdBack.Name = "txtIdBack";
            txtIdBack.Size = new Size(79, 34);
            txtIdBack.TabIndex = 3;
            // 
            // txtDateEmpruntBack
            // 
            txtDateEmpruntBack.Enabled = false;
            txtDateEmpruntBack.Location = new Point(478, 54);
            txtDateEmpruntBack.Name = "txtDateEmpruntBack";
            txtDateEmpruntBack.Size = new Size(249, 34);
            txtDateEmpruntBack.TabIndex = 2;
            // 
            // txtDateFin
            // 
            txtDateFin.Enabled = false;
            txtDateFin.Location = new Point(161, 144);
            txtDateFin.Name = "txtDateFin";
            txtDateFin.Size = new Size(249, 34);
            txtDateFin.TabIndex = 1;
            // 
            // txtTitreBack
            // 
            txtTitreBack.Enabled = false;
            txtTitreBack.Location = new Point(161, 54);
            txtTitreBack.Name = "txtTitreBack";
            txtTitreBack.Size = new Size(249, 34);
            txtTitreBack.TabIndex = 0;
            // 
            // dataGridViewBack
            // 
            dataGridViewBack.AllowUserToOrderColumns = true;
            dataGridViewBack.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.ColumnHeader;
            dataGridViewBack.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewBack.BackgroundColor = Color.PeachPuff;
            dataGridViewBack.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewBack.Location = new Point(50, 434);
            dataGridViewBack.Name = "dataGridViewBack";
            dataGridViewBack.RowHeadersWidth = 62;
            dataGridViewBack.Size = new Size(929, 257);
            dataGridViewBack.TabIndex = 0;
            dataGridViewBack.CellClick += dataGridViewBack_CellClick;
            // 
            // GestionLivres
            // 
            AutoScaleDimensions = new SizeF(13F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1924, 913);
            Controls.Add(tabControlLivre);
            Controls.Add(panel1);
            Font = new Font("Century Gothic", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "GestionLivres";
            Text = "GestionLivres";
            Load += GestionLivres_Load;
            panel1.ResumeLayout(false);
            tabControlLivre.ResumeLayout(false);
            tabPageTake.ResumeLayout(false);
            groupBoxTake.ResumeLayout(false);
            groupBoxTake.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTake).EndInit();
            tabPageBack.ResumeLayout(false);
            groupBoxBack.ResumeLayout(false);
            groupBoxBack.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBack).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnTakeBook;
        private Button btnBackLivre;
        private TabControl tabControlLivre;
        private TabPage tabPageTake;
        private TabPage tabPageBack;
        private DataGridView dataGridViewBack;
        private DataGridView dataGridViewTake;
        private GroupBox groupBoxTake;
        private TextBox txtIdTake;
        private TextBox txtTitreTake;
        private TextBox txtGenreTake;
        private TextBox txtAuteurTake;
        private Label disponible;
        private Label label1;
        private Button btnTake;
        private TextBox txtUsernameTake;
        private TextBox txtQuantite;
        private GroupBox groupBoxBack;
        private Button btnBackBook;
        private TextBox nomUserBack;
        private TextBox txtIdBack;
        private TextBox txtDateEmpruntBack;
        private TextBox txtDateFin;
        private TextBox txtTitreBack;
    }
}