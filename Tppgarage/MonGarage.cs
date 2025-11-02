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
    public partial class MonGarage : Form
    {
        public Garage garage;
        public MonGarage()
        {
            InitializeComponent();
            garage = new Garage("Tunis");
            AjouterDonneesTest();
            
        }
        private void AjouterDonneesTest()
        {
        
            garage.AddAuto(new Voiture(2020, "200TN",  "Rouge", "Peugeot", "Berline"));
            garage.AddAuto(new Voiture(2022, "199TN",  "Bleue", "Renault", "SUV"));
            garage.AddAuto(new Voiture(2021, "198TN",  "Noire", "Toyota", "Compacte"));

            garage.AddAuto(new Moto(2023, "201TN",  600, 220));
            garage.AddAuto(new Moto(2022, "202TN", 1000, 280));
            garage.AddAuto(new Moto(2021, "203TN",  250, 140));
        }
        public void RafraichirListBox()
        {
            listBox1.Items.Clear();
            if (Voitures.Checked)
            {

                foreach (var auto in garage.Automobiles)
                {
                    if (auto is Voiture)
                    {
                        listBox1.Items.Add(auto.immatriculation);
                    }
                }
            }
            else if (Motos.Checked)
            {

                foreach (var auto in garage.Automobiles)
                {
                    if (auto is Moto)
                    {
                        listBox1.Items.Add(auto.immatriculation);
                    }
                }
            }
            else
            {

                foreach (var auto in garage.Automobiles)
                {
                    listBox1.Items.Add(auto.immatriculation);
                }
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {


        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (listBox1.SelectedIndex >= 0)
            {
                
                var immatriculation = listBox1.SelectedItem.ToString();

                Automobile vehiculeS = garage.GetAutomobile(immatriculation);

                
                if (vehiculeS != null)
                {
                    
                    Immatriculation.Text = $"Immatriculationm: {vehiculeS.immatriculation}";

                    
                    Annee.Text = $"Annéem: {vehiculeS.Annee}";

                    
                    if (vehiculeS is Voiture)
                    {
                        Type.Text = "Typed: Voiture";
                    }
                    else if (vehiculeS is Moto)
                    {
                        Type.Text = "Type: Moto";
                    }


                }
            }
            else
            {
                
                Immatriculation.Text = "Immatriculation: ";
                Annee.Text = "Année: ";
                Type.Text = "Type: ";
                caracteristiques.Text = "Caractéristiques: ";
            }


        }
        

        private void Voitures_CheckedChanged(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            if (Voitures.Checked)
            {

                foreach (var auto in garage.Automobiles)
                {
                    if (auto is Voiture)
                    {
                        listBox1.Items.Add( auto.immatriculation);
                    }
                }
            }
            else if (Motos.Checked)
            {

                foreach (var auto in garage.Automobiles)
                {
                    if (auto is Moto)
                    {
                        listBox1.Items.Add( auto.immatriculation);
                    }
                }
            }
            else
            {

                foreach (var auto in garage.Automobiles)
                {
                    listBox1.Items.Add(auto.immatriculation);
                }
            }
        }

        private void Motos_CheckedChanged(object sender, EventArgs e)
        {
            RafraichirListBox();
        }

        private void Immatriculation_Click(object sender, EventArgs e)
        {

        }

        private void Annee_Click(object sender, EventArgs e)
        {

        }

        private void Type_Click(object sender, EventArgs e)
        {

        }

        private void Ajouter_Click(object sender, EventArgs e)
        {
            if (Voitures.Checked)
            {
                using (Form1 formAjouters = new Form1())
                {
                    
                    if (formAjouters.ShowDialog() == DialogResult.OK)
                    {
                        Voiture nouvellevoiture = formAjouters.Voiture;
                        if (nouvellevoiture != null)
                        {
                            garage.AddAuto(nouvellevoiture);

                            
                            RafraichirListBox();

                            
                            MessageBox.Show($"Voiture {nouvellevoiture.immatriculation} ajoutée avec succès!",
                                          "Succès",
                                          MessageBoxButtons.OK,
                                          MessageBoxIcon.Information);
                        }
                    }
                }
            }
            else if (Motos.Checked)
            {
                using (Form3 formAjouter = new Form3())
                {

                    if (formAjouter.ShowDialog() == DialogResult.OK)
                    {
                        Moto nouvelleMoto = formAjouter.Moto;
                        if (nouvelleMoto != null)
                        {
                            garage.AddAuto(nouvelleMoto);


                            RafraichirListBox();


                            MessageBox.Show($"Voiture {nouvelleMoto.immatriculation} ajoutée avec succès!",
                                          "Succès",
                                          MessageBoxButtons.OK,
                                          MessageBoxIcon.Information);
                        }
                    }
                }
            }
        }

        private void supprimer_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex >= 0)
            {

                var immatriculation = listBox1.SelectedItem.ToString();
                garage.DeleteAuto(immatriculation);
                MessageBox.Show("Vhecuelle supprimer");
                RafraichirListBox();
            }
        }
        private void caracteristiques_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex >= 0)
            {

                var immatriculation = listBox1.SelectedItem.ToString();

                Automobile vehiculeS = garage.GetAutomobile(immatriculation);

                
                Form2 formAjouter = new Form2(vehiculeS, garage);
                formAjouter.Show();

            }

        }
    }
}
