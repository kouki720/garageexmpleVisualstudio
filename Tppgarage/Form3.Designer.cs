namespace Tppgarage
{
    partial class Form3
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
            this.VitessMaxs = new System.Windows.Forms.TextBox();
            this.cylindres = new System.Windows.Forms.TextBox();
            this.immatriculations = new System.Windows.Forms.TextBox();
            this.annees = new System.Windows.Forms.TextBox();
            this.VitessMax = new System.Windows.Forms.Label();
            this.cylindre = new System.Windows.Forms.Label();
            this.immatriculation = new System.Windows.Forms.Label();
            this.annee = new System.Windows.Forms.Label();
            this.ajouter = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // VitessMaxs
            // 
            this.VitessMaxs.Location = new System.Drawing.Point(180, 196);
            this.VitessMaxs.Name = "VitessMaxs";
            this.VitessMaxs.Size = new System.Drawing.Size(143, 20);
            this.VitessMaxs.TabIndex = 19;
            // 
            // cylindres
            // 
            this.cylindres.Location = new System.Drawing.Point(180, 140);
            this.cylindres.Name = "cylindres";
            this.cylindres.Size = new System.Drawing.Size(143, 20);
            this.cylindres.TabIndex = 17;
            // 
            // immatriculations
            // 
            this.immatriculations.Location = new System.Drawing.Point(180, 79);
            this.immatriculations.Name = "immatriculations";
            this.immatriculations.Size = new System.Drawing.Size(143, 20);
            this.immatriculations.TabIndex = 16;
            // 
            // annees
            // 
            this.annees.Location = new System.Drawing.Point(180, 25);
            this.annees.Name = "annees";
            this.annees.Size = new System.Drawing.Size(143, 20);
            this.annees.TabIndex = 15;
            // 
            // VitessMax
            // 
            this.VitessMax.AutoSize = true;
            this.VitessMax.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.VitessMax.Location = new System.Drawing.Point(65, 196);
            this.VitessMax.Name = "VitessMax";
            this.VitessMax.Size = new System.Drawing.Size(91, 20);
            this.VitessMax.TabIndex = 13;
            this.VitessMax.Text = "VitessMax";
            // 
            // cylindre
            // 
            this.cylindre.AutoSize = true;
            this.cylindre.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cylindre.Location = new System.Drawing.Point(86, 143);
            this.cylindre.Name = "cylindre";
            this.cylindre.Size = new System.Drawing.Size(70, 20);
            this.cylindre.TabIndex = 12;
            this.cylindre.Text = "cylindre";
            // 
            // immatriculation
            // 
            this.immatriculation.AutoSize = true;
            this.immatriculation.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.immatriculation.Location = new System.Drawing.Point(44, 77);
            this.immatriculation.Name = "immatriculation";
            this.immatriculation.Size = new System.Drawing.Size(130, 20);
            this.immatriculation.TabIndex = 11;
            this.immatriculation.Text = "immatriculation";
            // 
            // annee
            // 
            this.annee.AutoSize = true;
            this.annee.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.annee.Location = new System.Drawing.Point(85, 25);
            this.annee.Name = "annee";
            this.annee.Size = new System.Drawing.Size(59, 20);
            this.annee.TabIndex = 10;
            this.annee.Text = "annee";
            // 
            // ajouter
            // 
            this.ajouter.Location = new System.Drawing.Point(328, 248);
            this.ajouter.Name = "ajouter";
            this.ajouter.Size = new System.Drawing.Size(75, 23);
            this.ajouter.TabIndex = 20;
            this.ajouter.Text = "ajouter";
            this.ajouter.UseVisualStyleBackColor = true;
            this.ajouter.Click += new System.EventHandler(this.ajouter_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(424, 295);
            this.Controls.Add(this.ajouter);
            this.Controls.Add(this.VitessMaxs);
            this.Controls.Add(this.cylindres);
            this.Controls.Add(this.immatriculations);
            this.Controls.Add(this.annees);
            this.Controls.Add(this.VitessMax);
            this.Controls.Add(this.cylindre);
            this.Controls.Add(this.immatriculation);
            this.Controls.Add(this.annee);
            this.Name = "Form3";
            this.Text = "Form3";
            this.Load += new System.EventHandler(this.Form3_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox VitessMaxs;
        private System.Windows.Forms.TextBox cylindres;
        private System.Windows.Forms.TextBox immatriculations;
        private System.Windows.Forms.TextBox annees;
        private System.Windows.Forms.Label VitessMax;
        private System.Windows.Forms.Label cylindre;
        private System.Windows.Forms.Label immatriculation;
        private System.Windows.Forms.Label annee;
        private System.Windows.Forms.Button ajouter;
    }
}