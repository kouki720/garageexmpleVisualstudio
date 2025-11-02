using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Moto : Automobile
    {
        public int cylindre { get; set; }
        public int vitesseMax { get; set; }

        public Moto(int annee, string imm, int cyl, int vitessmax) : base(annee, imm)

        {
            cylindre = cyl;
            vitesseMax = vitessmax;

        }

        public override void Affichier()
        {
            base.Affichier();
            Console.WriteLine($"Cylindrée: {cylindre} cm³, Vitesse max: {vitesseMax} km/h");
        }

        public override string ToString()
        {
            return base.ToString() + $", Cylindrée: {cylindre} cm³, Vitesse max: {vitesseMax} km/h";
        }
    }
}
