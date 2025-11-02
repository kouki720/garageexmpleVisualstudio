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
    public partial class Form2 : Form
    {
        private Automobile vehicule;
        private Moto moto;
        private Voiture voiture;
        private Garage ga;
        public Form2(Automobile v , Garage g)
        {
            InitializeComponent();
            vehicule = v;
            ga = g;
            
            if (vehicule is Moto) {

                moto = ga.GetMoto(vehicule.immatriculation);
                Cylindre.Text = $"Cylindre: {moto.cylindre.ToString()}"; 
                VitesseMax.Text= $"VitesseMax: {moto.vitesseMax}"; moto.vitesseMax.ToString();
                autre.Text = "";


            }
            else if(vehicule is Voiture)
            {
                voiture = ga.GetVoiture(vehicule.immatriculation);
                Cylindre.Text= $"Couleur: {voiture.Color}";
                VitesseMax.Text= $"Marque: {voiture.Marque}";
                autre.Text= $"Type: {voiture.TypeV}";

            }

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            
        }

        private void Cylindre_Click(object sender, EventArgs e)
        {

        }
    }
}
