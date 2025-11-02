namespace Tppgarage
{
    partial class MonGarage
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.Mongarages = new System.Windows.Forms.Label();
            this.Voitures = new System.Windows.Forms.RadioButton();
            this.Motos = new System.Windows.Forms.RadioButton();
            this.Immatriculation = new System.Windows.Forms.Label();
            this.Annee = new System.Windows.Forms.Label();
            this.Type = new System.Windows.Forms.Label();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.Ajouter = new System.Windows.Forms.Button();
            this.supprimer = new System.Windows.Forms.Button();
            this.caracteristiques = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Mongarages
            // 
            this.Mongarages.AutoSize = true;
            this.Mongarages.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.Mongarages.Font = new System.Drawing.Font("Microsoft Sans Serif", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Mongarages.Location = new System.Drawing.Point(376, 23);
            this.Mongarages.Name = "Mongarages";
            this.Mongarages.Size = new System.Drawing.Size(381, 73);
            this.Mongarages.TabIndex = 0;
            this.Mongarages.Text = "MonGarage";
            // 
            // Voitures
            // 
            this.Voitures.AutoSize = true;
            this.Voitures.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Voitures.Location = new System.Drawing.Point(41, 43);
            this.Voitures.Name = "Voitures";
            this.Voitures.Size = new System.Drawing.Size(94, 24);
            this.Voitures.TabIndex = 1;
            this.Voitures.TabStop = true;
            this.Voitures.Text = "Voitures";
            this.Voitures.UseVisualStyleBackColor = true;
            this.Voitures.CheckedChanged += new System.EventHandler(this.Voitures_CheckedChanged);
            // 
            // Motos
            // 
            this.Motos.AutoSize = true;
            this.Motos.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Motos.Location = new System.Drawing.Point(199, 43);
            this.Motos.Name = "Motos";
            this.Motos.Size = new System.Drawing.Size(76, 24);
            this.Motos.TabIndex = 2;
            this.Motos.TabStop = true;
            this.Motos.Text = "Motos";
            this.Motos.UseVisualStyleBackColor = true;
            this.Motos.CheckedChanged += new System.EventHandler(this.Motos_CheckedChanged);
            // 
            // Immatriculation
            // 
            this.Immatriculation.AutoSize = true;
            this.Immatriculation.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Immatriculation.Location = new System.Drawing.Point(418, 149);
            this.Immatriculation.Name = "Immatriculation";
            this.Immatriculation.Size = new System.Drawing.Size(123, 18);
            this.Immatriculation.TabIndex = 3;
            this.Immatriculation.Text = "Immatriculation";
            this.Immatriculation.Click += new System.EventHandler(this.Immatriculation_Click);
            // 
            // Annee
            // 
            this.Annee.AutoSize = true;
            this.Annee.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Annee.Location = new System.Drawing.Point(421, 218);
            this.Annee.Name = "Annee";
            this.Annee.Size = new System.Drawing.Size(54, 18);
            this.Annee.TabIndex = 4;
            this.Annee.Text = "Annee";
            this.Annee.Click += new System.EventHandler(this.Annee_Click);
            // 
            // Type
            // 
            this.Type.AutoSize = true;
            this.Type.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Type.Location = new System.Drawing.Point(424, 300);
            this.Type.Name = "Type";
            this.Type.Size = new System.Drawing.Size(44, 18);
            this.Type.TabIndex = 5;
            this.Type.Text = "Type";
            this.Type.Click += new System.EventHandler(this.Type_Click);
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(42, 89);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(233, 251);
            this.listBox1.TabIndex = 6;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // Ajouter
            // 
            this.Ajouter.Location = new System.Drawing.Point(54, 393);
            this.Ajouter.Name = "Ajouter";
            this.Ajouter.Size = new System.Drawing.Size(85, 23);
            this.Ajouter.TabIndex = 7;
            this.Ajouter.Text = "Ajouter";
            this.Ajouter.UseVisualStyleBackColor = true;
            this.Ajouter.Click += new System.EventHandler(this.Ajouter_Click);
            // 
            // supprimer
            // 
            this.supprimer.Location = new System.Drawing.Point(169, 393);
            this.supprimer.Name = "supprimer";
            this.supprimer.Size = new System.Drawing.Size(88, 23);
            this.supprimer.TabIndex = 8;
            this.supprimer.Text = "supprimer";
            this.supprimer.UseVisualStyleBackColor = true;
            this.supprimer.Click += new System.EventHandler(this.supprimer_Click);
            // 
            // caracteristiques
            // 
            this.caracteristiques.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.caracteristiques.Location = new System.Drawing.Point(622, 393);
            this.caracteristiques.Name = "caracteristiques";
            this.caracteristiques.Size = new System.Drawing.Size(125, 23);
            this.caracteristiques.TabIndex = 9;
            this.caracteristiques.Text = "caracteristiques";
            this.caracteristiques.UseVisualStyleBackColor = true;
            this.caracteristiques.Click += new System.EventHandler(this.caracteristiques_Click);
            // 
            // MonGarage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 453);
            this.Controls.Add(this.caracteristiques);
            this.Controls.Add(this.supprimer);
            this.Controls.Add(this.Ajouter);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.Type);
            this.Controls.Add(this.Annee);
            this.Controls.Add(this.Immatriculation);
            this.Controls.Add(this.Motos);
            this.Controls.Add(this.Voitures);
            this.Controls.Add(this.Mongarages);
            this.Name = "MonGarage";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Mongarages;
        private System.Windows.Forms.RadioButton Voitures;
        private System.Windows.Forms.RadioButton Motos;
        private System.Windows.Forms.Label Immatriculation;
        private System.Windows.Forms.Label Annee;
        private System.Windows.Forms.Label Type;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button Ajouter;
        private System.Windows.Forms.Button supprimer;
        private System.Windows.Forms.Button caracteristiques;
    }
}

