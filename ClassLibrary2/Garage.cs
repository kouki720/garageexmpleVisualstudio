using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Garage
    {
        public string adresse { get; set; }
        public List<Automobile> Automobiles { get; }

        public Garage()
        {
            Automobiles = new List<Automobile>();
        }
        public Garage(string adres)
        {
            adresse = adres;
            Automobiles = new List<Automobile>();

        }
        public void AddAuto(Automobile aut)
        {
            Automobiles.Add(aut);
        }
        public bool DeleteAuto(string imm)
        {
            var auto = Automobiles.FirstOrDefault(a => a.immatriculation == imm);
            if (auto != null)
            {
                Automobiles.Remove(auto);
                return true;
            }
            return false;
        }
        public void AfficherAutomobiles()
        {
            foreach (var auto in Automobiles)
            {
                auto.Affichier();
            }
        }
        public Automobile GetAutomobile(string imm)
        {
            return Automobiles.FirstOrDefault(B => B.immatriculation == imm);
        }
        public int GetindexAuto(string imm)
        {


            return Automobiles.FindIndex(C => C.immatriculation == imm);
        }
        public bool updateiAuto(string imm, Automobile nouvelleAuto)
        {
            int index = GetindexAuto(imm);
            if (index < 0)
                return false;
            else

            {
                Automobiles[index] = nouvelleAuto;
                return true;
            }
        }
        public Moto GetMoto(string imm)
        {
            return Automobiles.OfType<Moto>().FirstOrDefault(m => m.immatriculation == imm);
        }
        public Voiture GetVoiture(string imm)
        {
            return Automobiles
                .OfType<Voiture>() // garde seulement les motos
                .FirstOrDefault(m => m.immatriculation == imm);
        }
    }
}
