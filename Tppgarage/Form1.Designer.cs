namespace Tppgarage
{
    partial class Form1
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
            this.annee = new System.Windows.Forms.Label();
            this.immatriculation = new System.Windows.Forms.Label();
            this.couleur = new System.Windows.Forms.Label();
            this.Marque = new System.Windows.Forms.Label();
            this.Type = new System.Windows.Forms.Label();
            this.annees = new System.Windows.Forms.TextBox();
            this.immatriculations = new System.Windows.Forms.TextBox();
            this.couleurs = new System.Windows.Forms.TextBox();
            this.Types = new System.Windows.Forms.TextBox();
            this.Marques = new System.Windows.Forms.TextBox();
            this.Ajouter2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // annee
            // 
            this.annee.AutoSize = true;
            this.annee.Location = new System.Drawing.Point(51, 45);
            this.annee.Name = "annee";
            this.annee.Size = new System.Drawing.Size(37, 13);
            this.annee.TabIndex = 0;
            this.annee.Text = "annee";
            this.annee.Click += new System.EventHandler(this.annee_Click);
            // 
            // immatriculation
            // 
            this.immatriculation.AutoSize = true;
            this.immatriculation.Location = new System.Drawing.Point(51, 99);
            this.immatriculation.Name = "immatriculation";
            this.immatriculation.Size = new System.Drawing.Size(76, 13);
            this.immatriculation.TabIndex = 1;
            this.immatriculation.Text = "immatriculation";
            // 
            // couleur
            // 
            this.couleur.AutoSize = true;
            this.couleur.Location = new System.Drawing.Point(51, 156);
            this.couleur.Name = "couleur";
            this.couleur.Size = new System.Drawing.Size(42, 13);
            this.couleur.TabIndex = 2;
            this.couleur.Text = "couleur";
            // 
            // Marque
            // 
            this.Marque.AutoSize = true;
            this.Marque.Location = new System.Drawing.Point(51, 209);
            this.Marque.Name = "Marque";
            this.Marque.Size = new System.Drawing.Size(43, 13);
            this.Marque.TabIndex = 3;
            this.Marque.Text = "Marque";
            // 
            // Type
            // 
            this.Type.AutoSize = true;
            this.Type.Location = new System.Drawing.Point(51, 265);
            this.Type.Name = "Type";
            this.Type.Size = new System.Drawing.Size(31, 13);
            this.Type.TabIndex = 4;
            this.Type.Text = "Type";
            // 
            // annees
            // 
            this.annees.Location = new System.Drawing.Point(130, 38);
            this.annees.Name = "annees";
            this.annees.Size = new System.Drawing.Size(143, 20);
            this.annees.TabIndex = 5;
            // 
            // immatriculations
            // 
            this.immatriculations.Location = new System.Drawing.Point(130, 92);
            this.immatriculations.Name = "immatriculations";
            this.immatriculations.Size = new System.Drawing.Size(143, 20);
            this.immatriculations.TabIndex = 6;
            // 
            // couleurs
            // 
            this.couleurs.Location = new System.Drawing.Point(130, 153);
            this.couleurs.Name = "couleurs";
            this.couleurs.Size = new System.Drawing.Size(143, 20);
            this.couleurs.TabIndex = 7;
            // 
            // Types
            // 
            this.Types.Location = new System.Drawing.Point(130, 262);
            this.Types.Name = "Types";
            this.Types.Size = new System.Drawing.Size(143, 20);
            this.Types.TabIndex = 8;
            // 
            // Marques
            // 
            this.Marques.Location = new System.Drawing.Point(130, 209);
            this.Marques.Name = "Marques";
            this.Marques.Size = new System.Drawing.Size(143, 20);
            this.Marques.TabIndex = 9;
            // 
            // Ajouter2
            // 
            this.Ajouter2.Location = new System.Drawing.Point(304, 293);
            this.Ajouter2.Name = "Ajouter2";
            this.Ajouter2.Size = new System.Drawing.Size(75, 23);
            this.Ajouter2.TabIndex = 10;
            this.Ajouter2.Text = "Ajouter";
            this.Ajouter2.UseVisualStyleBackColor = true;
            this.Ajouter2.Click += new System.EventHandler(this.Ajouter2_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(391, 328);
            this.Controls.Add(this.Ajouter2);
            this.Controls.Add(this.Marques);
            this.Controls.Add(this.Types);
            this.Controls.Add(this.couleurs);
            this.Controls.Add(this.immatriculations);
            this.Controls.Add(this.annees);
            this.Controls.Add(this.Type);
            this.Controls.Add(this.Marque);
            this.Controls.Add(this.couleur);
            this.Controls.Add(this.immatriculation);
            this.Controls.Add(this.annee);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label annee;
        private System.Windows.Forms.Label immatriculation;
        private System.Windows.Forms.Label couleur;
        private System.Windows.Forms.Label Marque;
        private System.Windows.Forms.Label Type;
        private System.Windows.Forms.TextBox annees;
        private System.Windows.Forms.TextBox immatriculations;
        private System.Windows.Forms.TextBox couleurs;
        private System.Windows.Forms.TextBox Types;
        private System.Windows.Forms.TextBox Marques;
        private System.Windows.Forms.Button Ajouter2;
    }
}