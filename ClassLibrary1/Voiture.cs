using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Voiture : Automobile
    {
        public string Color { get; set; }
        public string Marque { get; set; }
        public string TypeV {  get; set; }

        public Voiture(int annee, string imm, string color , string marque ,string typev) : base(annee,imm) 
        { 
            Color = color;  
            Marque = marque;
            TypeV = typev;
        }
        public override void Affichier()
        {
            base.Affichier();
            Console.WriteLine($"Couleur: {Color}, Marque: {Marque}, Type: {TypeV}");
        }
        public override string ToString()
        {
            return base.ToString() + $", Couleur: {Color}, Marque: {Marque}, Type: {TypeV}";
        }
    }
}
