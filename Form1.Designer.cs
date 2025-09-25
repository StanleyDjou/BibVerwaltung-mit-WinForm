namespace GestionBibiotheque
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnEmprunt = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // btnEmprunt
            // 
            btnEmprunt.Location = new Point(183, 155);
            btnEmprunt.Name = "btnEmprunt";
            btnEmprunt.Size = new Size(184, 79);
            btnEmprunt.TabIndex = 0;
            btnEmprunt.Text = "Emprunter un livre";
            btnEmprunt.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(496, 155);
            button1.Name = "button1";
            button1.Size = new Size(184, 79);
            button1.TabIndex = 1;
            button1.Text = "Restituer un livre";
            button1.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 244, 233);
            ClientSize = new Size(892, 454);
            Controls.Add(button1);
            Controls.Add(btnEmprunt);
            Font = new Font("Cascadia Mono", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion des livres";
            ResumeLayout(false);
        }

        #endregion

        private Button btnEmprunt;
        private Button button1;
    }
}
