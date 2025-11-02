using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Automobile
    {


        public int Annee { get; set; }
        public string immatriculation { get; set; }

        public Automobile() { }
        public Automobile(string imm, int annee)
        {
            immatriculation = imm;
            Annee = annee;
        }

        public Automobile(int annee, string imm)
        {
            Annee = annee;
            immatriculation = imm;
        }

        public virtual void Affichier()
        {
            Console.WriteLine($"Immatriculation: {immatriculation}, Année: {Annee}");
        }

        public override string ToString()
        {
            return $"Immatriculation: {immatriculation}, Année: {Annee}";
        }



    }
}