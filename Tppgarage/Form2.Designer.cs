namespace Tppgarage
{
    partial class Form2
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
            this.Cylindre = new System.Windows.Forms.Label();
            this.VitesseMax = new System.Windows.Forms.Label();
            this.autre = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Cylindre
            // 
            this.Cylindre.AutoSize = true;
            this.Cylindre.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Cylindre.Location = new System.Drawing.Point(38, 44);
            this.Cylindre.Name = "Cylindre";
            this.Cylindre.Size = new System.Drawing.Size(87, 24);
            this.Cylindre.TabIndex = 0;
            this.Cylindre.Text = "Cylindre";
            this.Cylindre.Click += new System.EventHandler(this.Cylindre_Click);
            // 
            // VitesseMax
            // 
            this.VitesseMax.AutoSize = true;
            this.VitesseMax.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.VitesseMax.Location = new System.Drawing.Point(38, 104);
            this.VitesseMax.Name = "VitesseMax";
            this.VitesseMax.Size = new System.Drawing.Size(113, 24);
            this.VitesseMax.TabIndex = 1;
            this.VitesseMax.Text = "vitesseMax";
            // 
            // autre
            // 
            this.autre.AutoSize = true;
            this.autre.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.autre.Location = new System.Drawing.Point(38, 170);
            this.autre.Name = "autre";
            this.autre.Size = new System.Drawing.Size(57, 24);
            this.autre.TabIndex = 2;
            this.autre.Text = "autre";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(359, 229);
            this.Controls.Add(this.autre);
            this.Controls.Add(this.VitesseMax);
            this.Controls.Add(this.Cylindre);
            this.Name = "Form2";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Cylindre;
        private System.Windows.Forms.Label VitesseMax;
        private System.Windows.Forms.Label autre;
    }
}