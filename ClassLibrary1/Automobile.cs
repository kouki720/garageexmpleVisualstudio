using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Automobile
    {
        internal readonly string immatriculation;
        private string imm;

        public int Annee { get; set; }
        public string Immatriculation { get; set; }

        public Automobile() { }
        public Automobile(string immatriculation, int annee)
        {
            Immatriculation = immatriculation;
            Annee = annee;
        }

        public Automobile(int annee, string imm)
        {
            Annee = annee;
            this.imm = imm;
        }

        public virtual void Afficher()
        {
            Console.WriteLine($"Immatriculation: {Immatriculation}, Année: {Annee}");
        }

        public override string ToString()
        {
            return $"Immatriculation: {Immatriculation}, Année: {Annee}";
        }
    }
}