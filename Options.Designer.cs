namespace GestionBibiotheque
{
    partial class Options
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
            GestionGroupUser = new GroupBox();
            gestionUser = new Button();
            GestionGroupUser.SuspendLayout();
            SuspendLayout();
            // 
            // GestionGroupUser
            // 
            GestionGroupUser.Controls.Add(gestionUser);
            GestionGroupUser.Location = new Point(95, 33);
            GestionGroupUser.Margin = new Padding(4, 3, 4, 3);
            GestionGroupUser.Name = "GestionGroupUser";
            GestionGroupUser.Padding = new Padding(4, 3, 4, 3);
            GestionGroupUser.Size = new Size(986, 496);
            GestionGroupUser.TabIndex = 0;
            GestionGroupUser.TabStop = false;
            GestionGroupUser.Text = "Choisir une option à executer";
            // 
            // gestionUser
            // 
            gestionUser.Location = new Point(42, 96);
            gestionUser.Margin = new Padding(4, 3, 4, 3);
            gestionUser.Name = "gestionUser";
            gestionUser.Size = new Size(187, 83);
            gestionUser.TabIndex = 0;
            gestionUser.Text = "Gestion des utilisateurs";
            gestionUser.UseVisualStyleBackColor = true;
            // 
            // Options
            // 
            AutoScaleDimensions = new SizeF(12F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1254, 569);
            Controls.Add(GestionGroupUser);
            Font = new Font("Century Gothic", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Options";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Options";
            GestionGroupUser.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox GestionGroupUser;
        private Button gestionUser;
    }
}