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
    public partial class Form3 : Form
    {   public Moto Moto {  get; set; }
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void ajouter_Click(object sender, EventArgs e)
        {
           
                if (string.IsNullOrWhiteSpace(annees.Text) ||
                    string.IsNullOrWhiteSpace(immatriculations.Text) ||
                string.IsNullOrWhiteSpace(cylindre.Text) ||
                string.IsNullOrWhiteSpace(VitessMax.Text))
                {
                    MessageBox.Show("Veuillez remplir tous les champs");

                }
                else
                {

                    int annee = int.Parse(annees.Text);
                    string immatriculation = immatriculations.Text;
                    int cyld = int.Parse(cylindres.Text);
                    
                    int Vit = int.Parse(VitessMaxs.Text);
                    


                    Moto = new Moto(annee, immatriculation, cyld, Vit);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            

        }
    }
}
