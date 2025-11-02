using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClassLibrary1;
namespace Tppgarage
{
    public partial class Form1 : Form
    {   
        public Voiture Voiture { get; set; }
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {



        }

        private void Ajouter2_Click(object sender, EventArgs e)
        {
           
                if (string.IsNullOrWhiteSpace(annees.Text) ||
                    string.IsNullOrWhiteSpace(immatriculations.Text) ||
                    string.IsNullOrWhiteSpace(couleurs.Text) ||
                    string.IsNullOrWhiteSpace(Marques.Text) ||
                    string.IsNullOrWhiteSpace(Types.Text))
                {
                    MessageBox.Show("Veuillez remplir tous les champs");

                }
                else
                {

                    int annee = int.Parse(annees.Text);
                    string immatriculation = immatriculations.Text;
                    string couleur = couleurs.Text;
                    string marque = Marques.Text;
                    string type = Types.Text;


                    Voiture = new Voiture(annee, immatriculation, couleur, marque, type);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            

        }

        private void annee_Click(object sender, EventArgs e)
        {

        }
    }
}
