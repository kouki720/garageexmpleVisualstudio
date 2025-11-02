using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibrary1;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Garage garage = new Garage("Rue des Voitures");

            

            garage.AddAuto(new Voiture(2020, "200TN", "Rouge", "Peugeot", "Berline"));
            garage.AddAuto(new Voiture(2022, "199TN", "Bleue", "Renault", "SUV"));
            garage.AddAuto(new Voiture(2021, "198TN", "Noire", "Toyota", "Compacte"));

            garage.AddAuto(new Moto(2023, "201TN", 600, 220));
            garage.AddAuto(new Moto(2022, "202TN", 1000, 280));
            garage.AddAuto(new Moto(2021, "203TN", 250, 140));

            
            string rechercheImm = "200TN";
            Automobile auto = garage.GetAutomobile(rechercheImm);

            if (auto != null)
            {
                Console.WriteLine($"Voiture trouvee{rechercheImm}:");
                auto.Affichier();
            }
            else
            {
                Console.WriteLine($"Aucune voiture trouvee {rechercheImm}");
            }

            Console.ReadKey();
        }
    
    }
}
