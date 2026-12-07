using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Runtime.InteropServices;

namespace BorFeladat
{
    public class Bor
    {
        public Bor(string nev, int evjarat, double alkoholfok)
        {
            this.nev = nev;
            this.evjarat = evjarat;
            this.alkoholfok = alkoholfok;
        }

        // Konstruktor
        public string nev { get; set; }
        public int evjarat { get; set; }
        public double alkoholfok { get; set; }

        // Peldanyszintu metodusok
        public int Kor()
        {
            return 2026 - evjarat;
        }

        public bool Eros_e()
        {
            return alkoholfok >= 13.5;
        }

        // Osztályszintű (static) metódus
        public static void Kiir(string szoveg, int ertek)
        {
            Console.WriteLine($"{szoveg} - {ertek}");
        }
    }
    internal class Program
    {
        public static void Elvalaszto()
        {
            Console.WriteLine("--------------------");
        }
        static void Main(string[] args)
        {
            List<Bor> borok = new List<Bor> 
            {
            new Bor("Kékfrankos", 2021, 13.5),
            new Bor("Irsai Olivér", 2024, 11.5),
            new Bor("Egri Bikavér", 2019, 14.0),
            new Bor("Tokaji Furmint", 2022, 13.0),
            new Bor("Villányi Merlot", 2020, 14.5),
            new Bor("Olaszrizling", 2023, 12.0),
            new Bor("Cabernet Sauvignon", 2018, 15.0),
            new Bor("Cserszegi Fűszeres", 2024, 11.0),
            new Bor("Szürkebarát", 2022, 12.5),
            new Bor("Kadarka", 2021, 13.0),
            new Bor("Tramini", 2023, 12.0),
            new Bor("Pinot Noir", 2020, 13.5),
            new Bor("Chardonnay", 2022, 13.0),
            new Bor("Zweigelt", 2021, 12.5),
            new Bor("Hárslevelű", 2023, 12.0),
            new Bor("Portugieser", 2024, 12.0),
            new Bor("Syrah", 2019, 14.5),
            new Bor("Muskotály", 2024, 10.5),
            new Bor("Cabernet Franc", 2018, 14.5),
            new Bor("Rozé Cuvée", 2025, 11.5)
            };

            // 6.1. Foreach ciklus: név és kor kiírása
            foreach (var item in borok)
            {
                Bor.Kiir(item.nev, item.evjarat);
            }

            Elvalaszto();

            // 6.3. Erős borok megszámolása és kiírása a Bor.Kiir metódussal
            int erosDB = 0;
            foreach (var item in borok)
            {
                if (item.Eros_e() == true)
                {
                    erosDB++;
                }
            }
            Bor.Kiir("Eros borok szama", erosDB);

            Elvalaszto();

            // Összezippelés
            List<string> borNevek = new List<string>
            {
                "Kékfrankos", "Irsai Olivér", "Egri Bikavér", "Tokaji Furmint",
                "Villányi Merlot", "Olaszrizling", "Cabernet Sauvignon", "Cserszegi Fűszeres",
                "Szürkebarát", "Kadarka", "Tramini", "Pinot Noir",
                "Chardonnay", "Zweigelt", "Hárslevelű", "Portugieser",
                "Syrah", "Muskotály", "Cabernet Franc", "Rozé Cuvée"
            };

            List<int> borArak = new List<int>
            {
                2800, 2200, 4500, 3900,
                5200, 2400, 6500, 2100,
                2700, 3400, 2900, 4800,
                3200, 2600, 3100, 2300,
                5600, 2500, 6200, 2400
            };

            var osszekapcsolt = borNevek.Zip(borArak, (nev, ar) => $"{nev} - {ar}Ft");

            foreach (var item in osszekapcsolt)
            {
                Console.WriteLine(item);
            }

        }
    }
}